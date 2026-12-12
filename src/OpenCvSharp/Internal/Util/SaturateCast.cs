using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenCvSharp.Internal.Util;
#pragma warning disable 1591

public static class SaturateCast
{
    private const int LargestSingleBelowInt32Max = 2_147_483_520;

    // The bundled OpenCV uses a single-precision clamp before rounding on x86/x64
    // and in its WASM fallback. ARM64 rounds with an instruction that saturates to INT_MAX.
    private static readonly int SingleToInt32UpperBound = RuntimeInformation.ProcessArchitecture
        is Architecture.X86 or Architecture.X64 or Architecture.Wasm ? LargestSingleBelowInt32Max : int.MaxValue;

    // ReSharper disable UnusedMember.Global

    public static byte ToByte(sbyte v) => byte.CreateSaturating(v);
    public static byte ToByte(ushort v) => byte.CreateSaturating(v);
    public static byte ToByte(int v) => byte.CreateSaturating(v);
    public static byte ToByte(short v) => byte.CreateSaturating(v);
    public static byte ToByte(uint v) => byte.CreateSaturating(v);
    public static byte ToByte(float v) => ToByte((double)v);
    public static byte ToByte(double v) => RoundToInteger<byte>(v);
    public static byte ToByte(long v) => byte.CreateSaturating(v);
    public static byte ToByte(ulong v) => byte.CreateSaturating(v);

    public static sbyte ToSByte(byte v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(ushort v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(int v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(short v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(uint v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(float v) => ToSByte((double)v);
    public static sbyte ToSByte(double v) => RoundToInteger<sbyte>(v);
    public static sbyte ToSByte(long v) => sbyte.CreateSaturating(v);
    public static sbyte ToSByte(ulong v) => sbyte.CreateSaturating(v);

    public static ushort ToUInt16(sbyte v) => ushort.CreateSaturating(v);
    public static ushort ToUInt16(short v) => ushort.CreateSaturating(v);
    public static ushort ToUInt16(int v) => ushort.CreateSaturating(v);
    public static ushort ToUInt16(uint v) => ushort.CreateSaturating(v);
    public static ushort ToUInt16(float v) => ToUInt16((double)v);
    public static ushort ToUInt16(double v) => RoundToInteger<ushort>(v);
    public static ushort ToUInt16(long v) => ushort.CreateSaturating(v);
    public static ushort ToUInt16(ulong v) => ushort.CreateSaturating(v);

    public static short ToInt16(ushort v) => short.CreateSaturating(v);
    public static short ToInt16(int v) => short.CreateSaturating(v);
    public static short ToInt16(uint v) => short.CreateSaturating(v);
    public static short ToInt16(float v) => ToInt16((double)v);
    public static short ToInt16(double v) => RoundToInteger<short>(v);
    public static short ToInt16(long v) => short.CreateSaturating(v);
    public static short ToInt16(ulong v) => short.CreateSaturating(v);

    public static int ToInt32(uint v) => int.CreateSaturating(v);
    public static int ToInt32(long v) => int.CreateSaturating(v);
    public static int ToInt32(ulong v) => int.CreateSaturating(v);
    public static int ToInt32(float v) => v > LargestSingleBelowInt32Max ? SingleToInt32UpperBound : ToInt32((double)v);
    public static int ToInt32(double v) => RoundToInteger<int>(v);

    public static uint ToUInt32(sbyte v) => uint.CreateSaturating(v);
    public static uint ToUInt32(short v) => uint.CreateSaturating(v);
    public static uint ToUInt32(int v) => uint.CreateSaturating(v);
    public static uint ToUInt32(long v) => uint.CreateSaturating(v);
    public static uint ToUInt32(ulong v) => uint.CreateSaturating(v);

    public static uint ToUInt32(float v) => ToUInt32((double)v);
    public static uint ToUInt32(double v) => RoundToInteger<uint>(v);

    public static ulong ToUInt64(sbyte v) => ulong.CreateSaturating(v);
    public static ulong ToUInt64(short v) => ulong.CreateSaturating(v);
    public static ulong ToUInt64(int v) => ulong.CreateSaturating(v);
    public static ulong ToUInt64(long v) => ulong.CreateSaturating(v);

    public static long ToInt64(ulong v) => long.CreateSaturating(v);

    private static T RoundToInteger<T>(double value) where T : IBinaryInteger<T>
    {
        // OpenCV leaves NaN unspecified. Use the same result across .NET runtimes.
        if (double.IsNaN(value))
            return T.Zero;

        return T.CreateSaturating(Math.Round(value, MidpointRounding.ToEven));
    }
}
