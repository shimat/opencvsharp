using System.Text.RegularExpressions;

// Enforce one wrapper grammar. Reject unsupported uses instead of guessing what a helper does.
static class MatProxyAudit
{
    private static readonly Regex Proxy = new(@"\b(InputArrayProxy|InputOutputArrayProxy|OutputArrayProxy)\b");
    private static readonly Regex Declaration = new(@"^(?:const\s+)?(?:interop::)?(\w+)\s*\*\s*(\w+)$");
    private static readonly Regex MatInput = new(@"^(?:const\s+)?cv::Mat\s*\*{1,2}\s*(\w+)$");
    private static readonly Regex Token = new(""" "(?:\\.|[^"\\])*" | '(?:\\.|[^'\\])*' | \w+ | -> | :: | \S """,
        RegexOptions.IgnorePatternWhitespace);

    public static int Check(IEnumerable<Definition> definitions, string path)
    {
        using var report = new StreamWriter(path);
        report.WriteLine("Symbol\tLocation\tParameter\tIssue");
        int wrappers = 0, failed = 0, inputs = 0, outputs = 0;
        foreach (var definition in definitions)
        {
            if (!definition.Parameters.Any(IsOutputProxy))
                continue;

            var wrapper = new Wrapper(definition);
            wrapper.Inspect();
            wrappers++;
            inputs += wrapper.Inputs.Count;
            outputs += wrapper.Outputs.Count;
            if (wrapper.Issues.Count == 0)
                continue;

            failed++;
            foreach (var (name, issue) in wrapper.Issues)
                report.WriteLine($"{definition.Name}\t{definition.Location}\t{name}\t{issue}");
        }
        Console.WriteLine($"Mat proxies: {wrappers} wrappers, {outputs} outputs, {inputs} inputs, {failed} wrappers need review.");
        if (wrappers == 0)
            throw new InvalidDataException("No output proxy wrappers found.");
        return failed;
    }

    private static bool IsOutputProxy(string parameter) =>
        Proxy.Match(parameter).Value is "InputOutputArrayProxy" or "OutputArrayProxy";

    // Each wrapper has its own parameter names, output bindings and token position.
    private sealed class Wrapper
    {
        public HashSet<string> Inputs { get; } = [];
        public HashSet<string> Outputs { get; } = [];
        public HashSet<(string Parameter, string Issue)> Issues { get; } = [];

        private readonly Dictionary<string, string> outputByLocal = new();
        private readonly HashSet<string> usedLocals = [];
        private readonly HashSet<string> convertedInputs = [];
        private readonly string[] tokens;
        private int position;

        public Wrapper(Definition definition)
        {
            var hasDirectInputs = definition.Name.EndsWith("_Output", StringComparison.Ordinal) ||
                                  definition.Name.EndsWith("_Outputs", StringComparison.Ordinal);
            foreach (var parameter in definition.Parameters)
            {
                if (Proxy.IsMatch(parameter))
                    AddProxy(parameter);
                if (hasDirectInputs && MatInput.Match(parameter) is { Success: true } mat)
                    Inputs.Add(mat.Groups[1].Value);
            }
            tokens = Token.Matches(definition.Region.ToString()).Select(m => m.Value).ToArray();
        }

        private void AddProxy(string parameter)
        {
            var match = Declaration.Match(parameter);
            if (!match.Success)
            {
                Issues.Add((Regex.Replace(parameter, @"\s+", " "), "UnsupportedDeclaration"));
                return;
            }

            var name = match.Groups[2].Value;
            if (match.Groups[1].Value == "InputArrayProxy")
                Inputs.Add(name);
            else
                Outputs.Add(name);
        }

        public void Inspect()
        {
            if (!ReadWrapperStart())
            {
                Issues.Add(("-", "UnsupportedWrapper"));
                return;
            }

            // Register every destination before any input lookup, including in-place calls.
            if (!ReadRegistrations())
                return;
            foreach (var output in Outputs.Except(outputByLocal.Values))
                Issues.Add((output, "MissingPreRegistration"));

            InspectBody();
            foreach (var input in Inputs.Except(convertedInputs))
                Issues.Add((input, "MissingConversion"));
            foreach (var local in outputByLocal.Keys.Except(usedLocals))
                Issues.Add((outputByLocal[local], "UnusedRegistration"));
        }

