using System.Reflection;

// One inventory row per import, plus a row for each native-only symbol.
sealed record Binding(string Name, MethodBase? Import, Definition[] Definitions, string Callers, bool? Exported)
{
    public static IEnumerable<Binding> Match(ManagedBindings managed, ILookup<string, Definition> native,
        HashSet<string>? exports)
    {
        var names = managed.Imports.Select(group => group.Key)
            .Union(native.Select(group => group.Key))
            .Union(exports ?? [])
            .Order(StringComparer.Ordinal);

        foreach (var name in names)
        {
            var definitions = native[name].ToArray();
            foreach (var method in managed.Imports[name].DefaultIfEmpty())
            {
                var callers = method is null ? "" : managed.CallerNames(method);
                yield return new Binding(name, method, definitions, callers, exports?.Contains(name));
            }
        }
    }

    public static int Check(IEnumerable<Binding> bindings, HashSet<string>? exports)
    {
        // Optional modules differ by build profile. Only the ABI bootstrap is mandatory everywhere.
        var errors = 0;
        if (exports is not null && !exports.Contains("core_getBindingAbiVersion"))
        {
            Console.Error.WriteLine("Missing core_getBindingAbiVersion export. Every native profile must provide the binding ABI.");
            errors++;
        }

        foreach (var message in bindings.SelectMany(binding => binding.ImportErrors()))
        {
            Console.Error.WriteLine(message);
            errors++;
        }
        return errors;
    }

    private IEnumerable<string> ImportErrors()
    {
        if (Import is null)
            yield break;

        if (Definitions.Length == 0)
            yield return $"{Name}: missing CVAPI definition for {Import.Name}";

        var arity = Import.GetParameters().Length;
        foreach (var definition in Definitions.Where(d => d.Arity != arity))
            yield return $"{definition.Location}: {Name} has {definition.Arity} parameters, {Import.Name} imports {arity}";

        if (Callers.Length == 0)
            yield return $"{Import.Name}: no managed caller. Check for a misdirected binding or an obsolete import.";
    }
}
