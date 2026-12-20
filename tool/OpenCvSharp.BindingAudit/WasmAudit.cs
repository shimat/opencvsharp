using System.Text.RegularExpressions;

static class WasmAudit
{
    private static readonly Regex Proxy = new(@"\b(?:InputOutput|Input|Output)ArrayProxy\b");

    // Optional modules use opaque handles in Wasm. Check the exported name, arity
    // and proxy positions without requiring those modules' native C++ types.
    public static int Check(string root, ILookup<string, Definition> native)
    {
        var file = Path.Combine(root, "wasm_unavailable.cpp");
        if (!File.Exists(file)) return 0;
        var stubs = Regex.Matches(File.ReadAllText(file), @"(?m)^[ \t]*WASM_UNAVAILABLE\((\w+),([^)]*)\)");
        if (stubs.Count == 0) throw new InvalidDataException($"No Wasm stubs found in {file}.");
        var errors = 0;
        foreach (Match stub in stubs)
        {
            var name = stub.Groups[1].Value;
            var parameters = NativeHeaders.SplitParameters(stub.Groups[2].Value.Trim()).ToArray();
            if (native[name].Any(definition => Matches(definition, parameters)))
                continue;
            Console.Error.WriteLine($"{file}: {name} has no matching CVAPI name, parameter count and proxy layout.");
            errors++;
        }
        Console.WriteLine($"Wasm fallbacks: {stubs.Count} stubs, {errors} errors.");
        return errors;
    }

    private static bool Matches(Definition definition, string[] parameters)
    {
        if (definition.Arity != parameters.Length)
            return false;

        for (var i = 0; i < parameters.Length; i++)
        {
            if (Proxy.Match(definition.Parameters[i]).Value != Proxy.Match(parameters[i]).Value)
                return false;
        }
        return true;
    }
}
