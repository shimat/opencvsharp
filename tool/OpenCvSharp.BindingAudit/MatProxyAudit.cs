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
            var parameters = definition.Parameters.Where(p => Proxy.IsMatch(p)).ToArray();
            if (!parameters.Any(p => Proxy.Match(p).Value != "InputArrayProxy")) continue;
            wrappers++;
            var issues = new HashSet<(string Parameter, string Issue)>();
            var input = new HashSet<string>();
            var output = new HashSet<string>();
            foreach (var parameter in parameters)
            {
                var match = Declaration.Match(parameter);
                if (!match.Success)
                    issues.Add((Regex.Replace(parameter, @"\s+", " "), "UnsupportedDeclaration"));
                else
                    (match.Groups[1].Value == "InputArrayProxy" ? input : output).Add(match.Groups[2].Value);
            }
            if (definition.Name.EndsWith("_Output", StringComparison.Ordinal) ||
                definition.Name.EndsWith("_Outputs", StringComparison.Ordinal))
                foreach (var parameter in definition.Parameters)
                    if (MatInput.Match(parameter) is { Success: true } mat)
                        input.Add(mat.Groups[1].Value);
            inputs += input.Count;
            outputs += output.Count;
            Inspect(definition.Region, input, output, issues);
            if (issues.Count == 0) continue;
            failed++;
            foreach (var (name, issue) in issues)
                report.WriteLine($"{definition.Name}\t{definition.Location}\t{name}\t{issue}");
        }
        Console.WriteLine($"Mat proxies: {wrappers} wrappers, {outputs} outputs, {inputs} inputs, {failed} wrappers need review.");
        if (wrappers == 0) throw new InvalidDataException("No output proxy wrappers found.");
        return failed;
    }

    private static void Inspect(ReadOnlyMemory<char> region, HashSet<string> input, HashSet<string> output,
        HashSet<(string, string)> issues)
    {
        var tokens = Token.Matches(region.ToString()).Select(m => m.Value).ToArray();
        int i = 0;
        string At(int offset = 0) => i + offset < tokens.Length ? tokens[i + offset] : "";
        bool Take(params ReadOnlySpan<string> expected)
        {
            if (!tokens.AsSpan(i).StartsWith(expected)) return false;
            i += expected.Length;
            return true;
        }

        // Require an unconditional registration prefix, independent of C++ argument evaluation order.
        if (!Take("{", "return") ||
            !(Take("cvTry", "(") || Take("cvTryMat", "(", "returnValue", ",")) ||
            !Take("[", "&", "]", "(", "MatOutputs", "&", "targets", ")", "{"))
        {
            issues.Add(("-", "UnsupportedWrapper"));
            return;
        }

        var bound = new Dictionary<string, string>();
        var used = new HashSet<string>();
        while (true)
        {
            var start = i;
            Take("const");
            if (!Take("auto") || At(1) != "=" || At(2) != "targets")
            {
                i = start;
                break;
            }
            var local = At();
            i += 3;
            if (Take(".", "array", "("))
            {
                var array = At();
                if (!Take(array, ",", array + "Length", ")", ";") ||
                    !output.Contains(array) || bound.ContainsValue(array) || !bound.TryAdd(local, array))
                    issues.Add((local, "InvalidArrayRegistration"));
                continue;
            }
            if (!(Take("(", "*") || Take(".", "optional", "(")) ||
                At(1) != ")" || At(2) != ";")
            {
                issues.Add((local, "UnsupportedRegistration"));
                return;
            }
            var name = At();
            if (!output.Contains(name) || bound.ContainsValue(name) || !bound.TryAdd(local, name))
                issues.Add((name, "InvalidRegistration"));
            i += 3;
        }
        foreach (var name in output.Except(bound.Values))
            issues.Add((name, "MissingPreRegistration"));

        var converted = new HashSet<string>();
        int depth = 1;
        while (i < tokens.Length)
        {
            if (At() == "{") depth++;
            if ((At() is "}" or "END_WRAP") && --depth == 0)
            {
                if (!Take("}", ")", ";", "}") && !Take("END_WRAP", "}"))
                    issues.Add(("-", "UnsupportedWrapperEnd"));
                break;
            }
            if (At() == "#") issues.Add(("-", "ConditionalCompilation"));
            if (At() == "targets" && input.Contains(At(5)) && Take("targets", ".", "input", "(", "*"))
            {
                converted.Add(At());
                i++;
                if (!Take(")") && !Take("[", "i", "]", ")"))
                    issues.Add(("-", "UnsupportedMatInput"));
                continue;
            }
            if (At() == "InProxy")
            {
                var open = At(1) == "(" ? 1 : 2; // Also accept a named InProxy local.
                if (At(open) == "(" && At(open + 1) == "targets" && At(open + 2) == "," &&
                    At(open + 3) == "*" && input.Contains(At(open + 4)) && At(open + 5) == ")")
                {
                    converted.Add(At(open + 4));
                    i += open + 6;
                    continue;
                }
            }
            var token = At();
            if (tokens[i - 1] is not ("." or "->" or "::"))
            {
                if (output.Contains(token)) issues.Add((token, "DirectOutputUse"));
                if (input.Contains(token)) issues.Add((token, "UnmappedInput"));
                if (token == "targets") issues.Add(("-", "UnexpectedContextUse"));
                if (bound.ContainsKey(token)) used.Add(token);
            }
            i++;
        }
        if (depth != 0) issues.Add(("-", "IncompleteWrapper"));
        foreach (var name in input.Except(converted))
            issues.Add((name, "MissingConversion"));
        foreach (var local in bound.Keys.Except(used))
            issues.Add((bound[local], "UnusedRegistration"));
    }
}
