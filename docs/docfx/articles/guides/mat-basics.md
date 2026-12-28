# Mat Basics

`Mat` is the central data container in OpenCV. It can represent an image, a numeric matrix, or a multidimensional tensor. Understanding its type, ownership, and copy behavior prevents many subtle bugs.

## Inspect a matrix

Always check that file loading succeeded before processing an image:

```csharp
using var image = Cv2.ImRead("input.jpg", ImreadModes.Color);
if (image.Empty())
{
    throw new FileNotFoundException("Could not decode input.jpg.");
}

Console.WriteLine($"Size: {image.Width} x {image.Height}");
Console.WriteLine($"Type: {image.Type()}");
Console.WriteLine($"Depth: {image.Depth()}");
Console.WriteLine($"Channels: {image.Channels()}");
```

`ImRead` does not throw merely because a file is missing or cannot be decoded. It returns an empty `Mat`.

## Understand MatType

A `MatType` combines element depth and channel count. For example, `CV_8UC3` means:

- `8U`: each channel is an unsigned 8-bit integer.
- `C3`: each element contains three channels.

A normal color image loaded with `ImreadModes.Color` is usually `CV_8UC3`, with channels in BGR order. A grayscale image is usually `CV_8UC1`. Algorithms may require a specific depth or channel count, so inspect the input and perform an explicit conversion when necessary.

## Get typed results from image operations

Import `OpenCvSharp.Typed` to use `TypedCv` operations that return an owned `Mat<T>`. `ImReadGrayscale` and `Canny` return a `Mat<byte>`, and `Resize` infers the output element type from its input.

```csharp
using OpenCvSharp;
using OpenCvSharp.Typed;

using var gray = TypedCv.ImReadGrayscale("input.png");
if (gray.Empty())
{
    throw new FileNotFoundException("Could not decode input.png.");
}

using var resized = TypedCv.Resize(gray, new Size(320, 240));
using var edges = TypedCv.Canny(resized, 50, 150);
```

Use `Cv2` when you need to reuse an existing destination or decode with flags such as `ImreadModes.Unchanged` that let the file determine the result type.

## Create a matrix

The following creates a 640 by 480 black BGR image and draws a filled blue rectangle:

```csharp
using var canvas = new Mat(
    rows: 480,
    cols: 640,
    type: MatType.CV_8UC3,
    s: Scalar.Black);

Cv2.Rectangle(
    canvas,
    new Rect(40, 30, 200, 120),
    Scalar.Blue,
    thickness: -1);
```

The first dimension is rows (height) and the second is columns (width).

## Regions of interest share data

A region of interest is a lightweight view over the original matrix:

```csharp
using var image = Cv2.ImRead("input.jpg", ImreadModes.Color);
using var region = image.SubMat(new Rect(X: 20, Y: 30, Width: 100, Height: 80));

region.SetTo(Scalar.Black);
```

Changing `region` also changes the corresponding pixels in `image`. Keep the parent matrix alive for at least as long as the region.

For a multidimensional `Mat`, `Mat<T>`, or `UMat`, pass one C# range per axis. The end of each range is exclusive, and `^` counts from the end of that axis. In a collection expression, put a range with no start index in parentheses, such as `(..)` or `(..2)`, because `..` at the start of an element denotes a spread.

```csharp
using var tensor = new Mat<byte>([2, 3, 4]);
using Mat<byte> slice = tensor.SubMat([1..2, (..2), ^2..]);
```

Use `Clone` when an independent copy is required:

```csharp
using var copy = image.Clone(new Rect(X: 20, Y: 30, Width: 100, Height: 80));
copy.SetTo(Scalar.Black);
```

Changing `copy` does not affect `image`.

## Convert depth and color separately

`ConvertTo` changes the element depth and optionally applies a scale and offset, but it does not perform color conversion:

```csharp
using var source8Bit = Cv2.ImRead("input.png", ImreadModes.Grayscale);
using var normalized = new Mat();

source8Bit.ConvertTo(normalized, MatType.CV_32FC1, alpha: 1.0 / 255.0);
```

Use `CvtColor` to change the color representation or channel count:

```csharp
using var color = Cv2.ImRead("input.jpg", ImreadModes.Color);
using var grayscale = new Mat();

Cv2.CvtColor(color, grayscale, ColorConversionCodes.BGR2GRAY);
```

## Wrap existing pixel data

`Mat.WrapPixelData` creates a matrix header over an existing managed array without copying it:

```csharp
byte[] pixels =
[
    0, 64,
    128, 255,
];

using var image = Mat.WrapPixelData(
    rows: 2,
    cols: 2,
    type: MatType.CV_8UC1,
    data: pixels);

Cv2.BitwiseNot(image, image);
```

The array is pinned while the `Mat` is alive, and changes are shared in both directions. Call `Clone` if OpenCV needs to own an independent copy. When using the `IntPtr` overload, the caller is responsible for keeping the underlying unmanaged memory valid and eventually releasing it.

## Migrate from `FromPixelData` (OCVS005)

This release keeps the existing `FromPixelData` methods on `Mat` and `Mat<T>` and the array constructor `new Mat<T>(sizes, data, steps)`. They still share or borrow storage. Recompiling calls produces warning `OCVS005`, which can fail builds that treat warnings as errors. Removal is planned for the next release. Migrate and rebuild dependent assemblies before upgrading to that release. `FromArray` remains a copying convenience.

