# Migrating Mat code in OpenCvSharp5

This guide covers the [Mat changes in #2254](https://github.com/shimat/opencvsharp/issues/2254) relative to earlier OpenCvSharp5 builds. If you are upgrading from OpenCvSharp4, also read the [4 to 5 migration guide](migration-4-to-5.md).

Keep using `new Mat()` when OpenCV should determine the output type. You can still reuse a destination across calls. You do not need to add type arguments to existing pipelines.

```csharp
using var src = Cv2.ImRead("sample.png");
using var gray = new Mat();
using var edges = new Mat();
Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
Cv2.Canny(gray, edges, 50, 150);
```

## 1. Review calls that still compile

### Release and disposal

**Search for `Mat.Release()` first.** It used to call `Dispose()`. It now drops the current header's reference to its pixels and leaves an empty, reusable matrix. Use `using` or `Dispose()` for final cleanup. Other headers, including regions of interest (ROIs), keep their references to the original storage.

```csharp
using var image = new Mat<byte>(480, 640);
image.Release();
image.Create(240, 320, MatType.CV_8UC1);
```

### Pixel access

`At<T>` checks the complete pixel type, rank and coordinates in Release and Debug builds. A single index is valid for a 1D matrix or an N-by-1 column vector. On a multi-column image, choose coordinates or a row-major pixel index explicitly.

| Intent | Earlier code | Replacement |
| --- | --- | --- |
| First pixel of row i | `gray.At<byte>(i)` | `gray.At<byte>(i, 0)` |
| Pixel i of a row vector | `row.At<byte>(i)` | `row.At<byte>(0, i)` |
| Pixel i across the image | `gray.At<byte>(i)` | `gray.AtLinear<byte>(i)` |
| Blue component of BGR pixel (y, x) | `bgr.At<byte>(y, x * 3)` | `bgr.At<Vec3b>(y, x).Item0` |

`AtLinear<T>` skips row padding, including in non-contiguous ROIs. For a 2D pixel loop, obtain a checked view once. Keep the matrix alive and its storage stable while using any borrowed rows, spans or references.

```csharp
using var view = src.AsView<Vec3b>();
var rows = view.AsRows();
for (int y = 0; y < rows.Count; y++)
{
    var row = rows[y];
    for (int x = 0; x < row.Length; x++)
        row[x].Item0 = 0;
}
```

### Typed destinations

A `Mat<T>` keeps its declared pixel type when passed through a `Mat` variable to an `OutputArray` or `InputOutputArray` parameter. If OpenCV replaces a typed output header with an incompatible type, the call throws `OpenCVException`. Direct operations such as `Create` can also reject incompatible types before the native call.

```csharp
using var encoder = QRCodeEncoder.Create();
using var wrong = new Mat<short>();
Mat alias = wrong;
// encoder.Encode("hello", alias); // QR codes require CV_8UC1.

using var code = new Mat<byte>();
encoder.Encode("hello", code);
Cv2.BitwiseNot(code, code);
```

The same check applies to direct destinations such as `Cv2.Merge`, `SparseMat.CopyTo` and individual elements of the output collections passed to `Net.Forward` and `Feature2D.Compute`. The check compares OpenCV depth and channel count. Equivalent pixel types such as `Point` and `Vec2i` both accept `CV_32SC2`.

The native wrapper validates all staged typed outputs before applying any replacement headers. Writes to shared pixels and changes to untyped destinations can still be visible after an exception. Supported in-place operations still work. Operations such as `Cv2.Repeat` that require distinct input and output headers still reject the same matrix in both positions.

Use `AsTyped<T>()` for an independent typed header sharing existing pixels. Compatible layouts such as `Point`, `Vec2i` and `Size` all describe a complete `CV_32SC2` pixel. A single `int` describes only one channel. Use `ConvertTo` to change numeric depth and `Clone` to copy pixels.

### Array copies and signedness

`GetArray`, `SetArray`, `GetRectangularArray` and `SetRectangularArray` require matching depth, signedness, channel count and pixel size. The old exceptions for `byte` and `sbyte`, and for `short` and `ushort`, have been removed. For example, read a `CV_16SC1` matrix into `short[]`. Use `ToRawBytes()` to copy the packed pixel bytes without encoding or row padding.

Flat array transfers traverse all dimensions in row-major order. A rank-zero scalar has one element. An empty axis gives zero elements. Rectangular array transfers require a 2D matrix.

### Shared headers and row operations

- `Row`, `Col`, ranges, `SubMat` and `Clone` preserve the typed destination constraint even through a base reference. Slices share pixels. Clones own a copy.
- Matrix properties of `KalmanFilter` return independent headers sharing the current pixels. Reallocating a returned matrix no longer replaces the filter's internal header. Assign the property to replace the matrix. Treat input images borrowed by TrackerKCF and Facemark callbacks as read-only.
- Use an N-by-1 matrix for a growable vector. `Reserve`, `Resize`, `PopBack` and `PushBack(Mat)` operate on the first axis of matrices with at least two dimensions. Avoid negative counts and removing more rows than exist. The first append can establish an empty destination's shape.

## 2. Update calls that no longer compile

### Reshape

The old single integer selected a channel count on `Mat` and a row count on `Mat<T>`. Check the original receiver type before replacing calls. The new names distinguish these operations on `Mat`, `Mat<T>` and `UMat`.

| Earlier code | Replacement |
| --- | --- |
| `typed.Reshape(1)` | `typed.ReshapeRows(1)` |
| `mat.Reshape(0, 100)` | `mat.ReshapeRows(100)` |
| `mat.Reshape(1)` | `mat.ReshapeChannels(1)` |
| `mat.Reshape(3, 100)` | `mat.ReshapeChannels(3, rows: 100)` |
| `mat.Reshape(0, new int[] { 3, 2 })` | `mat.Reshape(new MatShape(3, 2))` |

Reshaping shares data. Clone a non-contiguous ROI first if the new shape changes row boundaries.

### Transpose

`Mat<T>.T()` now returns a lazy `MatExpr`, like `Mat.T()`. Keep the input alive until evaluation. Dispose the materialized result. Use `Cv2.Transpose(src, dst)` to write into an existing destination. `UMat.T()` remains eager.

```csharp
using var typed = new Mat<float>(2, 3, Scalar.All(1));
// Previously: using var result = typed.T();
using var result = typed.T().ToMat<float>();
```

### PushBack

The single-element overloads have been removed. Keep `PushBack(Mat)` for appending rows. To accumulate individual values, collect them in managed memory and create a matrix once.

```csharp
var points = new List<Point> { new(1, 2), new(3, 4) };
using var matrix = Mat.FromArray(points.ToArray());
```

## 3. Replace obsolete calls

These calls still work and produce compiler warnings. Projects treating warnings as errors may need to update them immediately.

| Earlier code | Replacement |
| --- | --- |
| `mat.Cast<Mat<byte>>()` | `mat.AsTyped<byte>()` |
| `mat.AsRows<byte>()` | `mat.AsRawRows<byte>()` for the same unchecked access |
| `mat.ToBytes(".png")` | `mat.ImEncode(".png")` for encoded data |
| `Mat.FromImageData(bytes)` | `Mat.ImDecode(bytes)` for encoded input |

## 4. Update the runtime

Update the managed package and native runtime together. Rebuild custom OpenCvSharpExtern binaries from the matching sources. The managed library checks the binding ABI on first native use. If you call `NativeMethods` directly, review the removed exports and [UMat signature changes](migration-4-to-5.md) before upgrading.
