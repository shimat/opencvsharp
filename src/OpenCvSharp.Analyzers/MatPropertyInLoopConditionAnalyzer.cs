using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace OpenCvSharp.Analyzers;

/// <summary>
/// Detects <c>mat.Rows</c>, <c>mat.Cols</c>, <c>mat.Dims</c>, <c>mat.Width</c>, or <c>mat.Height</c>
/// used in loop conditions, where each property read requires a P/Invoke call.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MatPropertyInLoopConditionAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "OCVS002";

    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Mat property accessed in loop condition",
        messageFormat: "Reading Mat.{0} calls native code via P/Invoke. Cache the value before the loop if it stays constant.",
        category: "Performance",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "Each evaluation of Mat.Rows, Cols, Dims, Width or Height crosses the managed/native boundary. " +
                     "If the value can change during the loop, keep reading it in the condition.",
        helpLinkUri: "https://github.com/shimat/opencvsharp/issues/1775");

    // Properties on OpenCvSharp.Mat that are P/Invoke calls
    private static readonly ImmutableHashSet<string> ExpensiveProperties =
        ImmutableHashSet.Create(StringComparer.Ordinal, "Rows", "Cols", "Dims", "Width", "Height");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeFor,     SyntaxKind.ForStatement);
        context.RegisterSyntaxNodeAction(AnalyzeWhile,   SyntaxKind.WhileStatement);
        context.RegisterSyntaxNodeAction(AnalyzeDo,      SyntaxKind.DoStatement);
    }

    private static void AnalyzeFor(SyntaxNodeAnalysisContext context)
    {
        var forLoop = (ForStatementSyntax)context.Node;
        if (forLoop.Condition is not null)
            CheckExpression(forLoop.Condition, context);
    }

    private static void AnalyzeWhile(SyntaxNodeAnalysisContext context)
    {
        var whileLoop = (WhileStatementSyntax)context.Node;
        CheckExpression(whileLoop.Condition, context);
    }

    private static void AnalyzeDo(SyntaxNodeAnalysisContext context)
    {
        var doLoop = (DoStatementSyntax)context.Node;
        CheckExpression(doLoop.Condition, context);
    }

    private static void CheckExpression(ExpressionSyntax condition, SyntaxNodeAnalysisContext context)
    {
        foreach (var node in condition.DescendantNodesAndSelf())
        {
            if (node is not MemberAccessExpressionSyntax ma)
                continue;

            var propName = ma.Name.Identifier.ValueText;
            if (!ExpensiveProperties.Contains(propName))
                continue;

            var symbol = context.SemanticModel.GetSymbolInfo(ma).Symbol as IPropertySymbol;
            if (symbol?.ContainingType?.ToDisplayString() != "OpenCvSharp.Mat")
                continue;

            context.ReportDiagnostic(Diagnostic.Create(Rule, ma.GetLocation(), propName));
        }
    }
}
