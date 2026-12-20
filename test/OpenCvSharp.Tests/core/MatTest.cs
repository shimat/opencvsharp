using Xunit;

// ReSharper disable ReturnValueOfPureMethodIsNotUsed

namespace OpenCvSharp.Tests.Core;

public class MatTest : TestBase
{
    private static readonly int[] OneToFour = { 1, 2, 3, 4 };

    private readonly ITestOutputHelper testOutputHelper;

    public MatTest(ITestOutputHelper testOutputHelper)
    {
        this.testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void MatOfTAllowsEquivalentPixelTypes()
    {
        using var points = new Mat<Point>(1, 2);
        points[0, 0] = new Point(3, 4);
        using var vectors = new Mat<Vec2i>(points);
        using var sizes = new Mat<Size>();
        vectors.AssignTo(sizes);
        sizes[0, 1] = new Size(7, 8);

        Assert.Equal(new Point(7, 8), points[0, 1]);
        Assert.Equal(new Vec2i(7, 8), vectors[0, 1]);
        Assert.Equal(new[] { 3, 4, 7, 8 }, points.AsRawRows<int>()[0].ToArray());
        using var copy = new Mat<Vec2i>();
        sizes.CopyTo(copy);
        Assert.Equal(vectors[0, 1], copy[0, 1]);
        Assert.NotEqual(sizes.Data, copy.Data);
    }

    [Fact]
    public void MatOfTRejectsIncompatibleWritesThroughBaseReference()
    {
        using var src = new Mat<byte>(2, 3, Scalar.All(7));
        using var typed = new Mat<float>(1, 2, Scalar.All(42));
        Mat dst = typed;
        var address = dst.Data;

        Assert.Throws<OpenCvSharpException>(() => dst.Create(2, 3, MatType.CV_8UC1));
        Assert.Throws<OpenCvSharpException>(() => dst.Create(new Size(3, 2), MatType.CV_32SC1));
        Assert.Throws<OpenCvSharpException>(() => dst.Create(MatType.CV_32FC2, 2, 3, 4));
        Assert.Throws<OpenCvSharpException>(() => src.AssignTo(dst));
        Assert.Throws<OpenCvSharpException>(() => src.ConvertTo(dst, MatType.CV_8UC1));
        Assert.Throws<OpenCvSharpException>(() => src.ConvertTo(dst, -1));
        Assert.Equal(MatType.CV_32FC1, dst.Type());
        Assert.Equal(address, dst.Data);
        Assert.Equal(new Size(2, 1), dst.Size());
        Assert.Equal(42f, typed[0, 0]);
        Assert.Equal(42f, typed[0, 1]);

        src.ConvertTo(dst, MatType.CV_32F, 2);
        Assert.Equal(14f, typed[1, 2]);
    }

    [Fact]
    public void CopyToUsesFixedDepthForBothOverloads()
    {
        using var src = new Mat<byte>(2, 3, Scalar.All(7));
        using var dst = new Mat<float>();
        src.CopyTo((Mat)dst);
        Assert.Equal(7f, dst[1, 2]);
        dst[1, 2] = 0;
        src.CopyTo((OutputArray)dst);
        Assert.Equal(7f, dst[1, 2]);
        using var color = new Mat<Vec3b>(2, 3);
        Assert.Throws<OpenCVException>(() => color.CopyTo(dst));
        Assert.Equal(MatType.CV_32FC1, dst.Type());
    }

    [Fact]
    public void TypedOutputPreservesInPlaceIdentityThroughBaseReference()
    {
        using var pixels = new Mat<byte>(3, 5, Scalar.All(11));
        Mat alias = pixels;
        var data = pixels.Data;

        Cv2.BitwiseNot(alias, pixels);
        Assert.Equal(data, pixels.Data);
        Assert.Equal((byte)244, pixels[1, 2]);

        // Repeat rejects identical input and output headers, even if the output can resize.
        Assert.Throws<OpenCVException>(() => Cv2.Repeat(pixels, 2, 2, alias));
        Assert.Equal(new Size(5, 3), pixels.Size());

        Cv2.Resize(alias, alias, new Size(8, 7));
        Assert.Equal(new Size(8, 7), pixels.Size());
        Assert.Equal((byte)244, pixels[6, 7]);
    }

    [Fact]
    public void TypedOutputPreservesIdentityAcrossMultipleOutputParameters()
    {
        using var x = new Mat<float>(2, 2, Scalar.All(3));
        using var y = new Mat<float>(2, 2, Scalar.All(4));
        using var magnitude = new Mat<float>();
        using var angle = new Mat<float>();

        Assert.Throws<OpenCVException>(() => Cv2.CartToPolar(x, y, magnitude, magnitude));
        Assert.True(magnitude.Empty());
        Cv2.CartToPolar(x, y, magnitude, angle);
        Assert.Equal(5f, magnitude[0, 0]);
        Assert.Equal(x.Size(), angle.Size());
    }

    [Fact]
    public void TypedOutputDistinguishesHeadersSharingTheSamePixels()
    {
        using var source = new Mat<byte>(3, 5, Scalar.All(7));
        using var destination = source.SubMat(0, 3, 0, 5);
        Assert.Equal(source.Data, destination.Data);

        Cv2.Repeat(source, 2, 2, destination);

        Assert.Equal(new Size(5, 3), source.Size());
        Assert.Equal(new Size(10, 6), destination.Size());
        Assert.Equal((byte)7, destination[5, 9]);
    }

    [Fact]
    public void TypedOutputUsesNativeFixedTypeThroughBaseReference()
    {
        using var color = new Mat(2, 3, MatType.CV_8UC3, Scalar.All(7));
        using var gray = new Mat<byte>();
        Cv2.CvtColor(color, gray, ColorConversionCodes.BGR2GRAY);
        Assert.Equal((byte)7, gray[1, 2]);

        using var floats = new Mat<float>();
        Mat alias = floats;
        Assert.Throws<OpenCVException>(() => Cv2.CvtColor(color, alias, ColorConversionCodes.BGR2GRAY));
        Assert.Equal(MatType.CV_32FC1, floats.Type());

        // OpenCV copyTo converts to the fixed depth for a matching channel count.
        Cv2.CopyTo(gray, alias);
        Assert.Equal(MatType.CV_32FC1, floats.Type());
        Assert.Equal(7f, floats[1, 2]);
        Cv2.Accumulate(gray, alias, default);
        Assert.Equal(14f, floats[1, 2]);
    }

    [Fact]
    public void AsTypedSharesStridedPixelsAcrossEquivalentLayouts()
    {
        using var source = new Mat<Point>(2, 4, Scalar.All(0));
        using var roi = source.ColRange(1, 3);
        using var vectors = roi.AsTyped<Vec2i>();
        Assert.NotEqual(roi.CvPtr, vectors.CvPtr);
        Assert.Equal(roi.Data, vectors.Data);
        Assert.Equal(roi.Step(), vectors.Step());
        vectors[1, 0] = new Vec2i(3, 4);
        Assert.Equal(new Point(3, 4), source[1, 1]);
        source[0, 2] = new Point(5, 6);
        Assert.Equal(new Vec2i(5, 6), vectors[0, 1]);
    }

    [Fact]
    public void AsTypedRetainsOriginalStorageAcrossReallocationAndDisposal()
    {
        using var source = new Mat<byte>(2, 3, Scalar.All(7));
        using var retained = source.AsTyped<byte>();
        Assert.NotSame(source, retained);
        source.Create(4, 5, MatType.CV_8UC1);
        source.Dispose();
        Assert.Equal(new Size(3, 2), retained.Size());
        Assert.Equal((byte)7, retained[1, 2]);
        Assert.Throws<ObjectDisposedException>(() => source.AsTyped<byte>());
    }

    private sealed class DerivedByteMat : Mat<byte>
    {
        private readonly bool initialized;
        public static int IncompleteFinalizations { get; private set; }
        public bool ManagedCleanupCalled { get; private set; }

        public DerivedByteMat(Mat source) : base(source) => initialized = true;

        protected override void Dispose(bool disposing)
        {
            if (!disposing && !initialized)
                IncompleteFinalizations++;
            base.Dispose(disposing);
        }

        protected override void DisposeManaged()
        {
            if (!initialized)
                throw new InvalidOperationException("Derived constructor has not run.");
            ManagedCleanupCalled = true;
            base.DisposeManaged();
        }
    }

    [Fact]
    public void TypedConstructorFailureSkipsDerivedCleanup()
    {
        using var source = Mat<float>.WrapPixelData(1, 1, new float[] { 42 });
        Assert.Throws<OpenCvSharpException>(() => new DerivedByteMat(source));
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Assert.Equal(0, DerivedByteMat.IncompleteFinalizations);
        Assert.Equal(42f, source[0, 0]);

        using var valid = new Mat<byte>(1, 1);
        var derived = new DerivedByteMat(valid);
        derived.Dispose();
        Assert.True(derived.ManagedCleanupCalled);
    }

    [Fact]
    public void AsTypedRejectsIncompatiblePixelsWithoutConversion()
    {
        using var source = new Mat(1, 1, MatType.CV_32SC2, new Scalar(3, 4));
        Assert.Throws<OpenCvSharpException>(() => source.AsTyped<int>());
        Assert.Throws<OpenCvSharpException>(() => source.AsTyped<Vec2f>());
        Assert.Throws<NotSupportedException>(() => source.AsTyped<decimal>());
        using (var size = source.AsTyped<Size>())
            Assert.Equal(new Size(3, 4), size[0, 0]);
        Assert.Equal(new Point(3, 4), source.At<Point>(0, 0));
    }

    [Fact]
    public void TypedOutputFromDefaultEmptyMatHasExpectedDepth()
    {
        using var empty = new Mat();
        using var dst = empty.AsTyped<float>();
        using var src = new Mat(2, 3, MatType.CV_32FC3, Scalar.All(1));
        Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2GRAY);
        Assert.Equal(MatType.CV_32FC1, dst.Type());
        Assert.Equal(1f, dst[1, 2], 5);
        Assert.True(empty.Empty());
        Assert.Equal(0, empty.Dims);
    }

