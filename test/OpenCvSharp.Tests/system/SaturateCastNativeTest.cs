using OpenCvSharp.Internal.Util;
using Xunit;

namespace OpenCvSharp.Tests;

public class SaturateCastNativeTest
{
    [Theory]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MinValue)]
    [InlineData(-2147483648.5)]
    [InlineData(-32768.5)]
    [InlineData(-32767.5)]
    [InlineData(-128.5)]
    [InlineData(-127.5)]
    [InlineData(-2.5)]
    [InlineData(-1.5)]
    [InlineData(-0.5000000000000001)]
    [InlineData(-0.5)]
    [InlineData(-0.0)]
    [InlineData(0.49999999999999994)]
    [InlineData(0.5)]
    [InlineData(0.5000000000000001)]
    [InlineData(1.5)]
    [InlineData(2.5)]
    [InlineData(126.5)]
    [InlineData(127.5)]
    [InlineData(254.5)]
    [InlineData(255.5)]
    [InlineData(32766.5)]
    [InlineData(32767.5)]
    [InlineData(65534.5)]
    [InlineData(65535.5)]
    [InlineData(2147483646.5)]
    [InlineData(2147483647.5)]
    [InlineData(4294967294.5)]
    [InlineData(4294967295.5)]
    [InlineData(4294967296.0)]
    [InlineData(double.MaxValue)]
    [InlineData(double.PositiveInfinity)]
    public void DoubleConversionMatchesOpenCv(double value)
    {
        using var source = new Mat(1, 1, MatType.CV_64FC1);
        using var destination = new Mat();
        source.At<double>(0, 0) = value;

        Assert.Equal(ReadNativeCast<byte>(source, destination, MatType.CV_8UC1), SaturateCast.ToByte(value));
        Assert.Equal(ReadNativeCast<sbyte>(source, destination, MatType.CV_8SC1), SaturateCast.ToSByte(value));
        Assert.Equal(ReadNativeCast<ushort>(source, destination, MatType.CV_16UC1), SaturateCast.ToUInt16(value));
        Assert.Equal(ReadNativeCast<short>(source, destination, MatType.CV_16SC1), SaturateCast.ToInt16(value));
        Assert.Equal(ReadNativeCast<int>(source, destination, MatType.CV_32SC1), SaturateCast.ToInt32(value));
        Assert.Equal(ReadNativeCast<uint>(source, destination, MatType.CV_32UC1), SaturateCast.ToUInt32(value));
    }

    [Theory]
    [InlineData(float.NegativeInfinity)]
    [InlineData(float.MinValue)]
    [InlineData(-2147483648f)]
    [InlineData(-32768.5f)]
    [InlineData(-128.5f)]
    [InlineData(-2.5f)]
    [InlineData(-1.5f)]
    [InlineData(-0.5f)]
    [InlineData(0.49999997f)]
    [InlineData(0.5f)]
    [InlineData(0.50000006f)]
    [InlineData(1.5f)]
    [InlineData(2.5f)]
    [InlineData(127.5f)]
    [InlineData(254.5f)]
    [InlineData(255.5f)]
    [InlineData(32767.5f)]
    [InlineData(65534.5f)]
    [InlineData(65535.5f)]
    [InlineData(2147483520f)]
    [InlineData(2147483648f)]
    [InlineData(4294967040f)]
    [InlineData(4294967296f)]
    [InlineData(float.MaxValue)]
    [InlineData(float.PositiveInfinity)]
    public void SingleConversionMatchesOpenCv(float value)
    {
        using var source = new Mat(1, 1, MatType.CV_32FC1);
        using var destination = new Mat();
        source.At<float>(0, 0) = value;

        Assert.Equal(ReadNativeCast<byte>(source, destination, MatType.CV_8UC1), SaturateCast.ToByte(value));
        Assert.Equal(ReadNativeCast<sbyte>(source, destination, MatType.CV_8SC1), SaturateCast.ToSByte(value));
        Assert.Equal(ReadNativeCast<ushort>(source, destination, MatType.CV_16UC1), SaturateCast.ToUInt16(value));
        Assert.Equal(ReadNativeCast<short>(source, destination, MatType.CV_16SC1), SaturateCast.ToInt16(value));
        Assert.Equal(ReadNativeCast<uint>(source, destination, MatType.CV_32UC1), SaturateCast.ToUInt32(value));

        const int largestSingleBelowIntMax = 2147483520;
        int native = ReadNativeCast<int>(source, destination, MatType.CV_32SC1);
        int managed = SaturateCast.ToInt32(value);
        if (value > largestSingleBelowIntMax)
        {
            // Some native backends (including SSE2) cap cvRound(float) at the largest
            // float below int.MaxValue. The managed API saturates to the integer bound.
            Assert.Contains(native, new[] { largestSingleBelowIntMax, int.MaxValue });
            Assert.Equal(int.MaxValue, managed);
        }
        else
        {
            Assert.Equal(native, managed);
        }
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-32769)]
    [InlineData(-32768)]
    [InlineData(-129)]
    [InlineData(-128)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(255)]
    [InlineData(256)]
    [InlineData(32767)]
    [InlineData(32768)]
    [InlineData(65535)]
    [InlineData(65536)]
    [InlineData(int.MaxValue)]
    public void Int32ConversionMatchesOpenCv(int value)
    {
        using var source = new Mat(1, 1, MatType.CV_32SC1);
        using var destination = new Mat();
        source.At<int>(0, 0) = value;

        Assert.Equal(ReadNativeCast<byte>(source, destination, MatType.CV_8UC1), SaturateCast.ToByte(value));
        Assert.Equal(ReadNativeCast<sbyte>(source, destination, MatType.CV_8SC1), SaturateCast.ToSByte(value));
        Assert.Equal(ReadNativeCast<ushort>(source, destination, MatType.CV_16UC1), SaturateCast.ToUInt16(value));
        Assert.Equal(ReadNativeCast<short>(source, destination, MatType.CV_16SC1), SaturateCast.ToInt16(value));
        Assert.Equal(ReadNativeCast<uint>(source, destination, MatType.CV_32UC1), SaturateCast.ToUInt32(value));
        Assert.Equal(ReadNativeCast<ulong>(source, destination, MatType.CV_64UC1), SaturateCast.ToUInt64(value));
    }

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(-2147483649L)]
    [InlineData(-2147483648L)]
    [InlineData(-32769L)]
    [InlineData(-32768L)]
    [InlineData(-129L)]
    [InlineData(-128L)]
    [InlineData(-1L)]
    [InlineData(0L)]
    [InlineData(127L)]
    [InlineData(128L)]
    [InlineData(255L)]
    [InlineData(256L)]
    [InlineData(32767L)]
    [InlineData(32768L)]
    [InlineData(65535L)]
    [InlineData(65536L)]
    [InlineData(2147483647L)]
    [InlineData(2147483648L)]
    [InlineData(4294967295L)]
    [InlineData(4294967296L)]
    [InlineData(long.MaxValue)]
    public void Int64ConversionMatchesOpenCv(long value)
    {
        using var source = new Mat(1, 1, MatType.CV_64SC1);
        using var destination = new Mat();
        source.At<long>(0, 0) = value;

        Assert.Equal(ReadNativeCast<byte>(source, destination, MatType.CV_8UC1), SaturateCast.ToByte(value));
        Assert.Equal(ReadNativeCast<sbyte>(source, destination, MatType.CV_8SC1), SaturateCast.ToSByte(value));
        Assert.Equal(ReadNativeCast<ushort>(source, destination, MatType.CV_16UC1), SaturateCast.ToUInt16(value));
        Assert.Equal(ReadNativeCast<short>(source, destination, MatType.CV_16SC1), SaturateCast.ToInt16(value));
        Assert.Equal(ReadNativeCast<int>(source, destination, MatType.CV_32SC1), SaturateCast.ToInt32(value));
        Assert.Equal(ReadNativeCast<uint>(source, destination, MatType.CV_32UC1), SaturateCast.ToUInt32(value));
        Assert.Equal(ReadNativeCast<ulong>(source, destination, MatType.CV_64UC1), SaturateCast.ToUInt64(value));
    }

    [Theory]
    [InlineData(0UL)]
    [InlineData(127UL)]
    [InlineData(128UL)]
    [InlineData(255UL)]
    [InlineData(256UL)]
    [InlineData(32767UL)]
    [InlineData(32768UL)]
    [InlineData(65535UL)]
    [InlineData(65536UL)]
    [InlineData(2147483647UL)]
    [InlineData(2147483648UL)]
    [InlineData(4294967295UL)]
    [InlineData(4294967296UL)]
    [InlineData(9223372036854775807UL)]
    [InlineData(9223372036854775808UL)]
    [InlineData(ulong.MaxValue)]
    public void UInt64ConversionMatchesOpenCv(ulong value)
    {
        using var source = new Mat(1, 1, MatType.CV_64UC1);
        using var destination = new Mat();
        source.At<ulong>(0, 0) = value;

        Assert.Equal(ReadNativeCast<byte>(source, destination, MatType.CV_8UC1), SaturateCast.ToByte(value));
        Assert.Equal(ReadNativeCast<sbyte>(source, destination, MatType.CV_8SC1), SaturateCast.ToSByte(value));
        Assert.Equal(ReadNativeCast<ushort>(source, destination, MatType.CV_16UC1), SaturateCast.ToUInt16(value));
        Assert.Equal(ReadNativeCast<short>(source, destination, MatType.CV_16SC1), SaturateCast.ToInt16(value));
        Assert.Equal(ReadNativeCast<int>(source, destination, MatType.CV_32SC1), SaturateCast.ToInt32(value));
        Assert.Equal(ReadNativeCast<uint>(source, destination, MatType.CV_32UC1), SaturateCast.ToUInt32(value));
        Assert.Equal(ReadNativeCast<long>(source, destination, MatType.CV_64SC1), SaturateCast.ToInt64(value));
    }

    private static T ReadNativeCast<T>(Mat source, Mat destination, MatType type) where T : unmanaged
    {
        // A one-element source takes the scalar saturate_cast path in Mat::convertTo.
        source.ConvertTo(destination, type);
        return destination.At<T>(0, 0);
    }
}
