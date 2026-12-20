using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace OpenCvSharp.Analyzers;

/// <summary>
/// Detects <c>mat.Row()</c> or <c>mat.Col()</c> called inside a loop body,
/// where each call creates a new view over the same pixels.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RowColInLoopBodyAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "OCVS003";

    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Mat.Row() / Mat.Col() called inside a loop",
        messageFormat: "Mat.{0}() calls native code via P/Invoke and allocates a Mat header per call. " +
                       "For 2-D pixel access, acquire a view with AsView<T>() and call view.AsRows() before the loop.",
        category: "Performance",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "Row and Col share pixels but create a managed wrapper and a native header. " +
                     "For a stable 2-D buffer, use rows[y][x] after calling view.AsRows() once. " +
                     "If the operation requires a Mat, dispose each view with using.",
        helpLinkUri: "https://github.com/shimat/opencvsharp/issues/1775");

    private static readonly ImmutableHashSet<string> RowColMethods =
        ImmutableHashSet.Create(StringComparer.Ordinal, "Row", "Col");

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
        var invocation = (InvocationExpressionSyntax)context.Node;

        if (invocation.Expression is not MemberAccessExpressionSyntax ma)
            return;

        var methodName = ma.Name.Identifier.ValueText;
        if (!RowColMethods.Contains(methodName))
            return;

        var symbol = context.SemanticModel.GetSymbolInfo(invocation).Symbol as IMethodSymbol;
        if (symbol?.ContainingType?.ToDisplayString() != "OpenCvSharp.Mat")
            return;

        if (IsInsideLoopBody(invocation))
            context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation(), methodName));
    }

    private static bool IsInsideLoopBody(SyntaxNode node)
    {
        for (var current = node.Parent; current is not null; current = current.Parent)
        {
            // Function boundaries: stop searching upward
            if (current is MethodDeclarationSyntax
                         or LocalFunctionStatementSyntax
                         or LambdaExpressionSyntax
                         or AnonymousMethodExpressionSyntax)
                return false;

            // Loop constructs: only flag when node is inside the loop body (Statement),
            // not in the initializer, condition, or iterator of a for/foreach.
            StatementSyntax? loopBody = current switch
            {
                ForStatementSyntax f       => f.Statement,
                WhileStatementSyntax w     => w.Statement,
                DoStatementSyntax d        => d.Statement,
                ForEachStatementSyntax fe  => fe.Statement,
                _                          => null,
            };
            if (loopBody is not null)
                return loopBody.FullSpan.Contains(node.FullSpan);
        }
        return false;
    }
}
