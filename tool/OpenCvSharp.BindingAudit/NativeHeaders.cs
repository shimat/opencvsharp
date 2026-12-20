using System.Text.RegularExpressions;

// Region spans the end of the signature up to the next CVAPI declaration.
sealed record Definition(string Name, string Location, string[] Parameters, ReadOnlyMemory<char> Region)
{
    public int Arity => Parameters.Length;
}

static class NativeHeaders
{
    private static readonly Regex Function = new(@"CVAPI\s*\([^)]*\)\s+([\w#]+)\s*\(([^)]*)\)");

    public static IEnumerable<Definition> Read(string root)
    {
        // Scan all profiles, including branches disabled on the current platform.
        var files = Directory.EnumerateFiles(root, "*.h", SearchOption.AllDirectories);
        return files.Order(StringComparer.Ordinal).SelectMany(ReadFile);
    }

    private static IEnumerable<Definition> ReadFile(string file)
    {
        // Removing comments must not shift source locations in the reports.
        var text = Regex.Replace(File.ReadAllText(file), @"/\*[\s\S]*?\*/|//[^\n]*", PreserveLines);
        text = ExpandExportMacros(text);
        var offset = 0;
        var line = 1;
        var matches = Function.Matches(text);
        for (var index = 0; index < matches.Count; index++)
        {
            var match = matches[index];
            line += text.AsSpan(offset, match.Index - offset).Count('\n');
            offset = match.Index;
            var name = match.Groups[1].Value;
            var parameters = SplitParameters(match.Groups[2].Value.Trim()).ToArray();
            var bodyStart = match.Index + match.Length;
            var end = index + 1 < matches.Count ? matches[index + 1].Index : text.Length;
            var region = text.AsMemory(bodyStart, end - bodyStart);
            yield return new Definition(name, $"{Path.GetFileName(file)}:{line}", parameters, region);
        }
    }

    private static string PreserveLines(Match match) => new('\n', match.Value.Count(c => c == '\n'));

    // Vector and warper macros paste their first argument into each exported name.
    // Keep the invocation's line number so reviewers can find the generated definition.
    private static string ExpandExportMacros(string text)
    {
        var macros = new Dictionary<string, string>();
        text = Regex.Replace(text, @"(?m)^#define\s+(\w+)\((\w+)[^)]*\)[^\n]*\\\r?\n(?:[^\n]*\\\r?\n)*[^\n]*", m =>
        {
            if (m.Value.Contains("CVAPI("))
                macros.Add(m.Groups[1].Value, m.Value.Replace("##" + m.Groups[2].Value + "##", "@"));
            return PreserveLines(m);
        });
        foreach (var (macro, body) in macros)
            text = Regex.Replace(text, $@"(?m)^{macro}\((\w+)[^\n]*", m =>
                Regex.Replace(body, @"\\\r?\n", " ").Replace("@", m.Groups[1].Value));
        return text;
    }

    // A comma inside a template argument list does not separate function parameters.
    public static IEnumerable<string> SplitParameters(string parameters)
    {
        if (parameters is "" or "void") yield break;
        var start = 0;
        var depth = 0;
        for (var i = 0; i < parameters.Length; i++)
        {
            switch (parameters[i])
            {
                case '<': depth++; break;
                case '>': depth--; break;
                case ',' when depth == 0:
                    yield return parameters[start..i].Trim();
                    start = i + 1;
                    break;
            }
        }
        yield return parameters[start..].Trim();
    }
}