    [Fact]
    public void TypedHeaderPreservesZeroLengthAxesWhenChangingEmptyType()
    {
        using var source = new Mat<byte>(new[] { 2, 0, 3 });
        using var output = new Mat<float>(source);
        Assert.Equal(MatType.CV_8UC1, source.Type());
        Assert.Equal(MatType.CV_32FC1, output.Type());
        Assert.Equal(3, output.Dims);
        Assert.Equal((2, 0, 3), (output.Size(0), output.Size(1), output.Size(2)));
        Assert.Empty(output);
    }

    [Fact]
    public void MatOfTEnumeratesScalarOnce()
    {
        using var scalar = Mat<byte>.WrapPixelData([], new byte[] { 7 });
        Assert.Equal(0, scalar.Dims);
        Assert.Equal(1, scalar.Total());
        Assert.Equal((byte)7, Assert.Single<byte>(scalar));
        Assert.True(scalar.SetArray(new byte[] { 9 }));
        Assert.Equal(new byte[] { 9 }, scalar.ToArray());
        Assert.Throws<InvalidOperationException>(() => scalar.ToRectangularArray());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void TypedCloneAcceptsEmptyRectangles(int width, int height)
    {
        using var source = new Mat<float>(2, 3);
        using Mat<float> copy = source.Clone(new Rect(0, 0, width, height));
        Assert.True(copy.Empty());
        Assert.Equal(MatType.CV_32FC1, copy.Type());
    }

    [Fact]
    public void TypedSlicesSharePixelsAndCloneOwnsItsCopy()
    {
        byte[] pixels = [1, 2, 3, 4, 5, 6];
        using var mat = Mat<byte>.WrapPixelData(2, 3, pixels);
        using Mat<byte> row = mat.Row(1);
        using Mat<byte> col = mat.Col(1);
        using Mat<byte> rows = mat.RowRange(1..);
        using Mat<byte> cols = mat.ColRange(1, 3);
        using Mat<byte> slice = mat.SubMat(.., 1..);
        using Mat<byte> copy = mat.Clone(new Rect(1, 0, 2, 2));
        using var alias = ((Mat)mat).Row(1);
        Assert.IsType<Mat<byte>>(alias);
        mat.Dispose();
        row[0, 1] = 42;
        Assert.Equal((byte)42, pixels[4]);
        Assert.Equal((byte)42, col[1, 0]);
        Assert.Equal((byte)42, rows[0, 1]);
        Assert.Equal((byte)42, cols[1, 0]);
        Assert.Equal(new byte[] { 2, 3, 42, 6 }, slice.ToArray());
        Assert.Equal(new byte[] { 2, 3, 5, 6 }, copy.ToArray());
    }

    [Fact]
    public void FlatArraysRespectTensorStrides()
    {
        var storage = new byte[12];
        using var tensor = Mat<byte>.WrapPixelData([2, 2, 2], storage, steps: [6, 3]);
        byte[] values = [1, 2, 3, 4, 5, 6, 7, 8];
        Assert.Throws<ArgumentException>(() => tensor.SetArray(values[..7]));
        Assert.True(tensor.SetArray(values));
        Assert.Equal(new byte[] { 1, 2, 0, 3, 4, 0, 5, 6, 0, 7, 8, 0 }, storage);
        Assert.Equal(values, tensor.ToArray());
        Assert.Throws<InvalidOperationException>(() => tensor.ToRectangularArray());
        Assert.Throws<InvalidOperationException>(() => tensor.SetRectangularArray(new byte[2, 4]));
    }

    [Fact]
    public void ArrayConversionsRequireMatchingSignedness()
    {
        Check<byte, sbyte>(byte.MinValue, byte.MaxValue);
        Check<sbyte, byte>(sbyte.MinValue, sbyte.MaxValue);
        Check<ushort, short>(ushort.MinValue, ushort.MaxValue);
        Check<short, ushort>(short.MinValue, short.MaxValue);

        static void Check<T, TOther>(T min, T max)
            where T : unmanaged
            where TOther : unmanaged
        {
            using var mat = new Mat<T>(1, 2);
            T[] values = [min, max];
            Assert.True(mat.SetArray(values));
            Assert.Throws<OpenCvSharpException>(() => mat.GetArray(out TOther[] _));
            Assert.Throws<OpenCvSharpException>(() => mat.SetArray(new TOther[2]));
            Assert.Equal(values, mat.ToArray());

            Assert.True(mat.SetRectangularArray(new T[,] { { max, min } }));
            Assert.Throws<OpenCvSharpException>(() => mat.GetRectangularArray(out TOther[,] _));
            Assert.Throws<OpenCvSharpException>(() => mat.SetRectangularArray(new TOther[1, 2]));
            var result = mat.ToRectangularArray();
            Assert.Equal(max, result[0, 0]);
            Assert.Equal(min, result[0, 1]);
        }
    }

    [Fact]
    public void ArrayConversionsUseElementTypesAndPreserveEmptyAxes()
    {
        using var vector = Mat<uint>.WrapPixelData([2], new uint[] { 1, uint.MaxValue });
        Assert.Equal(new uint[] { 1, uint.MaxValue }, vector.ToArray());
        Assert.Throws<InvalidOperationException>(() => vector.ToRectangularArray());
        using var points = new Mat<Point>(1, 1);
        Assert.True(points.SetArray(new[] { new Vec2i(3, 4) }));
        Assert.True(points.GetArray(out Size[] sizes));
        Assert.Equal(new Size(3, 4), Assert.Single(sizes));
        using var empty = new Mat<byte>(2, 0);
        Assert.Equal(2, empty.ToRectangularArray().GetLength(0));
        using var tensor = new Mat<byte>(new[] { 2, 0, 3 });
        Assert.Empty(tensor.ToArray());
    }

    [Fact]
    public void MatOfTEnumerationSkipsEmptyMatrices()
    {
        using var empty = new Mat<byte>();
        using var zeroAxis = new Mat<byte>(new[] { 2, 0, 3 });
        Assert.Empty(empty);
        Assert.Empty(zeroAxis);
    }

    [Fact]
    public void MatOfTElementIndexerAndEnumerable()
    {
        using var mat = new Mat<int>(2, 2);
        mat[0, 0] = 1;
        mat[0, 1] = 2;
        mat[1, 0] = 3;
        mat[1, 1] = 4;
        Assert.Equal(4, mat[1, 1]);

        var collected = new System.Collections.Generic.List<int>();
        foreach (var v in mat)
            collected.Add(v);
        Assert.Equal(OneToFour, collected);
    }

    [Fact]
    public void MatOfTTypeMismatchThrows()
    {
        using var byteMat = new Mat(3, 3, MatType.CV_8UC1, Scalar.All(0));
        Assert.Throws<OpenCvSharpException>(() => new Mat<float>(byteMat));
    }

    [Fact]
    public void MatOfTDispose()
    {
#pragma warning disable CA2000 
        var sourceMat = new Mat(10, 20, MatType.CV_64FC1);
#pragma warning restore CA2000 
        var doubleMat = new Mat<double>(sourceMat);
        // ReSharper disable once RedundantAssignment
        sourceMat = null!;
        GC.Collect();
        doubleMat.Dispose(); // after it when GC will working program broken
    }

    [Fact]
    public void MatIndexerByte()
    {
        byte value = 123;
        using var img = new Mat(new Size(10, 10), MatType.CV_8UC1, Scalar.All(value));
        using var imgB = new Mat<byte>(img);
        var indexer = imgB.GetIndexer();
        var unsafeGenericIndexer = img.GetUnsafeGenericIndexer<byte>();

        Assert.Equal(value, indexer[0, 0]);
        Assert.Equal(value, img.At<byte>(0, 0));
        Assert.Equal(value, unsafeGenericIndexer[0, 0]);

        Assert.Equal(value, indexer[5, 7]);
        Assert.Equal(value, img.At<byte>(5, 7));
        Assert.Equal(value, unsafeGenericIndexer[5, 7]);

        indexer[3, 4] = 1;
        Assert.Equal(1, img.Get<byte>(3, 4));
        img.At<byte>(3, 4) = 2;
        Assert.Equal(2, img.Get<byte>(3, 4));
        unsafeGenericIndexer[3, 4] = 3;
        Assert.Equal(3, img.Get<byte>(3, 4));
    }

    [Fact]
    public void MatIndexerVec3d()
    {
        var scalarValue = new Scalar(1, 2, 3);
        var expectedValue = new Vec3d(scalarValue[0], scalarValue[1], scalarValue[2]);

        using var img = new Mat(new Size(10, 10), MatType.CV_64FC3, scalarValue);
        using var imgB = new Mat<Vec3d>(img);
        var indexer = imgB.GetIndexer();
        var unsafeGenericIndexer = img.GetUnsafeGenericIndexer<Vec3d>();

        Assert.Equal(expectedValue, indexer[0, 0]);
        Assert.Equal(expectedValue, img.At<Vec3d>(0, 0));
        Assert.Equal(expectedValue, unsafeGenericIndexer[0, 0]);

        Assert.Equal(expectedValue, indexer[5, 7]);
        Assert.Equal(expectedValue, img.At<Vec3d>(5, 7));
        Assert.Equal(expectedValue, unsafeGenericIndexer[5, 7]);

        indexer[3, 4] = new Vec3d(2, 3, 4);
        Assert.Equal(new Vec3d(2, 3, 4), img.Get<Vec3d>(3, 4));

        img.At<Vec3d>(3, 4) = new Vec3d(3, 4, 5);
        Assert.Equal(new Vec3d(3, 4, 5), img.Get<Vec3d>(3, 4));

        unsafeGenericIndexer[3, 4] = new Vec3d(4, 5, 6);
        Assert.Equal(new Vec3d(4, 5, 6), img.Get<Vec3d>(3, 4));
    }

    [Fact]
    public void GetSet()
    {
        using var mat8UC1 = new Mat(3, 3, MatType.CV_8UC1, new Scalar(33));
        Assert.Equal(33, mat8UC1.Get<byte>(0, 0));
        Assert.Equal(33, mat8UC1.Get<byte>(1, 1));
        Assert.Equal(33, mat8UC1.Get<byte>(2, 2));
        mat8UC1.Set<byte>(0, 1, 55);
        mat8UC1.Set<byte>(1, 2, 55);
        mat8UC1.Set<byte>(2, 0, 55);
        Assert.Equal(55, mat8UC1.Get<byte>(0, 1));
        Assert.Equal(55, mat8UC1.Get<byte>(1, 2));
        Assert.Equal(55, mat8UC1.Get<byte>(2, 0));

        using var mat8UC3 = new Mat(3, 3, MatType.CV_8UC3, new Scalar(33, 44, 55));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.Get<Vec3b>(0, 0));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.Get<Vec3b>(1, 1));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.Get<Vec3b>(2, 2));
        mat8UC3.Set<Vec3b>(0, 1, new Vec3b(64, 128, 192));
        mat8UC3.Set<Vec3b>(1, 2, new Vec3b(64, 128, 192));
        mat8UC3.Set<Vec3b>(2, 0, new Vec3b(64, 128, 192));
        Assert.Equal(new Vec3b(64, 128, 192), mat8UC3.Get<Vec3b>(0, 1));
        Assert.Equal(new Vec3b(64, 128, 192), mat8UC3.Get<Vec3b>(1, 2));
        Assert.Equal(new Vec3b(64, 128, 192), mat8UC3.Get<Vec3b>(2, 0));

        using var mat32FC1 = new Mat(3, 3, MatType.CV_32FC1, new Scalar(3.14159));
        Assert.Equal(3.14159f, mat32FC1.Get<float>(0, 0), 1e-6);
        Assert.Equal(3.14159f, mat32FC1.Get<float>(1, 1), 1e-6);
        Assert.Equal(3.14159f, mat32FC1.Get<float>(2, 2), 1e-6);
        mat32FC1.Set<float>(0, 1, 55.5555f);
        mat32FC1.Set<float>(1, 2, 55.5555f);
        mat32FC1.Set<float>(2, 0, 55.5555f);
        Assert.Equal(55.5555f, mat32FC1.Get<float>(0, 1));
        Assert.Equal(55.5555f, mat32FC1.Get<float>(1, 2));
        Assert.Equal(55.5555f, mat32FC1.Get<float>(2, 0));
    }

    [Fact]
    public void At()
    {
        using var mat8UC1 = new Mat(3, 3, MatType.CV_8UC1, new Scalar(33));
        Assert.Equal(33, mat8UC1.At<byte>(0, 0));
        Assert.Equal(33, mat8UC1.At<byte>(1, 1));
        Assert.Equal(33, mat8UC1.At<byte>(2, 2));
        mat8UC1.At<byte>(0, 1) = 33;
        mat8UC1.At<byte>(1, 2) = 44;
        mat8UC1.At<byte>(2, 0) = 55;
        Assert.Equal(33, mat8UC1.At<byte>(0, 1));
        Assert.Equal(44, mat8UC1.At<byte>(1, 2));
        Assert.Equal(55, mat8UC1.At<byte>(2, 0));

        using var mat8UC3 = new Mat(3, 3, MatType.CV_8UC3, new Scalar(33, 44, 55));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.At<Vec3b>(0, 0));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.At<Vec3b>(1, 1));
        Assert.Equal(new Vec3b(33, 44, 55), mat8UC3.At<Vec3b>(2, 2));
        mat8UC3.At<Vec3b>(0, 1) = new Vec3b(1, 2, 3);
        mat8UC3.At<Vec3b>(1, 2) = new Vec3b(4, 5, 6);
        mat8UC3.At<Vec3b>(2, 0) = new Vec3b(7, 8, 9);
        Assert.Equal(new Vec3b(1, 2, 3), mat8UC3.At<Vec3b>(0, 1));
        Assert.Equal(new Vec3b(4, 5, 6), mat8UC3.At<Vec3b>(1, 2));
        Assert.Equal(new Vec3b(7, 8, 9), mat8UC3.At<Vec3b>(2, 0));

        using var mat32FC1 = new Mat(3, 3, MatType.CV_32FC1, new Scalar(3.14159));
        Assert.Equal(3.14159f, mat32FC1.At<float>(0, 0), 1e-6);
        Assert.Equal(3.14159f, mat32FC1.At<float>(1, 1), 1e-6);
        Assert.Equal(3.14159f, mat32FC1.At<float>(2, 2), 1e-6);
        mat32FC1.At<float>(0, 1) = 33.3333f;
        mat32FC1.At<float>(1, 2) = 44.4444f;
        mat32FC1.At<float>(2, 0) = 55.5555f;
        Assert.Equal(33.3333f, mat32FC1.At<float>(0, 1));
        Assert.Equal(44.4444f, mat32FC1.At<float>(1, 2));
        Assert.Equal(55.5555f, mat32FC1.At<float>(2, 0));
    }

