using System.Runtime.CompilerServices;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class MatPinningTest
{
    [Theory]
    [InlineData("parent")]
    [InlineData("submat")]
    [InlineData("roi")]
    [InlineData("ranges")]
    [InlineData("row")]
    [InlineData("col")]
    [InlineData("diag")]
    [InlineData("reshape")]
    [InlineData("typed")]
    public void ArrayLivesUntilLastHeaderIsDisposed(string survivor)
    {
        using var remaining = CreateSurvivor(survivor, out var array);
        Collect();
        Assert.True(array.IsAlive);
        remaining.Dispose();
        Collect();
        Assert.False(array.IsAlive);
        GC.KeepAlive(remaining);
    }

    private static void Collect()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat CreateSurvivor(string survivor, out WeakReference array)
    {
        var data = new byte[16];
        array = new WeakReference(data);
        var parent = Mat.FromPixelData(4, 4, MatType.CV_8UC1, data);
        var roi = new Rect(0, 0, 2, 2);
        if (survivor == "parent")
        {
            parent.SubMat(roi).Dispose();
            return parent;
        }

        using (parent)
        {
            using var typed = new Mat<byte>(parent);
            return survivor switch
            {
                "submat" => parent.SubMat(roi),
                "roi" => new Mat(parent, roi),
                "ranges" => parent.SubMat([new Range(0, 2), new Range(0, 2)]),
                "row" => parent.Row(0),
                "col" => parent.Col(0),
                "diag" => parent.Diag(),
                "reshape" => parent.Reshape(1, 2),
                "typed" => typed.SubMat(roi),
                _ => throw new ArgumentOutOfRangeException(nameof(survivor)),
            };
        }
    }
}
