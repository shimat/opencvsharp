using System.Reflection;
using System.Text.RegularExpressions;

static class AuditReports
{
    public static void WriteInventory(string path, IEnumerable<Binding> bindings)
    {
        using var output = new StreamWriter(path);
        output.WriteLine("Symbol\tManaged\tVisibility\tManagedArity\tCallers\tNative\tNativeArity\tExported");
        foreach (var binding in bindings)
        {
            var method = binding.Import;
            var locations = string.Join(";", binding.Definitions.Select(d => d.Location));
            var arities = string.Join(";", binding.Definitions.Select(d => d.Arity));
            output.WriteLine(string.Join('\t', binding.Name, method?.Name, method?.IsPublic,
                method?.GetParameters().Length, binding.Callers, locations, arities, binding.Exported));
        }
    }

    public static void WriteMatReview(string path, IEnumerable<Binding> bindings, ManagedBindings managed)
    {
        using var review = new StreamWriter(path);
        review.WriteLine("Symbol\tLocation\tPosition\tDeclaration\tKind\tManagedParameter\tCallers\tEvidence\tManagedSignature");
        foreach (var binding in bindings)
        {
            foreach (var definition in binding.Definitions)
                WriteMatParameters(review, definition, binding.Import, binding.Callers);
        }

        foreach (var (target, caller) in managed.MatHeaderUses())
            review.WriteLine($"Mat.{target.Name.TrimStart('.')}\t\t\t{target}\tHeaderUse\t\t{caller.DeclaringType?.FullName}.{caller.Name}\t\t{caller}");
    }

    private static void WriteMatParameters(TextWriter writer, Definition definition,
        MethodBase? method, string callers)
    {
        var managed = method?.GetParameters();
        var parameters = definition.Parameters;
        for (var i = 0; i < parameters.Length; i++)
        {
            var declaration = Regex.Replace(parameters[i], @"\s+", " ");
            var parameter = managed?.ElementAtOrDefault(i);
            var classification = ClassifyMat(declaration, parameter, definition.Region.Span);
            if (classification is not { } mat)
                continue;

            writer.WriteLine(string.Join('\t', definition.Name, definition.Location, i + 1, declaration,
                mat.Kind, parameter, callers, mat.Evidence, method));
        }
    }

    private static (string Kind, string Evidence)? ClassifyMat(string declaration, ParameterInfo? parameter,
        ReadOnlySpan<char> region)
    {
        // A fixed-type proxy can expose a mutable Mat through getMatRef or assign.
        var proxy = Regex.Match(declaration, @"^(?:const )?interop::(InputOutputArrayProxy|OutputArrayProxy)\b");
        if (proxy.Success)
            return (proxy.Groups[1].Value, "");

        // Match const Mat*, Mat const&, Mat** and Mat* const* after whitespace normalization.
        var mat = Regex.Match(declaration, @"^(?<const>const )?(?:cv:: *)?Mat\b *(?<const>const\b *)?" +
            @"(?:(?<indirect>\* *(?:const *)?\*)|\*|&) *(?<name>\w*)");
        if (!mat.Success)
            return null;
        if (!mat.Groups["indirect"].Success)
            return (mat.Groups["const"].Success ? "Const" : "Direct", "");

        // The C++ spelling Mat** alone cannot distinguish a returned header from a collection.
        var evidence = FindEvidence(region, mat.Groups["name"].Value);
        if (parameter?.IsOut == true)
            return ("OutHeader", evidence);

        var type = parameter?.ParameterType;
        var array = type?.IsArray == true || type == typeof(ReadOnlySpan<IntPtr>) || type == typeof(Span<IntPtr>);
        return (array ? "Array" : "Indirect", evidence);
    }

    // Lexical hints only. A region extends to the next CVAPI and can include helper functions.
    private static string FindEvidence(ReadOnlySpan<char> region, string name)
    {
        if (name.Length == 0) return "";
        var target = $@"\*\s*{name}\b\s*";
        if (Regex.IsMatch(region, target + @"=\s*&")) return "Address";
        if (Regex.IsMatch(region, target + @"=\s*new\s+(?:cv::)?Mat\b")) return "NewMat";
        if (Regex.IsMatch(region, target + @"\[[^\]]+\]\s*=(?!=)")) return "ElementAssignment";
        if (Regex.IsMatch(region, @"copyTo\s*\(\s*" + target + @"\[")) return "ElementCopy";
        return "";
    }
}