#if NET8_0_OR_GREATER
    [Fact]
    public void ConvertTo16FMatchesHalfValues()
    {
        var srcValues = new float[]
        {
            -2.0f, -0.5f, 0.0f,
            0.5f, 1.0f, 10.25f,
        };

        using var src32f = new Mat(2, 3, MatType.CV_32FC1);
        Assert.True(src32f.SetArray(srcValues));

        using var halfMat = new Mat();
        src32f.ConvertTo(halfMat, MatType.CV_16FC1);

        Assert.Equal(MatType.CV_16FC1, halfMat.Type());
        Assert.Equal(MatType.CV_16F, halfMat.Depth());
        Assert.Equal(2, halfMat.ElemSize1());

        var halfValues = halfMat.AsSpan<Half>();
        Assert.Equal(srcValues.Length, halfValues.Length);

        for (var i = 0; i < srcValues.Length; i++)
        {
            var expected = (Half)srcValues[i];
            Assert.Equal(expected, halfValues[i]);
        }
    }
#endif

    [Fact]
    public void Diag()
    {
        var data = new byte[] { 1, 10, 100 };
        using var mat = Mat.WrapPixelData(3, 1, MatType.CV_8UC1, data);
        using var diag = Mat.Diag(mat);
        Assert.Equal(3, diag.Rows);
        Assert.Equal(3, diag.Cols);
        Assert.Equal(MatType.CV_8UC1, diag.Type());

        Assert.Equal(1, diag.Get<byte>(0, 0));
        Assert.Equal(0, diag.Get<byte>(0, 1));
        Assert.Equal(0, diag.Get<byte>(0, 2));
        Assert.Equal(0, diag.Get<byte>(1, 0));
        Assert.Equal(10, diag.Get<byte>(1, 1));
        Assert.Equal(0, diag.Get<byte>(1, 2));
        Assert.Equal(0, diag.Get<byte>(2, 0));
        Assert.Equal(0, diag.Get<byte>(2, 1));
        Assert.Equal(100, diag.Get<byte>(2, 2));
    }

    [Fact]
    public void CopyTo()
    {
        using var src = LoadImage("mandrill.png", ImreadModes.Grayscale);
        using var dst = new Mat();
        using Mat mask = src.GreaterThan(128);
        src.CopyTo(dst, mask);
        ShowImagesWhenDebugMode(dst);
        src.CopyTo(dst, default);
        ShowImagesWhenDebugMode(dst);
    }

    [Fact]
    public void SetTo()
    {
        using var graySrc = LoadImage("mandrill.png", ImreadModes.Grayscale);
        using var resultImage = graySrc.Clone();
        using var mask = new Mat();
        Cv2.InRange(graySrc, new Scalar(100), new Scalar(200), mask);
        var ret = resultImage.SetTo(0, mask);
        ShowImagesWhenDebugMode(resultImage);
        Assert.True(ReferenceEquals(resultImage, ret));

        ret = resultImage.SetTo(0, null);
        ShowImagesWhenDebugMode(resultImage);
        Assert.True(ReferenceEquals(resultImage, ret));
    }

    [Fact]
    public void SetToInputArray()
    {
        // Mat::setTo(InputArray value, ...) treats value as a scalar (one element per channel),
        // not a same-shape fill source - a single-pixel Mat here plays that role.
        using var mat = Mat.ZerosMat(3, 3, MatType.CV_8UC1);
        using var value = Mat.WrapPixelData(1, 1, MatType.CV_8UC1, new byte[] { 7 });

        var ret = mat.SetTo(value);

        Assert.True(ReferenceEquals(mat, ret));
        Assert.Equal(7, mat.Get<byte>(0, 0));
        Assert.Equal(7, mat.Get<byte>(2, 2));
    }

    [Fact]
    public void Cross()
    {
        using var a = Mat.WrapPixelData(1, 3, MatType.CV_64FC1, new double[] { 1, 0, 0 });
        using var b = Mat.WrapPixelData(1, 3, MatType.CV_64FC1, new double[] { 0, 1, 0 });

        using var c = a.Cross(b);

        // c is a 1x3 row vector: Get<T>(i0) addresses row i0, so columns need the 2-index accessor.
        Assert.Equal(0, c.Get<double>(0, 0), 6);
        Assert.Equal(0, c.Get<double>(0, 1), 6);
        Assert.Equal(1, c.Get<double>(0, 2), 6);
    }

