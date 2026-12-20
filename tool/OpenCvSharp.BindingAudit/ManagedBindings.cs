using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;

sealed class ManagedBindings
{
    private const BindingFlags DeclaredMembers = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private static readonly Dictionary<short, OperandType> OperandTypes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(field => (OpCode)field.GetValue(null)!)
        .ToDictionary(op => op.Value, op => op.OperandType);

    private readonly MethodBase[] methods;
    private readonly ILookup<int, MethodBase> callersByToken;
    public ILookup<string, MethodBase> Imports { get; }

    public static ManagedBindings Load(string path)
    {
        var assembly = Assembly.LoadFrom(path);
        var methods = assembly.GetTypes().SelectMany(type => type.GetMethods(DeclaredMembers)
            .Cast<MethodBase>().Concat(type.GetConstructors(DeclaredMembers)));
        return new ManagedBindings(methods.ToArray());
    }

    private ManagedBindings(MethodBase[] methods)
    {
        this.methods = methods;
        Imports = ReadImports(methods).ToLookup(i => i.EntryPoint, i => i.Method, StringComparer.Ordinal);
        callersByToken = methods.SelectMany(caller => MethodTokens(caller).Distinct()
                .Select(token => (token, caller)))
            .ToLookup(reference => reference.token, reference => reference.caller);
    }

    private static IEnumerable<(string EntryPoint, MethodBase Method)> ReadImports(IEnumerable<MethodBase> methods)
    {
        foreach (var method in methods)
        {
            var import = method.GetCustomAttribute<LibraryImportAttribute>();
            if (import?.LibraryName == "OpenCvSharpExtern")
                yield return (import.EntryPoint ?? method.Name, method);
        }
    }

    public string CallerNames(MethodBase method) => string.Join(";", callersByToken[method.MetadataToken]
        .Select(caller => $"{caller.DeclaringType?.FullName}.{caller.Name}")
        .Distinct().Order(StringComparer.Ordinal));

    // A callback can borrow a Mat header without any Mat parameter on the native export.
    public IEnumerable<(MethodBase Target, MethodBase Caller)> MatHeaderUses()
    {
        var factories = methods.Where(m => m.DeclaringType?.FullName == "OpenCvSharp.Mat" &&
            (m.IsConstructor || m.Name is "FromBorrowedHeader" or "FromNativePointer") &&
            m.GetParameters().FirstOrDefault()?.ParameterType == typeof(IntPtr));
        foreach (var target in factories)
        {
            foreach (var caller in callersByToken[target.MetadataToken].OrderBy(m => m.MetadataToken))
                yield return (target, caller);
        }
    }

    // Read actual IL operands, including ldftn for callbacks and delegate-based destructors.
    // No native libraries are loaded. Only direct references within this assembly are counted.
    private static IEnumerable<int> MethodTokens(MethodBase method)
    {
        if (method.GetMethodBody()?.GetILAsByteArray() is not { } il)
            yield break;
        for (var offset = 0; offset < il.Length;)
        {
            short code = il[offset++];
            if (code == 0xfe)
                code = unchecked((short)(0xfe00 | il[offset++]));
            var type = OperandTypes[code];
            if (type is OperandType.InlineMethod or OperandType.InlineTok)
                yield return BitConverter.ToInt32(il, offset);
            offset += type switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineI or OperandType.ShortInlineVar or OperandType.ShortInlineBrTarget => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, offset),
                _ => 4
            };
        }
    }
}
