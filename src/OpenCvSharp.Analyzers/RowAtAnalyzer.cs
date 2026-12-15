using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace OpenCvSharp.Analyzers;

/// <summary>
/// Detects the misuse pattern <c>mat.Row(i).At&lt;T&gt;(col)</c> where the column index is
/// silently interpreted as a row index, causing out-of-bounds memory access.
/// </summary>
/// <remarks>
/// <para>
/// <c>Mat.Row(i)</c> returns a 1×N submatrix. <c>At&lt;T&gt;(int i0)</c> on a 2D matrix
/// treats <c>i0</c> as the row index (dimension 0), not a column index. The resulting
/// address is <c>data + step * col</c> — jumping entire rows past the end of the submatrix.
/// </para>
/// <para>
/// Use <c>mat.At&lt;T&gt;(row, col)</c> or <c>mat.AsView&lt;T&gt;()</c> instead.
/// See https://github.com/shimat/opencvsharp/issues/1775
/// </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RowAtAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "OCVS001";

    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "At<T>(int) called on a Mat row submatrix",
        messageFormat: "At<T>(int) on the 1-row Mat returned by Row() treats the argument as a row index, " +
                       "not a column index, silently producing wrong results or out-of-bounds access. " +
                       "Use mat.At<T>(row, col) or a typed view from mat.AsView<T>() instead.",
        category: "Correctness",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Mat.Row(i) returns a 2D 1×N submatrix. At<T>(int i0) interprets i0 as a row " +
                     "index (dimension 0), not a column index. Access the parent matrix directly: " +
                     "mat.At<T>(row, col), or obtain a typed view with mat.AsView<T>() and call view.AsRows() before the loop.",
        helpLinkUri: "https://github.com/shimat/opencvsharp/issues/1775");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
    }

    private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
    {
        var atInvocation = (InvocationExpressionSyntax)context.Node;

        var receiver = GetAtReceiver(atInvocation, context.SemanticModel);
        if (receiver is null)
            return;

        // Case 1: direct chain — mat.Row(i).At<T>(c)
        if (IsMatRowCall(receiver, context.SemanticModel))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, atInvocation.GetLocation()));
            return;
        }

        // Case 2: local variable — var row = mat.Row(i); row.At<T>(c)
        if (receiver is IdentifierNameSyntax identifier &&
            context.SemanticModel.GetSymbolInfo(identifier).Symbol is ILocalSymbol local &&
            IsUnchangedRowLocal(local, identifier, context.SemanticModel))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, atInvocation.GetLocation()));
        }
    }

    // OCVS004 defers to OCVS001 only when this exact chain is recognized.
    internal static bool IsDirectRowAtCall(InvocationExpressionSyntax expr, SemanticModel model)
        => GetAtReceiver(expr, model) is { } receiver && IsMatRowCall(receiver, model);

    private static ExpressionSyntax? GetAtReceiver(InvocationExpressionSyntax expr, SemanticModel model)
    {
        if (expr.Expression is not MemberAccessExpressionSyntax ma ||
            ma.Name.Identifier.ValueText != "At" || expr.ArgumentList.Arguments.Count != 1)
            return null;

        var sym = model.GetSymbolInfo(expr).Symbol as IMethodSymbol;
        if (sym is not { Parameters.Length: 1 } ||
            sym.ContainingType?.ToDisplayString() != "OpenCvSharp.Mat" ||
            sym.Parameters[0].Type.SpecialType != SpecialType.System_Int32)
            return null;

        return Unwrap(ma.Expression);
    }

    private static ExpressionSyntax Unwrap(ExpressionSyntax expr)
    {
        while (true)
        {
            switch (expr)
            {
                case ParenthesizedExpressionSyntax parentheses:
                    expr = parentheses.Expression;
                    break;
                case CastExpressionSyntax cast:
                    expr = cast.Expression;
                    break;
                default:
                    return expr;
            }
        }
    }

    /// <summary>
    /// Returns true when <paramref name="expr"/> is a call to <c>OpenCvSharp.Mat.Row(int)</c>.
    /// </summary>
    private static bool IsMatRowCall(ExpressionSyntax expr, SemanticModel model)
    {
        if (expr is not InvocationExpressionSyntax inv)
            return false;
        if (inv.Expression is not MemberAccessExpressionSyntax ma)
            return false;
        if (ma.Name.Identifier.ValueText != "Row")
            return false;

        var sym = model.GetSymbolInfo(inv).Symbol as IMethodSymbol;
        while (sym?.OverriddenMethod is { } overridden)
            sym = overridden;
        return sym?.ContainingType?.ToDisplayString() == "OpenCvSharp.Mat";
    }

    private static bool IsUnchangedRowLocal(ILocalSymbol local, IdentifierNameSyntax use, SemanticModel model)
    {
        var syntaxRef = local.DeclaringSyntaxReferences.FirstOrDefault();
        if (syntaxRef?.GetSyntax() is not VariableDeclaratorSyntax { Initializer.Value: { } initializer } declaration ||
            !IsMatRowCall(Unwrap(initializer), model))
            return false;

        // A using variable cannot be reassigned.
        if (local.IsUsing)
            return true;

        if (declaration.Span.End > use.SpanStart)
            return false;

        // A row local may be declared in a block, a for initializer or top-level code.
        // Only inspect potential writes between its initializer and this particular use.
        var span = TextSpan.FromBounds(declaration.Span.End, use.SpanStart);
        foreach (var node in use.SyntaxTree.GetRoot().DescendantNodes(span))
        {
            var target = node switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left,
                ArgumentSyntax arg when arg.RefKindKeyword.Kind() is SyntaxKind.RefKeyword or SyntaxKind.OutKeyword
                    => arg.Expression,
                RefExpressionSyntax reference => reference.Expression,
                _ => null
            };
            if (target is not null && span.Contains(target.Span) && TargetsLocal(target))
                return false;
        }
        return true;

        bool TargetsLocal(ExpressionSyntax target) => Unwrap(target) switch
        {
            IdentifierNameSyntax id => id.Identifier.ValueText == local.Name &&
                SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(id).Symbol, local),
            TupleExpressionSyntax tuple => tuple.Arguments.Any(arg => TargetsLocal(arg.Expression)),
            _ => false
        };
    }
}