        private bool ReadWrapperStart() =>
            Take("{", "return") &&
            (Take("cvTry", "(") || Take("cvTryMat", "(", "returnValue", ",")) &&
            Take("[", "&", "]", "(", "MatOutputs", "&", "targets", ")", "{");

        // auto bound_dst = targets(*dst), targets.optional(dst) or targets.array(dst, dstLength)
        private bool ReadRegistrations()
        {
            while (true)
            {
                var start = position;
                Take("const");
                var local = Peek(1);
                if (!Take("auto", local, "=", "targets"))
                {
                    position = start;
                    return true;
                }

                if (Take(".", "array", "("))
                {
                    var array = Peek();
                    if (!Take(array, ",", array + "Length", ")", ";") || !Register(local, array))
                        Issues.Add((local, "InvalidArrayRegistration"));
                    continue;
                }

                var single = Take("(", "*") || Take(".", "optional", "(");
                var output = Peek();
                if (!single || !Take(output, ")", ";"))
                {
                    Issues.Add((local, "UnsupportedRegistration"));
                    return false;
                }
                if (!Register(local, output))
                    Issues.Add((output, "InvalidRegistration"));
            }
        }

        private bool Register(string local, string output) =>
            Outputs.Contains(output) && !outputByLocal.ContainsValue(output) && outputByLocal.TryAdd(local, output);

        private void InspectBody()
        {
            var depth = 1;
            while (position < tokens.Length)
            {
                if (Peek() == "{")
                    depth++;
                else if (Peek() is "}" or "END_WRAP")
                    depth--;

                if (depth == 0)
                {
                    if (!Take("}", ")", ";", "}") && !Take("END_WRAP", "}"))
                        Issues.Add(("-", "UnsupportedWrapperEnd"));
                    return;
                }
                if (Peek() == "#")
                    Issues.Add(("-", "ConditionalCompilation"));

                if (TryReadMatInput() || TryReadProxyInput())
                    continue;

                // A member name such as object.dst is not the parameter dst.
                if (tokens[position - 1] is not ("." or "->" or "::"))
                    CheckIdentifier(Peek());
                position++;
            }
            Issues.Add(("-", "IncompleteWrapper"));
        }

        // targets.input(*src) or targets.input(*items[i])
        private bool TryReadMatInput()
        {
            var start = position;
            if (!Take("targets", ".", "input", "(", "*"))
                return false;
            if (!Inputs.Contains(Peek()))
            {
                position = start;
                return false;
            }

            convertedInputs.Add(Peek());
            position++;
            if (!Take(")") && !Take("[", "i", "]", ")"))
                Issues.Add(("-", "UnsupportedMatInput"));
            return true;
        }

        // InProxy(targets, *src) or a named local InProxy input(targets, *src)
        private bool TryReadProxyInput()
        {
            var start = position;
            if (!Take("InProxy"))
                return false;
            if (Peek() != "(" && position < tokens.Length)
                position++;
            if (Take("(", "targets", ",", "*") && Inputs.Contains(Peek()) && Peek(1) == ")")
            {
                convertedInputs.Add(Peek());
                position += 2;
                return true;
            }

            position = start;
            return false;
        }

        private void CheckIdentifier(string name)
        {
            if (Outputs.Contains(name))
                Issues.Add((name, "DirectOutputUse"));
            if (Inputs.Contains(name))
                Issues.Add((name, "UnmappedInput"));
            if (name == "targets")
                Issues.Add(("-", "UnexpectedContextUse"));
            if (outputByLocal.ContainsKey(name))
                usedLocals.Add(name);
        }

        private string Peek(int offset = 0) =>
            position + offset < tokens.Length ? tokens[position + offset] : "";

        private bool Take(params ReadOnlySpan<string> expected)
        {
            if (!tokens.AsSpan(position).StartsWith(expected))
                return false;
            position += expected.Length;
            return true;
        }
    }
}
