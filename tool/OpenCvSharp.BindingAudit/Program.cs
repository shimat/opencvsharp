if (AuditOptions.Parse(args) is not { } options)
{
    Console.Error.WriteLine(AuditOptions.Usage);
    return 2;
}

// Join by exported name. Several managed signatures can share one native entry point.
var managed = ManagedBindings.Load(options.AssemblyPath);
var native = NativeHeaders.Read(options.HeaderDirectory).ToLookup(d => d.Name, StringComparer.Ordinal);
if (managed.Imports.Count == 0 || native.Count == 0)
    throw new InvalidDataException("Expected both managed imports and CVAPI definitions.");

var exports = options.ReadExports();
var bindings = Binding.Match(managed, native, exports).ToArray();

var errors = WasmAudit.Check(options.HeaderDirectory, native);
if (options.ProxyReport is not null)
    errors += MatProxyAudit.Check(native.SelectMany(group => group), options.ProxyReport);
errors += Binding.Check(bindings, exports);

AuditReports.WriteInventory(options.InventoryPath, bindings);
if (options.MatReport is not null)
    AuditReports.WriteMatReview(options.MatReport, bindings, managed);

var importCount = managed.Imports.Sum(group => group.Count());
Console.WriteLine($"{importCount} imports, {managed.Imports.Count} entry points, {native.Count} header symbols, {errors} errors.");
return errors == 0 ? 0 : 1;

sealed record AuditOptions(string AssemblyPath, string HeaderDirectory, string InventoryPath,
    string? ExportPath, string? MatReport, string? ProxyReport)
{
    public const string Usage = "Usage: BindingAudit OpenCvSharp.dll OpenCvSharpExtern-directory inventory.tsv [exports.txt] [--mat-review report.tsv] [--check-mat-proxies report.tsv]";

    public static AuditOptions? Parse(string[] args)
    {
        // Both named options follow the positional arguments in the order shown above.
        var proxyReport = ReadTrailingOption("--check-mat-proxies");
        var matReport = ReadTrailingOption("--mat-review");
        if (args.Length is < 3 or > 4 || args.Contains("--mat-review") || args.Contains("--check-mat-proxies"))
            return null;

        return new(args[0], args[1], args[2], args.ElementAtOrDefault(3), matReport, proxyReport);

        string? ReadTrailingOption(string name)
        {
            if (args.Length < 5 || args[^2] != name)
                return null;
            var path = args[^1];
            args = args[..^2];
            return path;
        }
    }

    public HashSet<string>? ReadExports() => ExportPath is null ? null : File.ReadLines(ExportPath)
        .Select(line => line.Trim())
        .Where(line => line.Length > 0)
        .ToHashSet(StringComparer.Ordinal);
}