Choose based on whether writes must reach the original buffer.

| Input | `CopyFromPixelData` | `WrapPixelData` |
| --- | --- | --- |
| Managed array | Independent storage. The input can be reused on return. | Shared writes. Keep the buffer out of pools until all views and operations finish. |
| `IntPtr` or `nint` | Keep the source readable during the call. | Caller-owned storage. Keep it valid for all views and operations. Pin it yourself if it points into managed memory. |

```csharp
byte[] pixels = [1, 2, 3, 0, 4, 5, 6, 0];
using var snapshot = Mat.CopyFromPixelData(2, 3, MatType.CV_8UC1, pixels, step: 4);
using var shared = Mat<byte>.WrapPixelData(2, 3, pixels, step: 4);
pixels[0] = 42;
// snapshot.At<byte>(0, 0) is 1. shared[0, 0] is 42.

// Replaces new Mat<byte>(sizes, pixels, steps) when the full strides fit.
using var tensor = Mat<byte>.WrapPixelData([2, 3], pixels, steps: [4]);
```

### Choose a replacement for each call

There is no automatic Code Fix for this warning. Search for `FromPixelData` and build with warnings enabled to locate array constructors too. First identify who owns the buffer and whether anyone reads later writes. Keep the original dimensions, pixel type and byte strides.

| Existing use | When the buffer covers all strides | When an independent snapshot is intended |
| --- | --- | --- |
| `Mat.FromPixelData(rows, cols, type, data, step)` | `Mat.WrapPixelData(rows, cols, type, data, step)` | `Mat.CopyFromPixelData(rows, cols, type, data, step)` |
| `Mat<T>.FromPixelData(rows, cols, data, step)` | `Mat<T>.WrapPixelData(rows, cols, data, step)` | `Mat<T>.CopyFromPixelData(rows, cols, data, step)` |
| `Mat.FromPixelData(sizes, type, data, steps)` | `Mat.WrapPixelData(sizes, type, data, steps)` | `Mat.CopyFromPixelData(sizes, type, data, steps)` |
| `Mat<T>.FromPixelData(sizes, ptr, steps)` or `new Mat<T>(sizes, array, steps)` | `Mat<T>.WrapPixelData(sizes, data, steps)` | `Mat<T>.CopyFromPixelData(sizes, data, steps)` |

Here `data` stands for the same array or pointer as before. Use Wrap for write-back, such as editing a locked bitmap. Dispose the view and all derived views before unlocking. Use Copy if the image must survive the lock.

```csharp
// ptr belongs to the caller and is valid only within this scope.
using var view = Mat.WrapPixelData(rows, cols, MatType.CV_8UC1, ptr, step);
Cv2.BitwiseNot(view, view); // Writes to the original buffer.
using var snapshot = Mat.CopyFromPixelData(rows, cols, MatType.CV_8UC1, ptr, step);
// The snapshot owns its pixels and can be used after the caller releases ptr.
```

### Check the last row

For positive dimensions, let `rowBytes = cols * bytesPerPixel`, including all channels. A zero `step` means tightly packed rows. With a positive step, Copy needs `(rows - 1) * step + rowBytes` bytes and Wrap needs `rows * step` bytes. Use checked arithmetic. OpenCV can transfer the full allocation through UMat, even if a CPU loop only visits the logical pixels.

For two rows of three bytes with a four-byte stride, Copy reads seven bytes. Wrap requires eight, including padding after the last row. For n-D storage, each outer step must cover the complete inner strides. Explicit steps can require storage even when an inner dimension is zero. A pointer does not tell OpenCvSharp how many bytes are available.

If a seven-byte buffer must receive writes, provision a full eight-byte buffer at the source or redesign the write-back. Copying silently loses shared writes. Until migration, keep a valid legacy CPU-only use scoped to its original buffer and avoid transfers that need full strides. If necessary, suppress `OCVS005` locally around that call while addressing the layout.

An empty dimension list denotes one scalar. Copy rejects zero-length axes. Keep the wrapping Mat alive if native code retains aliases outside managed tracking. Wrapping makes no initial CPU copy and does not guarantee zero GPU transfers.

### Verify the migration

For sharing, change a pixel through the Mat and check the original buffer, then test the reverse direction. For a snapshot, reuse the source and confirm the Mat is unchanged. Test an image with row padding. Keep pointer storage alive for every pending operation.

If warnings are errors, prefer migrating the call. For a temporary exception, bracket just that legacy call with `#pragma warning disable OCVS005` and `#pragma warning restore OCVS005`. Suppression cannot restore a removed API. Rebuild all dependent assemblies before switching to a version that removes these methods.

## Related guides

- [Pixel Access](pixel-access.md)
- [InputArray, OutputArray, and In-place Processing](input-output-arrays-and-in-place.md)
- [Copies, Native Memory, and Performance](memory-copy-and-performance.md)
- [Resource Management](resource-management.md)
- [Image Encoding and Conversion](image-conversion.md)

## Official OpenCV references

- [Mat: the basic image container](https://docs.opencv.org/5.0/tutorials/core/mat_the_basic_image_container/mat_the_basic_image_container.html)
- [OpenCV core functionality](https://docs.opencv.org/5.0/main_modules/core.html)

## Related API

- [Mat](xref:OpenCvSharp.Mat)
- [MatType](xref:OpenCvSharp.MatType)
- [Cv2](xref:OpenCvSharp.Cv2)