#if NET5_0_OR_GREATER
    [Fact]
    public void RowRange()
    {
        var values = new byte[,] {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}};
        using var mat = Mat.FromArray(values);
        Assert.Equal(new Size(3, 3), mat.Size());

        // OK
        using var subMat = mat.RowRange(1..);
        Assert.Equal(new Size(3, 2), subMat.Size());
        Assert.True(subMat.GetArray(out byte[] subMatArray));
        Assert.Equal([4, 5, 6, 7, 8, 9], subMatArray);

        // out of range 
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.RowRange(0..10)) { }
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.RowRange(10..20)) { }
        });
    }

    [Fact]
    public void ColRange()
    {
        var values = new byte[,] {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}};
        using var mat = Mat.FromArray(values);
        Assert.Equal(new Size(3, 3), mat.Size());

        // OK
        using var subMat = mat.ColRange(..2);
        Assert.Equal(new Size(2, 3), subMat.Size());
        Assert.True(subMat.GetArray(out byte[] subMatArray));
        Assert.Equal([1, 2, 4, 5, 7, 8], subMatArray);

        // out of range 
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.ColRange(0..10)) { }
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.ColRange(10..20)) { }
        });
    }

    [Fact]
    public void SubMatRange()
    {
        var values = new byte[,] {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
            {9, 10,11,12}};
        using var mat = Mat.FromArray(values);
        Assert.Equal(new Size(4, 3), mat.Size());

        // OK
        // These two-argument calls resolve to the dedicated SubMat(System.Range, System.Range)
        // overload, not SubMat(Range[]), so they are unaffected by dropping params there.
        using var subMat1 = mat.SubMat(0..2, 1..4);
        Assert.Equal(new Size(3, 2), subMat1.Size());
        Assert.True(subMat1.GetArray(out byte[] subMat1Array));
        Assert.Equal([2, 3,4, 6,7,8], subMat1Array);

        using var subMat2 = mat[1..2, ..];
        Assert.Equal(new Size(4, 1), subMat2.Size());
        Assert.True(subMat2.GetArray(out byte[] subMat2Array));
        Assert.Equal([5, 6,7,8], subMat2Array);

        // out of range
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.SubMat(0..10, ..)) { }
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.SubMat(10..20, ..)) { }
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.SubMat(.., 0..10)) { }
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using (mat.SubMat(.., 10..20)) { }
        });
    }

    [Fact]
    public void RoiConstructorRequiresExplicitRangesArray()
    {
        var values = new byte[,] {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
            {9, 10,11,12}};
        using var mat = Mat.FromArray(values);

        using var roi = new Mat(mat, [new Range(0, 2), new Range(1, 4)]);
        Assert.Equal(new Size(3, 2), roi.Size());
        Assert.True(roi.GetArray(out byte[] roiArray));
        Assert.Equal([2, 3,4, 6,7,8], roiArray);

        Assert.Throws<ArgumentException>(() =>
        {
            using (new Mat(mat, [])) { }
        });
    }
