using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

if (args.Length is < 3 or > 4)
{
    Console.Error.WriteLine("Usage: BindingAudit OpenCvSharp.dll OpenCvSharpExtern-directory inventory.tsv [exports.txt]");
    return 2;
}

var assembly = Assembly.LoadFrom(args[0]);
const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static |
                           BindingFlags.Instance | BindingFlags.DeclaredOnly;
var methods = assembly.GetTypes().SelectMany(t => t.GetMethods(flags).Cast<MethodBase>()
    .Concat(t.GetConstructors(flags))).ToArray();
var imports = methods.Select(m => (Method: m, Import: m.GetCustomAttribute<LibraryImportAttribute>()))
    .Where(i => i.Import?.LibraryName == "OpenCvSharpExtern")
    .ToLookup(i => i.Import!.EntryPoint ?? i.Method.Name, i => i.Method, StringComparer.Ordinal);
var opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
    .Select(f => (OpCode)f.GetValue(null)!).ToDictionary(op => op.Value, op => op.OperandType);
var references = methods.SelectMany(m => MethodTokens(m, opcodes).Distinct().Select(token => (token, m)))
    .ToLookup(pair => pair.token, pair => pair.m);
var native = ReadHeaders(args[1]).ToLookup(n => n.Name, StringComparer.Ordinal);
if (!imports.Any() || !native.Any())
    throw new InvalidDataException("Expected both managed imports and CVAPI definitions.");

var exports = args.Length == 4 ? File.ReadLines(args[3]).Select(s => s.Trim()).Where(s => s.Length > 0)
    .ToHashSet(StringComparer.Ordinal) : null;
var names = imports.Select(g => g.Key).Union(native.Select(g => g.Key)).Union(exports ?? [])
    .Order(StringComparer.Ordinal);
using var output = new StreamWriter(args[2]);
output.WriteLine("Symbol\tManaged\tVisibility\tManagedArity\tCallers\tNative\tNativeArity\tExported");
var errors = 0;
if (exports is not null && !exports.Contains("core_getBindingAbiVersion"))
{
    Console.Error.WriteLine("Missing core_getBindingAbiVersion export. Every native profile must provide the binding ABI.");
    errors++;
}
foreach (var name in names)
{
    var definitions = native[name].ToArray();
    foreach (var method in imports[name].DefaultIfEmpty())
    {
        if (method is not null)
        {
            var arity = method.GetParameters().Length;
            if (definitions.Length == 0)
            {
                Console.Error.WriteLine($"{name}: missing CVAPI definition for {method.Name}");
                errors++;
            }
            foreach (var definition in definitions.Where(d => d.Arity != arity))
            {
                Console.Error.WriteLine($"{definition.Location}: {name} has {definition.Arity} parameters, {method.Name} imports {arity}");
                errors++;
            }
        }
        var callers = method is null ? "" : string.Join(";", references[method.MetadataToken]
            .Select(m => $"{m.DeclaringType?.FullName}.{m.Name}").Distinct().Order(StringComparer.Ordinal));
        output.WriteLine(string.Join('\t', name, method?.Name, method?.IsPublic, method?.GetParameters().Length,
            callers, string.Join(";", definitions.Select(n => n.Location)),
            string.Join(";", definitions.Select(n => n.Arity)), exports?.Contains(name)));
    }
}
Console.WriteLine($"{imports.Sum(g => g.Count())} imports, {imports.Count} entry points, {native.Count} header symbols, {errors} errors.");
return errors == 0 ? 0 : 1;

// Read actual IL operands, including ldftn for callbacks and delegate-based destructors.
// No native libraries are loaded. Only direct references within this assembly are counted.
static IEnumerable<int> MethodTokens(MethodBase method, Dictionary<short, OperandType> opcodes)
{
    if (method.GetMethodBody()?.GetILAsByteArray() is not { } il)
        yield break;
    for (var i = 0; i < il.Length;)
    {
        short code = il[i++];
        if (code == 0xfe)
            code = unchecked((short)(0xfe00 | il[i++]));
        var type = opcodes[code];
        if (type is OperandType.InlineMethod or OperandType.InlineTok)
            yield return BitConverter.ToInt32(il, i);
        i += type switch
        {
            OperandType.InlineNone => 0,
            OperandType.ShortInlineI or OperandType.ShortInlineVar or OperandType.ShortInlineBrTarget => 1,
            OperandType.InlineVar => 2,
            OperandType.InlineI8 or OperandType.InlineR => 8,
            OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i),
            _ => 4
        };
    }
}

// Inventory all profiles together. Track the actual macro invocations for vector and warper exports.
static IEnumerable<(string Name, string Location, int Arity)> ReadHeaders(string root)
{
    var function = new Regex(@"CVAPI\s*\([^)]*\)\s+([\w#]+)\s*\(([^)]*)\)");
    foreach (var file in Directory.EnumerateFiles(root, "*.h", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
    {
        var text = Regex.Replace(File.ReadAllText(file), @"/\*[\s\S]*?\*/|//[^\n]*",
            m => new string('\n', m.Value.Count(c => c == '\n')));
        var macros = new Dictionary<string, string>();
        text = Regex.Replace(text, @"(?m)^#define\s+(\w+)\((\w+)[^)]*\)[^\n]*\\\r?\n(?:[^\n]*\\\r?\n)*[^\n]*", m =>
        {
            if (m.Value.Contains("CVAPI("))
                macros.Add(m.Groups[1].Value, m.Value.Replace("##" + m.Groups[2].Value + "##", "@"));
            return new string('\n', m.Value.Count(c => c == '\n'));
        });
        foreach (var (macro, body) in macros)
            text = Regex.Replace(text, $@"(?m)^{macro}\((\w+)[^\n]*", m =>
                Regex.Replace(body, @"\\\r?\n", " ").Replace("@", m.Groups[1].Value));
        var offset = 0;
        var line = 1;
        foreach (Match match in function.Matches(text))
        {
            line += text.AsSpan(offset, match.Index - offset).Count('\n');
            offset = match.Index;
            var parameters = match.Groups[2].Value.Trim();
            var arity = parameters is "" or "void" ? 0 : 1;
            var depth = 0;
            foreach (var c in parameters)
            {
                if (c == '<') depth++;
                if (c == '>') depth--;
                if (c == ',' && depth == 0) arity++;
            }
            yield return (match.Groups[1].Value, $"{Path.GetFileName(file)}:{line}", arity);
        }
    }
}
