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
    [InlineData("asTyped")]
    [InlineData("identity")]
    [InlineData("typedIdentity")]
    [InlineData("expressionRow")]
    [InlineData("expressionCol")]
    [InlineData("expressionDiag")]
    [InlineData("expressionRoi")]
    [InlineData("assigned")]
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

    private static Mat AssignIdentityBack(Mat parent)
    {
        using var alias = parent.Plus().ToMat();
        Assert.Equal(parent.Data, alias.Data);
        alias.AssignTo(parent);
        return parent.Row(0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DoubleTransposeRetainsAliasedArrayUntilResultIsDisposed(bool typed)
    {
        using var result = TransposeWrappedArray(typed, twice: true, out var array);
        Collect();
        Assert.True(array.IsAlive);
        VerifyWrite(result, array, 0);
        result.Dispose();
        Collect();
        Assert.False(array.IsAlive);
        GC.KeepAlive(result);
    }

    [Fact]
    public void SingleTransposeDoesNotRetainCopiedArray()
    {
        using var result = TransposeWrappedArray(typed: true, twice: false, out var array);
        Collect();
        Assert.False(array.IsAlive);
        Assert.Equal((byte)6, result.At<byte>(2, 1));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat TransposeWrappedArray(bool typed, bool twice, out WeakReference array)
    {
        byte[] data = [1, 2, 3, 4, 5, 6];
        array = new WeakReference(data);
        using var source = Mat<byte>.WrapPixelData(2, 3, data);
        var expression = source.T();
        if (twice)
            expression = expression.T();
        return typed ? expression.ToMat<byte>() : expression.ToMat();
    }

    [Fact]
    public void ReleaseDropsOnlyThisHeadersPin()
    {
        using var parent = CreateParent(out var array);
        using var alias = parent.AsTyped<byte>();
        parent.Release();
        Collect();
        VerifyWrite(alias, array, 0);
        alias.Release();
        Collect();
        Assert.False(array.IsAlive);
        GC.KeepAlive(parent);
        GC.KeepAlive(alias);
    }

    [Fact]
    public void InPlaceRowChangesKeepTheArrayPinned()
    {
        using var parent = CreateParent(out var array);
        parent.Reserve(4);
        parent.PopBack();
        parent.Resize(4, Scalar.All(0));
        Collect();
        VerifyWrite(parent, array, 0);
    }

    [Theory]
    [InlineData("resize")]
    [InlineData("push")]
    [InlineData("create")]
    [InlineData("buffer")]
    public void ReplacingStorageDropsTheArrayPin(string operation)
    {
        using var parent = CreateParent(out var array);
        switch (operation)
        {
            case "resize": parent.Resize(5); break;
            case "push": parent.PushBack(parent); break;
            case "create": parent.Create(8, 4, MatType.CV_8UC1); break;
            case "buffer": parent.ReserveBuffer(64); break;
        }
        Collect();
        Assert.False(array.IsAlive);
        GC.KeepAlive(parent);
    }

    [Fact]
    public void ReallocationReleasesOnlyTheReplacedHeadersPin()
    {
        using var parent = CreateParent(out var array);
        using var child = parent.AsTyped<byte>();
        parent.Reserve(16);
        Assert.NotEqual(child.Data, parent.Data);
        Collect();
        VerifyWrite(child, array, 0);
        child.Dispose();
        Collect();
        Assert.False(array.IsAlive);
        GC.KeepAlive(parent);
    }

    [Fact]
    public void UntrackedAliasDoesNotUnpinDestination()
    {
        using var parent = CreateParent(out var array);
        using (var alias = Mat.WrapPixelData(4, 4, MatType.CV_8UC1, parent.Data))
            alias.AssignTo(parent);
        Collect();
        Assert.True(array.IsAlive);
        parent.Dispose();
        Collect();
        Assert.False(array.IsAlive);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Mat CreateParent(out WeakReference array)
    {
        var data = new byte[16];
        array = new WeakReference(data);
        return Mat.WrapPixelData(4, 4, MatType.CV_8UC1, data);
    }

    [Theory]
    [InlineData("direct", 0)]
    [InlineData("roi", 5)]
    [InlineData("submat", 5)]
    [InlineData("row", 4)]
    [InlineData("col", 1)]
    [InlineData("diag", 0)]
    [InlineData("reshape", 0)]
    [InlineData("assign", 0)]
    public void CpuMappingKeepsSharedArray(string path, int offset)
    {
        var enabled = Cv2.Ocl.UseOpenCL();
        try
        {
            Cv2.Ocl.SetUseOpenCL(false);
            using var parent = CreateParent(out var array);
            var address = parent.Data;
            using var original = parent.GetUMat(AccessFlag.RW, UMatUsageFlags.None);
            using var view = path switch
            {
                "direct" => original,
                "roi" => new UMat(original, new Rect(1, 1, 2, 2)),
                "submat" => original.SubMat(1, 3, 1, 3),
                "row" => original.Row(1),
                "col" => original.Col(1),
                "diag" => original.Diag(),
                "reshape" => original.ReshapeChannels(1, 2),
                "assign" => new UMat(),
                _ => throw new ArgumentOutOfRangeException(nameof(path)),
            };
            if (path == "assign")
                original.AssignTo(view);
            if (!ReferenceEquals(original, view))
                original.Dispose();
            parent.Dispose();
            Collect();
            Assert.True(array.IsAlive);
            using var mapped = view.GetMat(AccessFlag.RW);
            Assert.Equal(address + offset, mapped.Data);
            using var child = mapped.Row(0);
            mapped.Dispose();
            view.Dispose();
            Collect();
            Assert.True(array.IsAlive);
            VerifyWrite(child, array, offset);
            child.Dispose();
            Collect();
            Assert.False(array.IsAlive);
            GC.KeepAlive(parent);
        }
        finally
        {
            Cv2.Ocl.SetUseOpenCL(enabled);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void VerifyWrite(Mat child, WeakReference array, int offset)
    {
        child.Set(0, 0, (byte)42);
        Assert.Equal(42, Assert.IsType<byte[]>(array.Target)[offset]);
    }

    [Fact]
    public void ReassignmentReleasesOnlyTheReplacedArray()
    {
        using var destination = CreateParent(out var previous);
        using var source = CreateParent(out var current);
        source.AssignTo(destination);
        source.Dispose();
        Collect();
        Assert.False(previous.IsAlive);
        Assert.True(current.IsAlive);
        VerifyWrite(destination, current, 0);
        destination.Dispose();
        Collect();
        Assert.False(current.IsAlive);
    }

    [Fact]
    public void ExplicitTypeAssignmentStillCopiesIntoDestination()
    {
        using var destination = CreateParent(out var previous);
        using var source = CreateParent(out var current);
        source.Set(0, 0, (byte)17);
        source.AssignTo(destination, MatType.CV_8UC1);
        Assert.NotEqual(source.Data, destination.Data);
        source.Dispose();
        Collect();
        Assert.False(current.IsAlive);
        Assert.True(previous.IsAlive);
        Assert.Equal(17, destination.At<byte>(0, 0));
        VerifyWrite(destination, previous, 0);
    }

    [Fact]
    public void UnreachableViewsReleasePinThroughSafeHandle()
    {
        var array = DropViews();
        Collect();
        Collect();
        Assert.False(array.IsAlive);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference DropViews()
    {
        using var parent = CreateParent(out var array);
        _ = parent.Plus().ToMat();
        return array;
    }

    [Fact]
    public void UMatAssignmentRetainsOnlyAliasedStorage()
    {
        var enabled = Cv2.Ocl.UseOpenCL();
        try
        {
            Cv2.Ocl.SetUseOpenCL(false);
            using var parent = CreateParent(out var array);
            using var destination = parent.GetUMat(AccessFlag.RW, UMatUsageFlags.None);
            using (var borrowed = Mat.WrapPixelData(4, 4, MatType.CV_8UC1, parent.Data))
            using (var alias = borrowed.GetUMat(AccessFlag.RW, UMatUsageFlags.None))
            using (var roi = alias.SubMat(1, 3, 1, 3))
            {
                parent.Dispose();
                roi.AssignTo(destination);
            }

            Collect();
            Assert.True(array.IsAlive);
            using (var mapped = destination.GetMat(AccessFlag.RW))
                VerifyWrite(mapped, array, 5);

            using var other = new UMat(2, 2, MatType.CV_8UC1);
            other.AssignTo(destination);
            Collect();
            Assert.False(array.IsAlive);
            GC.KeepAlive(destination);
        }
        finally
        {
            Cv2.Ocl.SetUseOpenCL(enabled);
        }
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
        var parent = Mat.WrapPixelData(4, 4, MatType.CV_8UC1, data);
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
                "reshape" => parent.ReshapeChannels(1, 2),
                "typed" => typed.SubMat(roi),
                "asTyped" => parent.AsTyped<byte>(),
                "identity" => parent.Plus().ToMat(),
                "typedIdentity" => parent.Plus().ToMat<byte>(),
                "expressionRow" => typed.T().T().Row(1).ToMat<byte>(),
                "expressionCol" => typed.T().T().Col(1).ToMat<byte>(),
                "expressionDiag" => typed.T().T().Diag().ToMat<byte>(),
                "expressionRoi" => typed.T().T().SubMat(1, 3, 1, 3).ToMat<byte>(),
                "assigned" => AssignIdentityBack(parent),
                _ => throw new ArgumentOutOfRangeException(nameof(survivor)),
            };
        }
    }
}
