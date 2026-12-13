// End-to-end smoke test for NativeAOT publishing: exercises the same categories of native/managed
// marshalling as the wasm E2E test (OpenCvSharp.Tests.Wasm/App.razor) - drawing, the ORB/OpenCL-probe
// path, an ImEncode/ImDecode codec round trip, and the dnn module's native wrapper - but via
// PublishAot=true (CoreCLR's ILCompiler) instead of Blazor wasm's Mono AOT compiler. Asserts and sets
// the process exit code instead of rendering to a page, since this is a plain console app. It also
// covers trimming-sensitive managed code paths.
using System.Globalization;
using OpenCvSharp;

try
{
    // Issue #2138: record-generated PrintMembers called ToString on byte*, causing
    // NativeAOT code generation to fail even without loading the native library.
    var pixelPos = new Point(1, 2);
    var pixelPtr = new IntPtr(123);
    var pixelText = new LineIterator.Pixel(pixelPos, pixelPtr).ToString();
    if (pixelText != $"Pixel {{ Pos = {pixelPos}, Ptr = {pixelPtr}, ValuePointer = {pixelPtr} }}")
        throw new InvalidOperationException($"Unexpected pixel formatting: {pixelText}");

    var version = Cv2.GetVersionString();

    using var mat = new Mat(256, 256, MatType.CV_8UC1, Scalar.All(0));
    Cv2.Rectangle(mat, new Rect(40, 40, 120, 120), Scalar.All(255), thickness: -1);
    Cv2.Circle(mat, new Point(180, 180), 30, Scalar.All(200), thickness: -1);

    using var typedMat = mat.AsTyped<byte>();
    if (typedMat.Data != mat.Data || typedMat[40, 40] != byte.MaxValue)
        throw new InvalidOperationException("Mat.AsTyped<byte>() did not share the drawn pixels");

    // Keep a separate closed type for the legacy reflection and trimming check.
    using var integers = new Mat(1, 1, MatType.CV_32SC1, Scalar.All(42));
#pragma warning disable CS0618
    using var legacy = integers.Cast<Mat<int>>();
#pragma warning restore CS0618
    if (legacy[0, 0] != 42)
        throw new InvalidOperationException("Legacy Mat.Cast failed after trimming");

    if (mat.Get<byte>(40, 40) != byte.MaxValue)
        throw new InvalidOperationException("Mat.Get<byte>() did not read the drawn pixel");

    using var line = new LineIterator(mat, new Point(39, 40), new Point(41, 40));
    if (!line.AsValues<byte>().SequenceEqual(new byte[] { 0, 255, 255 }))
        throw new InvalidOperationException("LineIterator.AsValues<byte>() did not read the drawn pixels");

    using var orb = ORB.Create(500);
    using var descriptors = new Mat();
    orb.DetectAndCompute(mat, default, out var keypoints, descriptors);

    foreach (var ext in new[] { ".jpg", ".png", ".tiff" })
    {
        var encoded = Cv2.ImEncode(ext, mat, out var buf);
        if (!encoded || buf.Length == 0)
            throw new InvalidOperationException($"ImEncode({ext}) failed or produced an empty buffer");

        using var decoded = Cv2.ImDecode(buf, ImreadModes.Unchanged);
        if (decoded.Empty() || decoded.Size() != mat.Size())
            throw new InvalidOperationException(
                $"ImDecode({ext}) round trip failed: empty={decoded.Empty()}, size={decoded.Size()}");
    }

    using var blob = Cv2.Dnn.BlobFromImage(mat, size: new Size(64, 64));
    if (blob.Empty())
        throw new InvalidOperationException("Cv2.Dnn.BlobFromImage produced an empty blob");

    var blobShape = string.Join('x', Enumerable.Range(0, blob.Dims).Select(blob.Size));

    Console.WriteLine(string.Format(
        CultureInfo.InvariantCulture,
        "ok: OpenCV {0}, ORB keypoints: {1}, dnn blob shape: {2}",
        version, keypoints.Length, blobShape));
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine("error: " + ex);
    return 1;
}
