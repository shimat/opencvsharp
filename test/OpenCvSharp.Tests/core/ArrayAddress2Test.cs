using System.Runtime.CompilerServices;
using OpenCvSharp.Internal.Util;
using Xunit;

namespace OpenCvSharp.Tests.Core;

public class ArrayAddress2Test
{
    [Fact]
    public void ConstructorWithNullRowThrowsAndDoesNotLeaveEarlierRowsPinned()
    {
        var row = ConstructWithNullSecondRow();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // A leaked pinned GCHandle is a strong root, so it would keep the row alive.
        Assert.False(row.TryGetTarget(out _));
    }

    // Not inlined so that no strong reference to the row survives in the caller's frame.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference<int[]> ConstructWithNullSecondRow()
    {
        var row = new int[16];
        int[][] array = [row, null!];

        var ex = Assert.Throws<ArgumentException>(() => { using var address = new ArrayAddress2<int>(array); });
        Assert.Equal("array[1] is not valid array object.", ex.Message);

        return new WeakReference<int[]>(row);
    }
}
