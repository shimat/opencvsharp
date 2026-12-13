using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using OpenCvSharp.Analyzers;
using Xunit;

namespace OpenCvSharp.Analyzers.Tests;

public class RowAtAnalyzerTests
{
    // Minimal stub of OpenCvSharp.Mat — lets the analyzer resolve types
    // without requiring the actual OpenCvSharp assembly.
    private const string MatStub = """
        namespace OpenCvSharp
        {
            public class Mat
            {
                public virtual Mat Row(int y) => this;
                public void Dispose() { }
                public ref T At<T>(int i0) where T : unmanaged => throw null!;
                public ref T At<T>(int i0, int i1) where T : unmanaged => throw null!;
            }
            public struct Vec3b { }
        }
        """;

    private static Task Verify(string source, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerTest<RowAtAnalyzer, DefaultVerifier>
        {
            TestCode = MatStub + source,
        };
        test.ExpectedDiagnostics.AddRange(expected);
        return test.RunAsync();
    }

    [Fact]
    public Task DirectChain_ReportsWarning() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                var _ = {|#0:mat.Row(1).At<OpenCvSharp.Vec3b>(2)|};
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0));

    [Fact]
    public Task WrappedAndOverriddenRowCalls_ReportWarning() => Verify(
        """
        class Typed : OpenCvSharp.Mat
        {
            public override OpenCvSharp.Mat Row(int y) => this;
            void M(OpenCvSharp.Mat mat)
            {
                _ = {|#0:(mat.Row(0)).At<int>(3)|};
                _ = {|#1:((OpenCvSharp.Mat)mat.Row(0)).At<int>(3)|};
                _ = {|#2:this.Row(0).At<int>(3)|};
                var row = (mat.Row(0));
                _ = {|#3:(row).At<int>(3)|};
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0),
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(1),
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(2),
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(3));

    [Fact]
    public Task LocalVariable_ReportsWarning() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                var row = mat.Row(1);
                var _ = {|#0:row.At<OpenCvSharp.Vec3b>(2)|};
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0));

    [Fact]
    public Task ReassignedRowOnlyWarnsBeforeReplacement() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                var row = (mat.Row(0));
                _ = {|#0:row.At<int>(3)|};
                row.Dispose();
                row = mat;
                _ = row.At<int>(3);
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0));

    [Fact]
    public Task PossibleWritesToRowSuppressOnlyThatLocal() => Verify(
        """
        class Test
        {
            void Replace(out OpenCvSharp.Mat value, OpenCvSharp.Mat mat) => value = mat;
            void M(OpenCvSharp.Mat mat, bool replace)
            {
                var row = mat.Row(0);
                var other = mat.Row(1);
                if (replace)
                    row = mat;
                _ = row.At<int>(3);
                _ = {|#0:other.At<int>(3)|};
                Replace(out other, mat);
                _ = other.At<int>(3);
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0));

    [Fact]
    public Task NestedAccessAndDeconstructionRespectWriteOrder() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat, bool read)
            {
                var row = mat.Row(0);
                if (read)
                {
                    _ = {|#0:row.At<int>(3)|};
                    (row, _) = (mat, 0);
                    _ = row.At<int>(3);
                }
            }
        }
        """,
        DiagnosticResult.CompilerWarning(RowAtAnalyzer.DiagnosticId).WithLocation(0));

    [Fact]
    public Task TwoArgAt_NoWarning() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                var _ = mat.At<OpenCvSharp.Vec3b>(1, 2);
            }
        }
        """);

    [Fact]
    public Task AtOnFullMatrix_NoWarning() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat)
            {
                var _ = mat.At<OpenCvSharp.Vec3b>(1);
            }
        }
        """);

    [Fact]
    public Task LocalAssignedFromNonRowMethod_NoWarning() => Verify(
        """
        class Test
        {
            void M(OpenCvSharp.Mat mat, OpenCvSharp.Mat other)
            {
                var row = other;
                var _ = row.At<OpenCvSharp.Vec3b>(2);
            }
        }
        """);
}
