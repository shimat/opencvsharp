using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using OpenCvSharp.Analyzers;
using Xunit;

namespace OpenCvSharp.Analyzers.Tests;

public class MatPropertyInLoopConditionAnalyzerTests
{
    private const string MatStub = """
        namespace OpenCvSharp
        {
            public class Mat
            {
                public int Rows { get; }
                public int Cols { get; }
                public int Dims { get; }
                public int Width { get; }
                public int Height { get; }
            }
        }
        """;

    private static Task Verify(string source, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerTest<MatPropertyInLoopConditionAnalyzer, DefaultVerifier>
        {
            TestCode = MatStub + source,
        };
        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }

    [Fact]
    public Task ForLoop_Rows_ReportsInfo() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                for (int i = 0; i < {|#0:mat.Rows|}; i++) { }
            }
        }
        """,
        new DiagnosticResult(MatPropertyInLoopConditionAnalyzer.DiagnosticId, DiagnosticSeverity.Info)
            .WithLocation(0).WithArguments("Rows"));

    [Fact]
    public Task ForLoop_Cols_ReportsInfo() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                for (int j = 0; j < {|#0:mat.Cols|}; j++) { }
            }
        }
        """,
        new DiagnosticResult(MatPropertyInLoopConditionAnalyzer.DiagnosticId, DiagnosticSeverity.Info)
            .WithLocation(0).WithArguments("Cols"));

    [Fact]
    public Task WhileLoop_Rows_ReportsInfo() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat, int i)
            {
                while (i < {|#0:mat.Rows|}) { i++; }
            }
        }
        """,
        new DiagnosticResult(MatPropertyInLoopConditionAnalyzer.DiagnosticId, DiagnosticSeverity.Info)
            .WithLocation(0).WithArguments("Rows"));

    [Theory]
    [InlineData("Dims")]
    [InlineData("Width")]
    [InlineData("Height")]
    public Task DoLoop_ReportsInfo(string property) => Verify(
        $$$"""
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                int i = 0;
                do { i++; } while (i < {|#0:mat.{{{property}}}|});
            }
        }
        """,
        new DiagnosticResult(MatPropertyInLoopConditionAnalyzer.DiagnosticId, DiagnosticSeverity.Info)
            .WithLocation(0).WithArguments(property));

    [Fact]
    public Task CachedLocal_NoDiagnostic() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                int rows = mat.Rows;
                for (int i = 0; i < rows; i++) { }
            }
        }
        """);

    [Fact]
    public Task RowsUsedOutsideLoop_NoDiagnostic() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                int n = mat.Rows;
            }
        }
        """);
}
