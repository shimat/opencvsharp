using OpenCvSharp.Internal;
using OpenCvSharp.Internal.Vectors;

namespace OpenCvSharp;

/// <summary>
/// WeChat QRCode includes two CNN-based models:
/// A object detection model and a super resolution model.
/// Object detection model is applied to detect QRCode with the bounding box.
/// super resolution model is applied to zoom in QRCode when it is small.
/// </summary>
public class WeChatQRCode : CvObject
{
    /// <summary>
    /// Initialize the WeChatQRCode.
    /// It includes two ONNX models: an object detection model and a super resolution model.
    /// Pass empty strings to create a detector without neural network models.
    /// </summary>
    /// <param name="detectorModelPath">ONNX model file path for the detector</param>
    /// <param name="superResolutionModelPath">ONNX model file path for the super resolution model</param>
    public WeChatQRCode(
        string detectorModelPath = "",
        string superResolutionModelPath = "")
    {
        ArgumentNullException.ThrowIfNull(detectorModelPath);
        ArgumentNullException.ThrowIfNull(superResolutionModelPath);

        NativeMethods.HandleException(
            NativeMethods.wechat_qrcode_create_files(
                detectorModelPath, superResolutionModelPath,
                out var ptr));

        SetHandle(ptr);
    }

    private WeChatQRCode(IntPtr ptr)
    {
        SetHandle(ptr);
    }

    /// <summary>Loads the detector and super-resolution ONNX models from memory.</summary>
    /// <param name="detectorModel">Buffer containing the detector model.</param>
    /// <param name="superResolutionModel">Buffer containing the super-resolution model.</param>
    /// <returns>A detector using both models.</returns>
    public static WeChatQRCode CreateFromMemory(ReadOnlySpan<byte> detectorModel, ReadOnlySpan<byte> superResolutionModel)
    {
        ArgumentOutOfRangeException.ThrowIfZero(detectorModel.Length, nameof(detectorModel));
        ArgumentOutOfRangeException.ThrowIfZero(superResolutionModel.Length, nameof(superResolutionModel));
        NativeMethods.HandleException(NativeMethods.wechat_qrcode_create_buffer(
            detectorModel, (nuint)detectorModel.Length, superResolutionModel, (nuint)superResolutionModel.Length, out var ptr));
        return new WeChatQRCode(ptr);
    }

    private void SetHandle(IntPtr ptr)
    {
        SetSafeHandle(new OpenCvPtrSafeHandle(ptr, ownsHandle: true,
            releaseAction: h => NativeMethods.HandleException(NativeMethods.wechat_qrcode_delete(h))));
    }

    /// <summary>
    /// Both detects and decodes QR code.
    /// To simplify the usage, there is a only API: detectAndDecode
    /// </summary>
    /// <param name="inputImage">supports grayscale or color(BGR) image.</param>
    /// <param name="points">
    /// output array of vertices of the found QR code quadrangles.
    /// Each element is an array of 4 <see cref="Point2f"/> representing the corners of one detected QR code.
    /// Will be empty if not found.
    /// </param>
    /// <returns>list of decoded string.</returns>
    public string[] DetectAndDecode(InputArray inputImage, out Point2f[][] points)
    {
        using var pointsVec = new VectorOfVectorPoint2f();
        using var texts = new VectorOfString();
        NativeMethods.HandleException(
            NativeMethods.wechat_qrcode_WeChatQRCode_detectAndDecode_points(
                Handle, inputImage.Proxy, pointsVec.CvPtr, texts.CvPtr));

        points = pointsVec.ToArray();
        GC.KeepAlive(inputImage.Source);
        return texts.ToArray();
    }

    /// <summary>
    /// Both detects and decodes QR code.
    /// Returns each QR code's corner points as a raw <see cref="Mat"/> (4x2, CV_32FC1),
    /// which can be passed directly to other OpenCV functions.
    /// </summary>
    /// <param name="inputImage">supports grayscale or color(BGR) image.</param>
    /// <param name="bbox">
    /// output array of vertices of the found QR code quadrangles as raw <see cref="Mat"/> (4x2, CV_32FC1).
    /// Will be empty if not found.
    /// </param>
    /// <returns>list of decoded string.</returns>
    public string[] DetectAndDecodeRaw(InputArray inputImage, out Mat[] bbox)
    {
        using var bboxVec = new VectorOfMat();
        using var texts = new VectorOfString();
        NativeMethods.HandleException(
            NativeMethods.wechat_qrcode_WeChatQRCode_detectAndDecode(
                Handle, inputImage.Proxy, bboxVec.CvPtr, texts.CvPtr));

        bbox = bboxVec.ToArray();
        GC.KeepAlive(inputImage.Source);
        return texts.ToArray();
    }
}
