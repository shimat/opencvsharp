using System.Numerics.Tensors;

namespace OpenCvSharp.TensorExtensions;

/// <summary>Provides temporary, writable tensor views of Mat storage.</summary>
public static class MatTensorExtensions
{
    /// <summary>Processes a tensor synchronously while its backing Mat is alive.</summary>
    public delegate void TensorAction<T>(TensorSpan<T> tensor) where T : unmanaged;

    /// <summary>
    /// Borrows the Mat dimensions followed by a channel axis, including for single-channel data.
    /// Strides preserve padding and ROI offsets. Do not dispose or reallocate the Mat during the call.
    /// </summary>
    public static unsafe void WithTensorSpan<T>(this Mat mat, TensorAction<T> action) where T : unmanaged
    {
        ArgumentNullException.ThrowIfNull(mat);
        ArgumentNullException.ThrowIfNull(action);
        if (mat.Empty())
            throw new ArgumentException("A non-empty Mat is required.", nameof(mat));

        var depth = mat.Depth();
        if (!(typeof(T) == typeof(byte) && depth == MatType.CV_8U ||
              typeof(T) == typeof(sbyte) && depth == MatType.CV_8S ||
              typeof(T) == typeof(ushort) && depth == MatType.CV_16U ||
              typeof(T) == typeof(short) && depth == MatType.CV_16S ||
              typeof(T) == typeof(int) && depth == MatType.CV_32S ||
              typeof(T) == typeof(uint) && depth == MatType.CV_32U ||
              typeof(T) == typeof(long) && depth == MatType.CV_64S ||
              typeof(T) == typeof(ulong) && depth == MatType.CV_64U ||
              typeof(T) == typeof(float) && depth == MatType.CV_32F ||
              typeof(T) == typeof(double) && depth == MatType.CV_64F ||
              typeof(T) == typeof(Half) && depth == MatType.CV_16F))
            throw new ArgumentException("Tensor element type must match the Mat depth.", nameof(mat));

        var dims = mat.Dims;
        Span<nint> lengths = stackalloc nint[dims + 1];
        Span<nint> strides = stackalloc nint[dims + 1];
        lengths[dims] = mat.Channels();
        strides[dims] = lengths[dims] == 1 ? 0 : 1;
        nint extent = lengths[dims];
        checked
        {
            for (var i = 0; i < dims; i++)
            {
                lengths[i] = mat.Size(i);
                strides[i] = lengths[i] == 1 ? 0 : (nint)mat.Step1(i);
                extent += (lengths[i] - 1) * strides[i];
            }
        }

        try
        {
            action(new TensorSpan<T>((T*)mat.DataPointer, extent, lengths, strides));
        }
        finally
        {
            GC.KeepAlive(mat);
        }
    }
}