#endif

    [Fact]
    public void TypedTransposeDistinguishesDeferredAndImmediateEvaluation()
    {
        using var source = new Mat<int>(2, 3, Scalar.All(0));
        Mat alias = source;
        source[1, 2] = 7;
        MatExpr typedExpression = source.T();
        MatExpr baseExpression = alias.T();
        using Mat<int> snapshot = typedExpression.ToMat<int>();

        source[1, 2] = 42;
        using var typedResult = typedExpression.ToMat<int>();
        using var baseResult = baseExpression.ToMat();
        Assert.Equal(42, typedResult.At<int>(2, 1));
        Assert.Equal(42, baseResult.At<int>(2, 1));
        source.Dispose();
        Assert.Equal(new Size(2, 3), snapshot.Size());
        Assert.Equal(7, snapshot[2, 1]);
    }

    [Fact]
    public void TypedExpressionValidatesResultWithoutConversion()
    {
        using var source = new Mat<float>(2, 3, Scalar.All(4));
        var expr = source + Scalar.All(2);
        Assert.Throws<OpenCvSharpException>(() => expr.ToMat<int>());
        Assert.Throws<OpenCvSharpException>(() => expr.ToMat<Vec2f>());
        using var result = expr.ToMat<float>();
        Assert.Equal(6f, result[1, 2]);
    }

    [Fact]
    public void TypedExpressionAcceptsEquivalentLayouts()
    {
        using var source = new Mat<Point>(2, 3, new Scalar(3, 4));
        using var result = source.T().ToMat<Vec2i>();
        Assert.Equal(new Vec2i(3, 4), result[2, 1]);
    }

    [Fact]
    public void TransposeCopiesStridedMultichannelPixels()
    {
        using var source = new Mat(2, 4, MatType.CV_8UC3, Scalar.All(0));
        using var roi = source.ColRange(1, 4);
        var pixel = new Vec3b(3, 5, 7);
        roi.Set(1, 0, pixel);
        using var result = roi.T().ToMat<Vec3b>();
        Assert.Equal(MatType.CV_8UC3, result.Type());
        Assert.Equal(new Size(2, 3), result.Size());
        Assert.Equal(pixel, result.At<Vec3b>(0, 1));
    }

    [Fact]
    public void T()
    {
        var data = new byte[] { 1, 10, 100 };
        using var mat = Mat.WrapPixelData(3, 1, MatType.CV_8UC1, data);
        using Mat t = mat.T();

        Assert.Equal(1, t.Rows);
        Assert.Equal(3, t.Cols);
        Assert.Equal(MatType.CV_8UC1, t.Type());

        Assert.Equal(1, t.Get<byte>(0, 0));
        Assert.Equal(10, t.Get<byte>(0, 1));
        Assert.Equal(100, t.Get<byte>(0, 2));
    }

    [Fact]
    public void Inv()
    {
        var data = new double[] { 1, 2, 3, 4 };
        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_64FC1, data);
        using Mat inv = mat.Inv();

        Assert.Equal(2, inv.Rows);
        Assert.Equal(2, inv.Cols);
        Assert.Equal(MatType.CV_64FC1, inv.Type());

        Assert.Equal(-2.0, inv.Get<double>(0, 0), 3);
        Assert.Equal(+1.0, inv.Get<double>(0, 1), 3);
        Assert.Equal(+1.5, inv.Get<double>(1, 0), 3);
        Assert.Equal(-0.5, inv.Get<double>(1, 1), 3);
    }

    [Fact]
    public void Dot()
    {
        var data1 = new double[] { 1, 2 };
        var data2 = new double[] { 3, 4 };
        using var mat1 = Mat.WrapPixelData(2, 1, MatType.CV_64FC1, data1);
        using var mat2 = Mat.WrapPixelData(2, 1, MatType.CV_64FC1, data2);
        var dot = mat1.Dot(mat2);

        Assert.Equal(data1[0] * data2[0] + data1[1] * data2[1], dot);
    }

    [Fact]
    public void InvalidRowOperationsLeaveTheHeaderUnchanged()
    {
        using var mat = new Mat<float>(2, 3, Scalar.All(42));
        var data = mat.Data;
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.Reserve(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.ReserveBuffer(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.Resize(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.Resize(-1, Scalar.All(0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.PopBack(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => mat.PopBack(3));
        mat.PopBack(0);
        Assert.Equal(data, mat.Data);
        Assert.Equal(new Size(3, 2), mat.Size());
        Assert.Equal(42f, mat[1, 2]);
    }

    [Fact]
    public void ResizeToZeroRemovesRowsEvenWhenThereAreNoColumns()
    {
        using var mat = new Mat(5, 0, MatType.CV_8UC1);
        using var filled = new Mat(5, 0, MatType.CV_8UC1);
        Assert.True(mat.Empty());
        mat.Reserve(0);
        Assert.Equal(5, mat.Rows);
        mat.Resize(0);
        filled.Resize(0, Scalar.All(42));
        Assert.Equal(0, mat.Rows);
        Assert.Equal(0, filled.Rows);
        Assert.Equal(0, mat.Cols);
        Assert.Equal(0, filled.Cols);
    }

    [Fact]
    public void ZeroRowOperationsPreserveEmptyHeaders()
    {
        using var empty = new Mat();
        using var released = new Mat<float>(2, 3);
        released.Release();
        using var shaped = new Mat<float>(0, 3);
        foreach (var mat in new Mat[] { empty, released, shaped })
        {
            var dims = mat.Dims;
            var cols = mat.Cols;
            mat.Reserve(0);
            mat.Resize(0);
            mat.Resize(0, Scalar.All(42));
            Assert.True(mat.Empty());
            Assert.Equal(dims, mat.Dims);
            Assert.Equal(cols, mat.Cols);
            Assert.Throws<ArgumentOutOfRangeException>(() => mat.Resize(-1));
        }

        empty.Dispose();
        Assert.Throws<ObjectDisposedException>(() => empty.Reserve(0));
        Assert.Throws<ObjectDisposedException>(() => empty.Resize(0));
    }

    [Fact]
    public void RowOperationsRejectTrueVectorsBeforeNativeReallocation()
    {
        using var vector = Mat<byte>.WrapPixelData([1], new byte[] { 11 });
        using var column = new Mat<byte>(2, 1, Scalar.All(42));
        Assert.Throws<InvalidOperationException>(() => vector.Reserve(0));
        Assert.Throws<InvalidOperationException>(() => vector.Resize(0));
        Assert.Throws<InvalidOperationException>(() => vector.Reserve(32));
        Assert.Throws<InvalidOperationException>(() => vector.Resize(32, Scalar.All(9)));
        Assert.Throws<InvalidOperationException>(() => vector.PopBack());
        Assert.Throws<InvalidOperationException>(() => vector.PushBack(column));
        Assert.Throws<InvalidOperationException>(() => column.PushBack(vector));
        Assert.Equal(11, vector.At<byte>(0));
        column.Resize(3, Scalar.All(9));
        Assert.Equal(9, column.At<byte>(2));
    }

    [Fact]
    public void RowOperationsPreserveInnerDimensions()
    {
        using var tensor = Mat<byte>.WrapPixelData([2, 2, 2], new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
        tensor.Resize(3, Scalar.All(10));
        Assert.Equal(8, tensor.At<byte>(1, 1, 1));
        Assert.Equal(10, tensor.At<byte>(2, 1, 1));
        tensor.PopBack();
        Assert.Equal(2, tensor.Size(0));
        Assert.Equal(8L, tensor.Total());
    }

    [Fact]
    public void RowGrowthRequiresAnInnerShape()
    {
        using var mat = new Mat<float>();
        mat.Reserve(0);
        Assert.Throws<InvalidOperationException>(() => mat.Reserve(1));
        Assert.Throws<InvalidOperationException>(() => mat.Resize(1));
        using var scalar = Mat.WrapPixelData([], MatType.CV_32FC1, new float[1]);
        Assert.Throws<InvalidOperationException>(() => scalar.Resize(1));
        Assert.Throws<InvalidOperationException>(() => mat.PushBack(scalar));
    }

    [Fact]
    public void ReserveBufferRoundsUpToWholeTypedPixels()
    {
        using Mat mat = new Mat<Point>();
        mat.ReserveBuffer(9);
        Assert.Equal(MatType.CV_32SC2, mat.Type());
        Assert.Equal(2L, mat.Total());
        mat.At<Point>(0, 1) = new Point(3, 4);
        mat.ReserveBuffer(0);
        Assert.Equal(new Point(3, 4), mat.At<Point>(0, 1));
    }

    [Fact]
    public void ResizeFromZeroRowsPreservesWidthAndFillsNewRows()
    {
        using var mat = new Mat<float>(0, 3);
        mat.Resize(2, Scalar.All(42));
        Assert.Equal(new Size(3, 2), mat.Size());
        Assert.Equal(42f, mat[1, 2]);
    }

    [Fact]
    public void Reserve()
    {
        using var mat = new Mat(1, 1, MatType.CV_8UC1);
        mat.Reserve(10);
        mat.ReserveBuffer(100);
    }

    [Fact]
    public void Resize()
    {
        using var mat = new Mat(1, 1, MatType.CV_8UC1);
        mat.Resize(10);
        Assert.Equal(10, mat.Rows);
    }

    [Fact]
    public void Reshape()
    {
        {
            using var src = new Mat(2, 2, MatType.CV_8UC1);
            using var dst = src.ReshapeRows(4);
            Assert.Equal(new Size(1, 4), dst.Size());
            Assert.Equal(MatType.CV_8UC1, dst.Type());
        }
        {
            using var src = new Mat(2, 2, MatType.CV_8UC3);
            using var dst = src.ReshapeChannels(1);
            Assert.Equal(new Size(6, 2), dst.Size());
            Assert.Equal(MatType.CV_8UC1, dst.Type());
        }
    }

    [Fact]
    public void PushBackPreservesTypedDestinationThroughBaseReference()
    {
        using var floats = new Mat<float>();
        Mat dst = floats;
        using var integers = new Mat<int>(1, 1, Scalar.All(7));

        Assert.Throws<OpenCvSharpException>(() => dst.PushBack(integers));
        Assert.True(dst.Empty());
        Assert.Equal(MatType.CV_32FC1, dst.Type());

        using var row = new Mat<float>(1, 1, Scalar.All(1));
        dst.PushBack(row);
        Assert.Throws<OpenCvSharpException>(() => dst.PushBack(integers));
        Assert.Equal(1f, floats[0, 0]);
        dst.PopBack(1);
        row[0, 0] = 3;
        dst.PushBack(row);
        Assert.Equal(3f, floats[0, 0]);
    }

    [Fact]
    public void PushBackAcceptsEquivalentPixelTypes()
    {
        using var points = new Mat<Point>();
        using var sizes = new Mat<Size>(1, 1, new Scalar(3, 4));
        points.PushBack(sizes);
        using var vectors = new Mat<Vec2i>(1, 1, new Scalar(5, 6));
        points.PushBack(vectors);
        Assert.Equal(new Point(3, 4), points[0, 0]);
        Assert.Equal(new Point(5, 6), points[1, 0]);
    }

    [Fact]
    public void TypedRoiKeepsItsTypeAfterParentRelease()
    {
        using var parent = new Mat<float>(3, 4, Scalar.All(42));
        using var roi = parent.SubMat(new Rect(1, 1, 2, 2));
        parent.Release();
        Assert.True(parent.Empty());
        Assert.False(parent.IsDisposed);
        parent.PushBack(roi);
        Assert.Equal(42f, parent[0, 0]);
        Assert.Throws<OpenCvSharpException>(() => roi.Create(1, 1, MatType.CV_32SC1));
        Assert.Equal(42f, roi[1, 1]);
    }

    [Fact]
    public void ReleaseKeepsTheTypedHeaderReusableUntilDisposed()
    {
        using Mat mat = new Mat<float>(2, 3);
        var header = mat.CvPtr;
        mat.Release();
        mat.Release();
        Assert.Equal(header, mat.CvPtr);
        Assert.True(mat.Empty());
        Assert.Equal(IntPtr.Zero, mat.Data);
        Assert.Equal(MatType.CV_32FC1, mat.Type());
        Assert.Throws<OpenCvSharpException>(() => mat.Create(1, 1, MatType.CV_32SC1));
        mat.Create(1, 1, MatType.CV_32FC1);
        mat.At<float>(0, 0) = 7;
        Assert.Equal(7f, mat.At<float>(0, 0));
        mat.Dispose();
        Assert.Throws<ObjectDisposedException>(() => mat.Release());
    }

    [Fact]
    public void PushBack()
    {
        using var m = new Mat<double>();
        using var first = Mat.FromArray(1.2, 3.4);
        using var last = Mat.FromArray(5.6);
        m.PushBack(first);
        m.PushBack(last);

        Assert.Equal(1.2, m.Get<double>(0), 6);
        Assert.Equal(3.4, m.Get<double>(1), 6);
        Assert.Equal(5.6, m.Get<double>(2), 6);
    }

    [Fact]
    public void IsContinuousAndSubmatrix()
    {
        using var m1 = new Mat(10, 10, MatType.CV_8UC1);
        Assert.True(m1.IsContinuous());
        Assert.False(m1.IsSubmatrix());

        using var m2 = new Mat(m1, new Rect(2, 3, 4, 5));
        Assert.False(m2.IsContinuous());
        Assert.True(m2.IsSubmatrix());
    }

    [Fact]
    public void Type()
    {
        using var m1 = new Mat(1, 1, MatType.CV_8UC1);
        Assert.Equal(MatType.CV_8UC1, m1.Type());

        using var m2 = new Mat(1, 1, MatType.CV_32FC4);
        Assert.Equal(MatType.CV_32FC4, m2.Type());
    }

    [Fact]
    public void Depth()
    {
        using var m1 = new Mat(1, 1, MatType.CV_8UC1);
        Assert.Equal(MatType.CV_8U, m1.Depth());

        using var m2 = new Mat(1, 1, MatType.CV_32FC4);
        Assert.Equal(MatType.CV_32F, m2.Depth());
    }

    [Fact]
    public void Channels()
    {
        using var m1 = new Mat(1, 1, MatType.CV_8UC1);
        Assert.Equal(1, m1.Channels());

        using var m2 = new Mat(1, 1, MatType.CV_32FC4);
        Assert.Equal(4, m2.Channels());
    }

    [Fact]
    public void MatOfDoubleFromArray()
    {
        var array = new double[] { 7, 8, 9 };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<double>(i), 6);
            Assert.Equal(array[i], indexer[i], 6);
        }
    }

    [Fact]
    public void MatOfDoubleFromRectangularArray()
    {
        var array = new double[,] { { 1, 2 }, { 3, 4 } };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<double>(i, j), 6);
                Assert.Equal(array[i, j], indexer[i, j], 6);
            }
        }
    }

    [Fact]
    public void MatOfFloatFromArray()
    {
        var array = new float[] { 7, 8, 9 };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<float>(i), 1e-6);
            Assert.Equal(array[i], indexer[i], 1e-6);
        }
    }

    [Fact]
    public void MatOfFloatFromRectangularArray()
    {
        var array = new float[,] { { 1, 2 }, { 3, 4 } };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<float>(i, j), 1e-6);
                Assert.Equal(array[i, j], indexer[i, j], 1e-6);
            }
        }
    }

    [Fact]
    public void MatOfIntFromArray()
    {
        var array = new[] { 7, 8, 9 };
        var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<int>(i));
            Assert.Equal(array[i], indexer[i]);
        }
    }

    [Fact]
    public void MatOfIntFromRectangularArray()
    {
        var array = new[,] { { 1, 2 }, { 3, 4 },{ 5,6} };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<int>(i, j));
                Assert.Equal(array[i, j], indexer[i, j]);
            }
        }
    }

    [Fact]
    public void MatOfUShortFromArray()
    {
        var array = new ushort[] { 7, 8, 9 };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<ushort>(i));
            Assert.Equal(array[i], indexer[i]);
        }
    }

    [Fact]
    public void MatOfUShortFromRectangularArray()
    {
        var array = new ushort[,] { { 1, 2 }, { 3, 4 } };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<ushort>(i, j));
                Assert.Equal(array[i, j], indexer[i, j]);
            }
        }
    }

    [Fact]
    public void MatOfShortFromArray()
    {
        var array = new short[] { 7, 8, 9 };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<short>(i));
            Assert.Equal(array[i], indexer[i]);
        }
    }

    [Fact]
    public void MatOfShortFromRectangularArray()
    {
        var array = new short[,] { { 1, 2 }, { 3, 4 } };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<short>(i, j));
                Assert.Equal(array[i, j], indexer[i, j]);
            }
        }
    }

    [Fact]
    public void MatOfByteFromArray()
    {
        var array = new byte[] { 7, 8, 9 };
        var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.Length; i++)
        {
            Assert.Equal(array[i], m.Get<byte>(i));
            Assert.Equal(array[i], indexer[i]);
        }
    }

    [Fact]
    public void MatOfByteFromRectangularArray()
    {
        var array = new byte[,] { { 1, 2 }, { 3, 4 } };
        using var m = Mat.FromArray(array);

        var indexer = m.GetIndexer();
        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                Assert.Equal(array[i, j], m.Get<byte>(i, j));
                Assert.Equal(array[i, j], indexer[i, j]);
            }
        }
    }

    [Fact]
    public void GetArrayByte()
    {
        var data = new byte[] { 0, 128, 255, 1 };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8UC1, data);
        bool success = mat.GetArray(out byte[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayFailure()
    {
        using var mat = new Mat(2, 2, MatType.CV_64FC4);
        Assert.Throws<OpenCvSharpException>(() =>
        {
            mat.GetArray(out byte[] _);
        });
    }

    [Fact]
    public void GetRectangularArrayByte()
    {
        var data = new byte[,]
        {
            {0, 128},
            {255, 1}
        };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8UC1, data);
        bool success = mat.GetRectangularArray(out byte[,] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayInt16()
    {
        var data = new short[] { 3, short.MaxValue, short.MinValue, 10000 };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_16SC1, data);
        bool success = mat.GetArray(out short[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayInt32()
    {
        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new int[] { 3, int.MaxValue, int.MinValue, 65536 };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_32SC1, data);
        bool success = mat.GetArray(out int[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArraySingle()
    {
        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new float[] { 3.14f, float.MaxValue, float.MinValue, 12345.6789f };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_32FC1, data);
        bool success = mat.GetArray(out float[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayDouble()
    {
        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new double[] { 3.14, double.MaxValue, double.MinValue, double.Epsilon };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_64FC1, data);
        bool success = mat.GetArray(out double[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayPoint()
    {
        var data = new[]
        {
            new Point(1, 2),
            new Point(3, 4),
            new Point(5, 6),
            new Point(7, 8),
        };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_32SC2, data);
        bool success = mat.GetArray(out Point[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayRect()
    {
        var data = new[]
        {
            new Rect(1, 2, 3, 4),
            new Rect(5, 6, 7, 8),
            new Rect(9, 10, 11, 12),
            new Rect(13, 14, 15, 16),
        };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_32SC4, data);
        bool success = mat.GetArray(out Rect[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetArrayVec2b()
    {
        var expectedData = new Vec2b[2 * 2];

        using var mat = new Mat(2, 2, MatType.CV_8UC2);
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                var value = new Vec2b((byte)r, (byte)c);
                mat.Set(r, c, value);
                expectedData[r * 2 + c] = value;
            }
        }

        bool success = mat.GetArray(out Vec2b[] data2);

        Assert.True(success);
        Assert.Equal(expectedData, data2);
    }

    [Fact]
    public void GetRectangularArrayVec2b()
    {
        var expectedData = new Vec2b[2, 2];

        using var mat = new Mat(2, 2, MatType.CV_8UC2);
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                var value = new Vec2b((byte)r, (byte)c);
                mat.Set(r, c, value);
                expectedData[r, c] = value;
            }
        }

        bool success = mat.GetRectangularArray(out Vec2b[,] data2);

        Assert.True(success);
        Assert.Equal(expectedData, data2);
    }

    [Fact]
    public void GetArrayVec3b()
    {
        var data = new[]
        {
            new Vec3b(1, 2, 3),
            new Vec3b(4, 5, 6),
            new Vec3b(7, 8, 9),
            new Vec3b(10, 11, 12),
        };

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8UC3, data);
        bool success = mat.GetArray(out Vec3b[] data2);

        Assert.True(success);
        Assert.Equal(data, data2);
    }

    [Fact]
    public void GetRectangularArrayVec3b()
    {
        var expectedData = new Vec3b[2, 2];

        using var mat = new Mat(2, 2, MatType.CV_8UC3);
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                var value = new Vec3b((byte)r, (byte)c, (byte)(r * c));
                mat.Set(r, c, value);
                expectedData[r, c] = value;
            }
        }

        bool success = mat.GetRectangularArray(out Vec3b[,] data2);

        Assert.True(success);
        Assert.Equal(expectedData, data2);
    }

    [Fact]
    public void SetArrayByte()
    {
        using var mat = new Mat(2, 2, MatType.CV_8UC1);

        var data = new byte[] { 64, 128, 255, 1 };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<byte>(0, 0));
        Assert.Equal(data[1], mat.Get<byte>(0, 1));
        Assert.Equal(data[2], mat.Get<byte>(1, 0));
        Assert.Equal(data[3], mat.Get<byte>(1, 1));
    }

    [Fact]
    public void SetArrayByteFailure()
    {
        using var mat = new Mat(2, 2, MatType.CV_64FC3);

        var data = new byte[] { 64, 128, 255, 1 };
        Assert.Throws<OpenCvSharpException>(() =>
        {
            mat.SetArray(data);
        });
    }

    [Fact]
    public void SetArrayRejectsSourceBufferSmallerThanMat()
    {
        using var mat = new Mat(2, 2, MatType.CV_8UC1);

        var exception = Assert.Throws<ArgumentException>(() => mat.SetArray(new byte[] { 1 }));

        Assert.Equal("data", exception.ParamName);
    }

    [Fact]
    public void SetRectangularArrayByte()
    {
        using var mat = new Mat(2, 2, MatType.CV_8UC1);

        var data = new byte[,]
        {
            {64, 128},
            {255, 1}
        };
        mat.SetRectangularArray(data);

        Assert.Equal(data[0, 0], mat.Get<byte>(0, 0));
        Assert.Equal(data[0, 1], mat.Get<byte>(0, 1));
        Assert.Equal(data[1, 0], mat.Get<byte>(1, 0));
        Assert.Equal(data[1, 1], mat.Get<byte>(1, 1));
    }

    [Fact]
    public void SetRectangularArrayRejectsSourceBufferSmallerThanMat()
    {
        using var mat = new Mat(2, 2, MatType.CV_8UC1);

        var exception = Assert.Throws<ArgumentException>(() => mat.SetRectangularArray(new byte[,] { { 1 } }));

        Assert.Equal("data", exception.ParamName);
    }

    [Fact]
    public void SetArrayInt16()
    {
        using var mat = new Mat(2, 2, MatType.CV_16SC1);

        var data = new short[] { 123, short.MinValue, short.MaxValue, 1 };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<short>(0, 0));
        Assert.Equal(data[1], mat.Get<short>(0, 1));
        Assert.Equal(data[2], mat.Get<short>(1, 0));
        Assert.Equal(data[3], mat.Get<short>(1, 1));
    }

    [Fact]
    public void SetArrayInt32()
    {
        using var mat = new Mat(2, 2, MatType.CV_32SC1);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new int[] { 12345678, int.MinValue, int.MaxValue, 1 };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<int>(0, 0));
        Assert.Equal(data[1], mat.Get<int>(0, 1));
        Assert.Equal(data[2], mat.Get<int>(1, 0));
        Assert.Equal(data[3], mat.Get<int>(1, 1));
    }

    [Fact]
    public void SetArraySingle()
    {
        using var mat = new Mat(2, 2, MatType.CV_32FC1);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new float[] { float.Epsilon, float.MinValue, float.MaxValue, 1 };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<float>(0, 0));
        Assert.Equal(data[1], mat.Get<float>(0, 1));
        Assert.Equal(data[2], mat.Get<float>(1, 0));
        Assert.Equal(data[3], mat.Get<float>(1, 1));
    }

    [Fact]
    public void SetArrayDouble()
    {
        using var mat = new Mat(2, 2, MatType.CV_64FC1);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new double[] { double.Epsilon, double.MinValue, double.MaxValue, 1 };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<double>(0, 0));
        Assert.Equal(data[1], mat.Get<double>(0, 1));
        Assert.Equal(data[2], mat.Get<double>(1, 0));
        Assert.Equal(data[3], mat.Get<double>(1, 1));
    }

    [Fact]
    public void SetArrayPoint()
    {
        using var mat = new Mat(2, 2, MatType.CV_32SC2);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new[]
        {
            new Point(1, 2),
            new Point(3, 4),
            new Point(5, 6),
            new Point(7, 8),
        };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<Point>(0, 0));
        Assert.Equal(data[1], mat.Get<Point>(0, 1));
        Assert.Equal(data[2], mat.Get<Point>(1, 0));
        Assert.Equal(data[3], mat.Get<Point>(1, 1));
    }

    [Fact]
    public void SetArrayRect()
    {
        using var mat = new Mat(2, 2, MatType.CV_32SC4);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new[]
        {
            new Rect(1, 2, 3, 4),
            new Rect(3, 4, 7, 8),
            new Rect(9, 10, 11, 12),
            new Rect(13, 14, 15, 16),
        };
        mat.SetArray(data);

        Assert.Equal(data[0], mat.Get<Rect>(0, 0));
        Assert.Equal(data[1], mat.Get<Rect>(0, 1));
        Assert.Equal(data[2], mat.Get<Rect>(1, 0));
        Assert.Equal(data[3], mat.Get<Rect>(1, 1));
    }

    [Fact]
    public void SetRectangularArrayRect()
    {
        using var mat = new Mat(2, 2, MatType.CV_32SC4);

        // ReSharper disable once RedundantExplicitArrayCreation
        var data = new[,]
        {
            {new Rect(1, 2, 3, 4), new Rect(3, 4, 7, 8),},
            {new Rect(9, 10, 11, 12), new Rect(13, 14, 15, 16),}
        };
        mat.SetRectangularArray(data);

        Assert.Equal(data[0, 0], mat.Get<Rect>(0, 0));
        Assert.Equal(data[0, 1], mat.Get<Rect>(0, 1));
        Assert.Equal(data[1, 0], mat.Get<Rect>(1, 0));
        Assert.Equal(data[1, 1], mat.Get<Rect>(1, 1));
    }

    [Fact]
    public void GetSubMat()
    {
        const byte expectedValue = 128;

        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));

        var rect = new Rect(2, 2, 7, 5);
        Cv2.Rectangle(mat, rect, new Scalar(expectedValue), -1);

        using var subMat = mat.SubMat(rect);
        Assert.Equal(rect.Width, subMat.Cols);
        Assert.Equal(rect.Height, subMat.Rows);

        for (int r = 0; r < subMat.Rows; r++)
        {
            for (int c = 0; c < subMat.Cols; c++)
            {
                Assert.Equal(expectedValue, subMat.Get<byte>(r, c));
            }
        }
    }

    [Fact]
    public void SubMatWithEmptyRangesArrayThrows()
    {
        // SubMat(Range[]) is not params, so mat.SubMat() is now a compile error;
        // this covers the residual case of an explicitly empty array.
        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));
        Assert.Throws<ArgumentException>(() => mat.SubMat(Array.Empty<Range>()));
    }

