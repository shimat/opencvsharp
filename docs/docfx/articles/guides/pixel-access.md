# Pixel Access

Use `Mat.At<T>` for occasional access and a typed view from `Mat.AsView<T>()` for pixel loops. Prefer an OpenCV operation such as `Cv2.CvtColor`, `Cv2.LUT`, or `Cv2.Transform` when one already expresses the operation because native operations are usually faster than a managed pixel loop.

## Match the element type

The generic type must match the complete element type of the matrix, including its depth and channel count.

| Mat type | C# element type |
|---|---|
| `CV_8UC1` | `byte` |
| `CV_8UC3` | `Vec3b` |
| `CV_8UC4` | `Vec4b` |
| `CV_16SC1` | `short` |
| `CV_32FC1` | `float` |
| `CV_64FC1` | `double` |

OpenCV stores color images in BGR order by default, so `Vec3b.Item0`, `Item1`, and `Item2` represent blue, green, and red respectively.

## Access an occasional pixel

`At<T>` returns a reference, so it can both read and update an element:

```csharp
using var image = Cv2.ImRead("input.jpg", ImreadModes.Color);
if (image.Type() != MatType.CV_8UC3)
{
    throw new InvalidOperationException($"Expected CV_8UC3, but received {image.Type()}.");
}

ref Vec3b pixel = ref image.At<Vec3b>(10, 20);
byte blue = pixel.Item0;
pixel.Item0 = pixel.Item2;
pixel.Item2 = blue;
```

The first coordinate is the row (`y`) and the second coordinate is the column (`x`).

Supply one coordinate per axis. A single index works for a 1D matrix and as a shorthand for the row in an N-by-1 column vector. A 1-by-N row vector takes `At<T>(0, col)`. For a scalar, use `At<T>()` with no coordinates.

Use `AtLinear<T>(index)` for a zero-based index across the whole matrix. The last axis varies fastest and the index skips padding, including between planes of a tensor. A 2-by-3 BGR image has six `Vec3b` pixels. Its fourth pixel is accessible as either `image.AtLinear<Vec3b>(3)` or `image.At<Vec3b>(1, 0)`.

Both methods check the pixel type and bounds. Keep the owner alive and its storage unchanged while using a returned reference.

## Process every pixel

`AsView<T>()` validates the pixel type and two-dimensional shape. Call `view.AsRows()` once before a loop to check the current layout and capture the row stride. Indexing the returned accessor checks row bounds without calling native code. Each row excludes padding, including in a region of interest.

```csharp
using var image = Cv2.ImRead("input.jpg", ImreadModes.Color);
using var view = image.AsView<Vec3b>();
var rows = view.AsRows();
for (int y = 0; y < rows.Count; y++)
{
    Span<Vec3b> row = rows[y];
    for (int x = 0; x < row.Length; x++)
    {
        ref Vec3b pixel = ref row[x];
        byte blue = pixel.Item0;
        pixel.Item0 = pixel.Item2;
        pixel.Item2 = blue;
    }
}
```

This example swaps the blue and red channels. For this particular operation, `Cv2.CvtColor(image, image, ColorConversionCodes.BGR2RGB)` is simpler and normally faster.

Keep all row accessors, spans and pixel references inside the view's `using` scope. Do not dispose the matrix or change its storage while using them. Each call to `view.RowSpan(y)` or `view.AsRows()` rechecks the layout. Previously returned rows cannot detect changes.

## Access raw components

Check `image.Type()` before interpreting raw bytes as color components. For a 640-pixel BGR row of type `CV_8UC3`, `image.AsRawRows<byte>()` returns 1920 bytes, one per component. A typed `Vec3b` view returns 640 pixels. A `CV_16UC3` row of the same width contains 3840 bytes. Use `image.AsRawRows<ushort>()` for its 1920 components. Raw access skips pixel type validation and performs no numeric conversion. Keep the matrix alive and its storage unchanged throughout access.

## Access a single row

Use `RowSpan<T>` when only one row is needed:

```csharp
using var grayscale = new Mat(480, 640, MatType.CV_8UC1);
Span<byte> firstRow = grayscale.RowSpan<byte>(0);
firstRow.Fill(0);
```

The span excludes any padding bytes between rows.

## Continuous matrices

`AsSpan<T>` returns a span over the entire matrix only when `Mat.IsContinuous()` is true. It returns an empty span for a non-contiguous matrix. Prefer `view.AsRows()` for pixel loops that also need to handle strided data.

## Obsolete indexers

`GetGenericIndexer<T>` and its indexer class use marshaling for each element and are obsolete. Existing code should move to `At<T>` or a typed view. `Mat<T>.GetIndexer()` remains available. The obsolete `Mat.AsRows<T>()` forwards to `Mat.AsRawRows<T>()`.

## Official OpenCV references

- [Basic operations on images in OpenCV-Python](https://docs.opencv.org/5.0/py_tutorials/py_core/py_basic_ops/py_basic_ops.html)
- [Mat: the basic image container](https://docs.opencv.org/5.0/tutorials/core/mat_the_basic_image_container/mat_the_basic_image_container.html)

## Related API

- [Mat](xref:OpenCvSharp.Mat)
- [MatRowAccessor&lt;T&gt;](xref:OpenCvSharp.MatRowAccessor`1)
- [Vec3b](xref:OpenCvSharp.Vec3b)
