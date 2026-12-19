using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

string? matReport = null;
string? proxyReport = null;
if (args.Length >= 5 && args[^2] == "--check-mat-proxies")
{
    proxyReport = args[^1];
    args = args[..^2];
}
if (args.Length >= 5 && args[^2] == "--mat-review")
{
    matReport = args[^1];
    args = args[..^2];
}
if (args.Length is < 3 or > 4 || args.Contains("--mat-review") || args.Contains("--check-mat-proxies"))
{
    Console.Error.WriteLine("Usage: BindingAudit OpenCvSharp.dll OpenCvSharpExtern-directory inventory.tsv [exports.txt] [--mat-review report.tsv] [--check-mat-proxies report.tsv]");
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
using var review = matReport is null ? null : new StreamWriter(matReport);
review?.WriteLine("Symbol\tLocation\tPosition\tDeclaration\tKind\tManagedParameter\tCallers\tEvidence\tManagedSignature");
output.WriteLine("Symbol\tManaged\tVisibility\tManagedArity\tCallers\tNative\tNativeArity\tExported");
var errors = 0;
if (proxyReport is not null)
    errors += MatProxyAudit.Check(native.SelectMany(group => group), proxyReport);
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
        if (review is not null)
        {
            foreach (var definition in definitions)
                WriteMatParameters(review, definition, method, callers);
        }
        output.WriteLine(string.Join('\t', name, method?.Name, method?.IsPublic, method?.GetParameters().Length,
            callers, string.Join(";", definitions.Select(n => n.Location)),
            string.Join(";", definitions.Select(n => n.Arity)), exports?.Contains(name)));
    }
}
if (review is not null)
{
    // Callbacks can receive borrowed pointers without a corresponding Mat parameter on the export.
    foreach (var target in methods.Where(m => m.DeclaringType?.FullName == "OpenCvSharp.Mat" &&
        (m.IsConstructor || m.Name is "FromBorrowedHeader" or "FromNativePointer") &&
        m.GetParameters().FirstOrDefault()?.ParameterType == typeof(IntPtr)))
    {
        foreach (var caller in references[target.MetadataToken].OrderBy(m => m.MetadataToken))
            review.WriteLine($"Mat.{target.Name.TrimStart('.')}\t\t\t{target}\tHeaderUse\t\t{caller.DeclaringType?.FullName}.{caller.Name}\t\t{caller}");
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
static IEnumerable<Definition> ReadHeaders(string root)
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
        var matches = function.Matches(text);
        for (var index = 0; index < matches.Count; index++)
        {
            var match = matches[index];
            line += text.AsSpan(offset, match.Index - offset).Count('\n');
            offset = match.Index;
            var parameters = match.Groups[2].Value.Trim();
            var parts = SplitParameters(parameters).ToArray();
            var end = index + 1 < matches.Count ? matches[index + 1].Index : text.Length;
            yield return new Definition(match.Groups[1].Value, $"{Path.GetFileName(file)}:{line}", parts,
                text.AsMemory(match.Index + match.Length, end - match.Index - match.Length));
        }
    }
}

static IEnumerable<string> SplitParameters(string parameters)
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

static void WriteMatParameters(TextWriter writer, Definition definition,
    MethodBase? method, string callers)
{
    var managed = method?.GetParameters();
    var parameters = definition.Parameters;
    for (var i = 0; i < parameters.Length; i++)
    {
        if (!parameters[i].Contains("Mat", StringComparison.Ordinal) &&
            !parameters[i].Contains("OutputArrayProxy", StringComparison.Ordinal)) continue;
        var declaration = Regex.Replace(parameters[i], @"\s+", " ");
        var parameter = managed?.ElementAtOrDefault(i);
        // A fixed-type proxy can still expose a mutable Mat through OpenCV's getMatRef or assign.
        var proxy = Regex.Match(declaration, @"^(?:const )?interop::(InputOutputArrayProxy|OutputArrayProxy)\b");
        if (proxy.Success)
        {
            writer.WriteLine(string.Join('\t', definition.Name, definition.Location, i + 1, declaration,
                proxy.Groups[1].Value, parameter, callers, "", method));
            continue;
        }
        var match = Regex.Match(declaration, @"^(?<const>const )?(?:cv:: *)?Mat\b *(?<const>const\b *)?(?:(?<indirect>\* *(?:const *)?\*)|\*|&) *(?<name>\w*)");
        if (!match.Success) continue;
        var kind = match.Groups["const"].Success ? "Const" : "Direct";
        var evidence = "";
        if (match.Groups["indirect"].Success)
        {
            var type = parameter?.ParameterType;
            var array = type?.IsArray == true || type == typeof(ReadOnlySpan<IntPtr>) || type == typeof(Span<IntPtr>);
            kind = parameter?.IsOut == true ? "OutHeader" : array ? "Array" : "Indirect";
            evidence = FindEvidence(definition.Region.Span, match.Groups["name"].Value);
        }
        writer.WriteLine(string.Join('\t', definition.Name, definition.Location, i + 1, declaration, kind, parameter, callers, evidence, method));
    }
}

// Lexical hints only. A region extends to the next CVAPI and can include helper functions.
static string FindEvidence(ReadOnlySpan<char> region, string name)
{
    if (name.Length == 0) return "";
    var target = $@"\*\s*{name}\b\s*";
    if (Regex.IsMatch(region, target + @"=\s*&")) return "Address";
    if (Regex.IsMatch(region, target + @"=\s*new\s+(?:cv::)?Mat\b")) return "NewMat";
    if (Regex.IsMatch(region, target + @"\[[^\]]+\]\s*=(?!=)")) return "ElementAssignment";
    if (Regex.IsMatch(region, @"copyTo\s*\(\s*" + target + @"\[")) return "ElementCopy";
    return "";
}

record Definition(string Name, string Location, string[] Parameters, ReadOnlyMemory<char> Region)
{
    public int Arity => Parameters.Length;
}