#if DEBUG
    // The idx.Length < Dims guard in Mat.Ptr is DEBUG-only (Dims is a P/Invoke call, and this is
    // a per-pixel-access hot path), so this test only applies to DEBUG builds. In Release, calling
    // Ptr() with too few indices is undefined behavior (an out-of-bounds native read), matching
    // cv::Mat::ptr's own CV_DbgAssert-only bounds checking.
    [Fact]
    public void PtrWithTooFewIndicesThrows()
    {
        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));
        Assert.Throws<ArgumentException>(() => mat.Ptr());
        Assert.Throws<ArgumentException>(() => mat.Ptr(new int[] { 0 }));
    }
#endif

    [Fact]
    public void GetSubMatByIndexer()
    {
        const byte expectedValue = 128;

        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));

        var rect = new Rect(2, 2, 7, 5);
        Cv2.Rectangle(mat, rect, new Scalar(expectedValue), -1);

        using var subMat = mat[rect];
        Assert.Equal(rect.Width, subMat.Cols);
        Assert.Equal(rect.Height, subMat.Rows);

        for (int r = 0; r < subMat.Rows; r++)
        {
            for (int c = 0; c < subMat.Cols; c++)
            {
                Assert.Equal(expectedValue, subMat.Get<byte>(r, c));
            }
        }
    }

    [Fact]
    public void SetSubMat()
    {
        const byte expectedValue = 128;

        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));

        var rect = new Rect(2, 2, 7, 5);
        mat[rect].SetTo(expectedValue);

        for (int r = rect.Top; r < rect.Bottom; r++)
        {
            for (int c = rect.Left; c < rect.Right; c++)
            {
                Assert.Equal(expectedValue, mat.Get<byte>(r, c));
            }
        }
    }

    [Fact]
    public void RowMat()
    {
        const byte expectedValue = 128;

        using var mat = new Mat(10, 10, MatType.CV_8UC1, Scalar.All(0));

        mat.Row(5).SetTo(expectedValue);

        for (int r = 0; r < mat.Rows; r++)
        {
            for (int c = 0; c < mat.Cols; c++)
            {
                var exp = (r == 5) ? expectedValue : 0;
                Assert.Equal(exp, mat.Get<byte>(r, c));
            }
        }
    }

    [Fact]
    public void RowMatCopyTo()
    {
        using var lenna = LoadImage("lenna.png", ImreadModes.Grayscale);
        using var mat = new Mat(lenna.Rows, lenna.Cols, MatType.CV_8UC1, Scalar.All(0));

        using var lenna10 = lenna.Row(10);
        using var mat10 = mat.Row(10);
        /*
        testOutputHelper.WriteLine("Data={0}, DataStart={1}, DataEnd={2}", lenna.Data, lenna.DataStart, lenna.DataEnd);
        testOutputHelper.WriteLine("Data={0}, DataStart={1}, DataEnd={2}", lenna10.Data, lenna10.DataStart, lenna10.DataEnd);
        testOutputHelper.WriteLine("Data={0}, DataStart={1}, DataEnd={2}", mat.Data, mat.DataStart, mat.DataEnd);
        testOutputHelper.WriteLine("Data={0}, DataStart={1}, DataEnd={2}", mat10.Data, mat10.DataStart, mat10.DataEnd);
        //*/
        lenna10.CopyTo(mat10);

        for (int r = 0; r < mat.Rows; r++)
        {
            for (int c = 0; c < mat.Cols; c++)
            {
                var exp = (r == 10) ? lenna.Get<byte>(r, c) : 0;
                Assert.Equal(exp, mat.Get<byte>(r, c));
            }
        }
    }

    [Fact(Skip = "heavy")]
    public void Issue349()
    {
        var array = new float[8, 8];
        var handle =
            System.Runtime.InteropServices.GCHandle.Alloc(array,
                System.Runtime.InteropServices.GCHandleType.Pinned);
        var ptr = handle.AddrOfPinnedObject();
        using var mat1 = Mat.WrapPixelData(8, 8, MatType.CV_32FC1, ptr);
        for (long i = 0; i < 1000000; i++)
        {
            using var mat2 = new Mat();
            Cv2.Idct(mat1, mat2);
            GC.KeepAlive(mat2);
        }

        handle.Free();
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/684
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FromStreamReadsRemainingSegment(bool publiclyVisible)
    {
        using var image = new Mat(2, 3, MatType.CV_8UC1, Scalar.All(42));
        Cv2.ImEncode(".png", image, out var png);
        var bytes = new byte[png.Length + 10];
        png.CopyTo(bytes, 7);
        using var stream = new System.IO.MemoryStream(bytes, 3, png.Length + 4, false, publiclyVisible);
        stream.Position = 4;

        using var decoded = Mat.FromStream(stream, ImreadModes.Unchanged);

        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal(image.Size(), decoded.Size());
        Assert.Equal((byte)42, decoded.At<byte>(1, 2));
        Assert.Throws<ArgumentException>(() => Mat.FromStream(stream, ImreadModes.Unchanged));
    }

    [Fact]
    public void ToRawBytesPreservesBitsAndReturnsIndependentStorage()
    {
        using var empty = new Mat();
        Assert.Empty(empty.ToRawBytes());
        using var signed = new Mat<sbyte>(1, 2);
        signed.SetArray(new sbyte[] { -1, -128 });
        Assert.Equal(new byte[] { 255, 128 }, signed.ToRawBytes());

        using var image = new Mat(1, 2, MatType.CV_16UC1);
        image.SetArray(new ushort[] { 0x1234, 0x5678 });
        var bytes = image.ToRawBytes();
        image.SetTo(Scalar.All(0));
        Assert.Equal(BitConverter.GetBytes((ushort)0x1234).Concat(BitConverter.GetBytes((ushort)0x5678)), bytes);
    }

    [Fact]
    public void ToRawBytesPacksMultiChannelRoi()
    {
        using var image = new Mat(2, 2, MatType.CV_8UC3);
        image.SetArray(new[] { new Vec3b(0, 0, 0), new Vec3b(1, 2, 3), new Vec3b(0, 0, 0), new Vec3b(4, 5, 6) });
        using var roi = image.Col(1);
        Assert.False(roi.IsContinuous());
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6 }, roi.ToRawBytes());
    }

    [Fact]
    public void ImEncodePreservesLegacyImageConversions()
    {
        using var image = new Mat(2, 3, MatType.CV_8UC1, Scalar.All(42));
        ImageEncodingParam[] options = [new(ImwriteFlags.PngCompression, 1)];
        var png = image.ImEncode(".png", options);
        Assert.True(Cv2.ImEncode(".png", image, out var expected, options));
        Assert.Equal(expected, png);
#pragma warning disable CS0618 // Exercise the obsolete aliases.
        Assert.Equal(png, image.ToBytes(".png", options));
        using var array = Mat.FromImageData(png, ImreadModes.Unchanged);
        using var span = Mat.FromImageData(png.AsSpan(), ImreadModes.Unchanged);
#pragma warning restore CS0618
        Assert.Equal(image.ToRawBytes(), array.ToRawBytes());
        Assert.Equal(image.ToRawBytes(), span.ToRawBytes());
    }

    [Fact]
    public void EncodeWritesOnlyTheEncodedBytes()
    {
        using var image = new Mat(2, 3, MatType.CV_8UC1, Scalar.All(42));
        var expected = image.ImEncode();
        using var stream = new System.IO.MemoryStream();
        Assert.True(Cv2.ImEncode(".png", image, stream));
        Assert.Equal(expected, stream.ToArray());
    }

    [Fact]
    public void TestStreamWriting()
    {
        using var m = new Mat(new Size(87, 92), MatType.CV_8UC1);
        Cv2.Randn(m, Scalar.RandomColor(), new Scalar(7));

        using var stream = new System.IO.MemoryStream();
        stream.Write([1, 2, 3, 4], 0, 4);
        m.WriteToStream(stream);

        stream.Position = 4;
        using var m2 = Mat.FromStream(stream, ImreadModes.Unchanged);
        Assert.Equal(m.Size(), m2.Size());
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/1288
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void TypeOfMatByteClone(int size)
    {
        {
            using var expected = new Mat(size, size, MatType.CV_8U);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
        {
            using var expected = new Mat<byte>(size, size);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/1288
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void TypeOfMatIntClone(int size)
    {
        {
            using var expected = new Mat(size, size, MatType.CV_32S);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
        {
            using var expected = new Mat<int>(size, size);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/1288
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void TypeOfMatDoubleClone(int size)
    {
        {
            using var expected = new Mat(size, size, MatType.CV_64F);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
        {
            using var expected = new Mat<double>(size, size);
            using var actual = expected.Clone();
            Assert.Equal(expected.Type(), actual.Type());
        }
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/1312
    /// </summary>
    [Fact]
    public void CreateMultiDimensional()
    {
        using var m = new Mat([10, 20, 30], MatType.CV_8UC1);

        Assert.False(m.Empty());
        Assert.Equal(3, m.Dims);
        Assert.Equal(-1, m.Rows);
        Assert.Equal(-1, m.Cols);
        Assert.Equal(new Size(20, 10), m.Size());
        Assert.Equal(10, m.Size(0));
        Assert.Equal(20, m.Size(1));
        Assert.Equal(30, m.Size(2));
    }

    /// <summary>
    /// https://github.com/shimat/opencvsharp/issues/1312
    /// </summary>
    [Fact]
    public void SubmatOfMultiDimensionalMat()
    {
        using var m = new Mat([5, 6, 7], MatType.CV_8UC1);
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                for (int k = 0; k < 7; k++)
                {
                    m.At<byte>(i, j, k) = (byte)(i + j + k);
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            using var mi_3d = m.SubMat(new Range[] { new Range(i, i + 1), Range.All, Range.All });
            Assert.Equal(3, mi_3d.Dims);
            Assert.Equal(1, mi_3d.Size(0));
            Assert.Equal(6, mi_3d.Size(1));
            Assert.Equal(7, mi_3d.Size(2));

            using var mi = mi_3d.Reshape(new int[] { mi_3d.Size(1), mi_3d.Size(2) });
            Assert.Equal(2, mi.Dims);
            Assert.Equal(6, mi.Size(0));
            Assert.Equal(7, mi.Size(1));

            for (int j = 0; j < 6; j++)
            {
                for (int k = 0; k < 7; k++)
                {
                    Assert.Equal((byte)(i + j + k), mi.At<byte>(j, k));
                }
            }
        }
    }

    // Regression test for https://github.com/shimat/opencvsharp/issues/1889
    [Fact]
    public void AsRowsParallelFor()
    {
        const int rows = 500;
        const int cols = 1_000;

        using var matX = new Mat(rows, cols, MatType.CV_32FC1);
        using var matY = new Mat(rows, cols, MatType.CV_32FC1);
        matX.SetTo(Scalar.All(0f));
        matY.SetTo(Scalar.All(0f));

        Parallel.For(0, rows, y =>
        {
            using var localX = matX.AsView<float>();
            using var localY = matY.AsView<float>();
            var rowX = localX.AsRows()[y];
            var rowY = localY.AsRows()[y];
            for (var x = 0; x < cols; x++)
            {
                rowX[x] = 11f;
                rowY[x] = 12f;
            }
        });

        using var viewX = matX.AsView<float>();
        using var viewY = matY.AsView<float>();
        var resultX = viewX.AsRows();
        var resultY = viewY.AsRows();
        for (var y = 0; y < rows; y++)
        {
            var rowX = resultX[y];
            var rowY = resultY[y];
            for (var x = 0; x < cols; x++)
            {
                Assert.Equal(11f, rowX[x]);
                Assert.Equal(12f, rowY[x]);
            }
        }
    }

    [Fact]
    public void AsRowsIndexerChecksRowBounds()
    {
        using var mat = new Mat(2, 2, MatType.CV_8UC1);

        Assert.Throws<ArgumentOutOfRangeException>(() => AccessRow(mat, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => AccessRow(mat, mat.Rows));

        static void AccessRow(Mat source, int row)
        {
            using var view = source.AsView<byte>();
            _ = view.AsRows()[row];
        }
    }
}
