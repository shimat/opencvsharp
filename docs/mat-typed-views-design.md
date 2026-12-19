# Typed matrices and views in OpenCvSharp

**Status** - Historical design exploration for [#2254](https://github.com/shimat/opencvsharp/issues/2254). The options and next steps below describe the original baseline. Implementation has since progressed on the development branch.

## Agreed direction for the next design cycle

Keep `Mat` as the default for OpenCV calls. Favor retaining `Mat<T>` for typed signatures and results, consistent with C++ `cv::Mat_<T>`. Revisit whether it should inherit from `Mat`. Prioritize a lightweight, checked `MatView<T>` for temporary pixel access. The view name and lifetime rules are provisional.

| Role | Preferred use | What the prototype must establish |
| --- | --- | --- |
| `Mat` | Default storage and interchange type, including outputs that may change type | Preserve familiar C++ call patterns and explicit conversion semantics |
| `Mat<T>` | Durable typed parameters, fields and results such as `Mat<Point>[]` | Compare hardened inheritance (A) with an independent header through composition (B). Test typed outputs separately. |
| `MatView<T>` | Short-lived typed access to pixels, including non-contiguous rows | Prototype checked borrowing (C), measure overhead and specify what happens when the owner changes or is disposed. |

Start with C for access and B for durable typed matrices. Compare A on the same examples before deciding the inheritance question. A stack-only view cannot replace a returned array of typed matrices. Removing `Mat<T>` would require a separate proposal with consumer evidence and a migration path.

Judge each option by how easily an OpenCV C++ example ports to C#, including the meaning of output arguments, shallow copies, and reshape operations. Record differences that callers would have to learn. Do not use upstream frequency alone to decide removal.

## Where to resume

1. Record the published NuGet version and tag in #2254. Check the actual public API, the OpenCV submodule revision, [#2251](https://github.com/shimat/opencvsharp/issues/2251) and [#2253](https://github.com/shimat/opencvsharp/pull/2253). The snapshots below predate that release. Do not assume the draft shipped.
2. Read `.github/copilot-instructions.md`. Start from an up-to-date main in a clean worktree. Reproduce the five observations below. Fix scalar enumeration independently if confirmed. Keep behavioral corrections separate from the architectural prototype.
3. Inventory public, internal and consumer uses of `Mat<T>` with Roslyn symbols. Distinguish inputs, outputs, accessors, returned arrays, fields, subclasses and calls relying on inherited overloads. Include aliases and inferred types. Ask users for C++ ports where a typed matrix is part of the signature.
4. Prototype the alternatives in isolated branches, run the acceptance matrix, and post measurements and the compatibility decision to #2254. Keep [the pixel-buffer migration](https://github.com/shimat/opencvsharp/issues/2251) separate. The current release adds Copy and Wrap and warns on FromPixelData. Removal is planned for the following release. Neither step depends on this design or on [native-only pin lifetime](https://github.com/shimat/opencvsharp/issues/2256).

## What C++ actually does

At OpenCV [e4f78fbc](https://github.com/opencv/opencv/tree/e4f78fbcf1a773fbed69e14500e8b734963eb585), [Mat_ inherits Mat](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/modules/core/include/opencv2/core/mat.hpp#L2588). The [standard aliases](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/modules/core/include/opencv2/core/mat.hpp#L2763-L2791) include `Mat1d` and `Mat3b`. The [typed output overload](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/modules/core/include/opencv2/core/mat.inl.hpp#L385-L387) supplies `FIXED_TYPE`. Passing through a plain `Mat&` can lose that overload selection. [Assignment from Mat](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/modules/core/include/opencv2/core/mat.inl.hpp#L1713-L1731) can share, reshape or convert depending on type. A checked C# view should reject incompatible types predictably. Make conversion explicit and document that difference.

### Source survey

Counts are files containing a spelling after approximate comment and literal removal. "Either" is the union. "Typed" includes standard aliases. "Both" counts files that also use plain `Mat`. The denominator for the percentage is "Either".

| Upstream scope | Scanned | Either | Plain | Typed | Both | Typed share |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Module implementation .cpp | 705 | 540 | 538 | 56 | 54 | 10.4% |
| Module test .cpp | 305 | 255 | 254 | 70 | 69 | 27.5% |
| C++ sample .cpp | 198 | 190 | 190 | 25 | 25 | 13.2% |
| Module include .hpp | 242 | 56 | 54 | 8 | 6 | 14.3% |

Typed use is a minority in these files and frequently coexists with plain Mat. Examples include [calibration intermediates](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/modules/calib/src/calibration.cpp#L547-L548), [typed pixel arrays](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/samples/cpp/detect_mser.cpp#L234-L247) and [initialization](https://github.com/opencv/opencv/blob/e4f78fbcf1a773fbed69e14500e8b734963eb585/samples/cpp/3calibration.cpp#L237-L242). As an external illustration, [ROS cv_bridge](https://github.com/ros-perception/vision_opencv/blob/rolling/cv_bridge/src/cv_bridge.cpp#L607-L609) wraps compressed bytes in a typed input and decodes to a plain Mat. External examples are excluded from the table.

The survey includes declarations and implementation details. It misses user-defined aliases and inferred types, and cannot distinguish an initializer from a persistent typed object. It measures neither unique users nor downstream adoption. Include files are not a count of public signatures. Re-run the appendix before using the figures for another revision.

## OpenCvSharp baseline

At [6d1a97e8](https://github.com/shimat/opencvsharp/tree/6d1a97e82fa7e5c0f529b0754e3b8d2a73cae64d), [Mat<T>](../src/OpenCvSharp/Modules/core/Mat/MatOfT.cs) checks some construction paths. Its base permits changing the header. [OutputArray](../src/OpenCvSharp/Modules/core/InputArray.cs) passes a Mat handle and kind without a distinct typed output contract. Hiding Create cannot intercept base references or native output operations.

Five temporary xUnit probes passed on Windows x64 with .NET 10 at [5feaa66b](https://github.com/shimat/opencvsharp/commit/5feaa66b97716d0f84585aaf56db7375b8fa86e8). These are observations, not desired assertions. Recreate fresh inputs per row. Inspect Type() only after a mismatch.

| Probe | Observed | Desired decision |
| --- | --- | --- |
| `Mat b = f; b.Create(2, 3, MatType.CV_8UC1)` with `f = new Mat<float>(2, 3)` | f becomes CV_8UC1 | Reject or isolate header mutation |
| `u.AssignTo(f)` with `u = new Mat<byte>(2, 3)` | Same mismatch | Preserve shallow sharing for compatible data |
| `u.ConvertTo(f, MatType.CV_8UC1)` | Same mismatch | Reject incompatible output before mutation |
| `u.Reshape(1)` vs `((Mat)u).Reshape(1)` | 1 x 6 vs 2 x 3 | Distinguish rows from channels explicitly |
| `new Mat<byte>(Array.Empty<int>(), new byte[] { 7 })` | Total is 1, enumeration yields 0 | One scalar element, zero for a zero-length axis |

The scalar probe was also reproduced at [4f5b680c](https://github.com/shimat/opencvsharp/commit/4f5b680c) using the public constructor above. Count the values with a `foreach` loop.

Existing consumers include [connected-component outputs and FindContoursAsMat](../src/OpenCvSharp/Cv2/Cv2_imgproc.cs) and [geometry outputs](../src/OpenCvSharp/Cv2/Cv2_geometry.cs). Include both when evaluating changes. The raw buffer type, pixel type and ownership are independent. A byte array can hold CV_8UC3 pixels. A checked pixel view uses Vec3b in that case.

## Alternatives

| Option | How a C++ caller would port code | Main cost or failure mode |
| --- | --- | --- |
| A. Harden inheritance | Keep `Mat<T> : Mat`, typed ROI and implicit use as Mat. Enforce the expected element type through every mutation and output path. | A base reference bypasses hidden methods. Native output requires cooperation at the proxy boundary. Checking after a write is too late. |
| B. Compose a typed matrix | Keep `Mat<T>` as a disposable object with a private Mat header. Expose only type-preserving operations and explicit input or constrained output adapters. | Existing base conversions and overloads break. Forwarding many operations increases surface area. Returning the mutable inner header defeats type guarantees. |
| C. Add checked views | Use Mat for OpenCV operations and borrow a typed view locally. Validate depth, channels and layout once on acquisition. | A borrowed view can outlive valid storage after explicit disposal or reallocation. A ref struct alone cannot prevent this. It cannot be an array element or an ordinary class field. |

### Prototype C with B's retained header

Illustrative API only. No names have been reserved.

```cpp
cv::Mat src = cv::imread(path);
cv::Mat_<uchar> gray;
cv::cvtColor(src, gray, cv::COLOR_BGR2GRAY);
gray(0, 0) = 255;
```

```csharp
using var src = Cv2.ImRead(path);
using var gray = new Mat();
Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
SetFirst(gray.AsView<byte>());

static void SetFirst(MatView<byte> pixels) => pixels[0, 0] = 255;

// A separate header for storing a typed result or returning an ROI.
using Mat<byte> retained = gray.Retain<byte>();
```

- **Borrowed access.** Prototype a scoped `MatView<T>` for synchronous loops. Reuse [MatRowAccessor](../src/OpenCvSharp/Modules/core/Mat/MatRowAccessor.cs) where layout permits. Require the owner to stay alive and unchanged during the borrow. Compare a scoped callback with explicit borrow rules. A callback alone cannot stop mutation via another reference. If invalidation cannot be detected or prevented at an acceptable cost, prefer a retained header for the safe API. Document the lifetime of any row span or returned reference.
- **Retained access.** Prototype a disposable `Mat<T>` containing a separate shallow header that shares the data and tracked pin. A parent's reallocation detaches that parent. The retained view must continue to address the original pixels. Disposal releases its own header exactly once. Borrowed IntPtr memory still needs its external owner. No new guarantee for untracked native aliases. Reject mismatches before exposing typed access. Never silently clone pixel data.
- **Output.** Start with Mat destinations and acquire a typed view after the call. Separately test a native fixed-type output proxy for B and A, including InputOutputArray, empty destinations and header-changing calls. Reject incompatible output before writing. If this cannot be guaranteed, exclude the typed object from those outputs. Avoid implicit conversions that leak a mutable inner header.
- **Porting.** Compare `Mat.Create<Vec3b>(rows, cols)` and `new Mat<Vec3b>(rows, cols)`. Keep `Mat.Reshape(cn, rows)` close to C++. Consider `ReshapeRows(rows)` for the typed shortcut. Test ROI, clone, transpose, array results and named arguments. Keep raw channel spans available separately from checked pixel views.

### Acceptance matrix

| Area | Required evidence |
| --- | --- |
| Correctness | Exercise the five probes, equal-size incompatible types, empty output, rank-zero, 1-D, n-D, non-contiguous ROI, row padding, and a parent reassigned during a view. Verify actual values and unchanged failed outputs. |
| Ownership | Test parent-first and view-first disposal, compacting GC, pooled arrays, pointer ownership, nested ROIs, CPU UMat mappings and pending operations. Record device-backed OpenCL separately. Do not access an expired pointer to test invalidation. |
| Compatibility | Compile existing source and run a previously compiled consumer against each candidate. Cover `Mat<Point>[]`, inherited members, typed parameters and overload resolution. Inventory public API differences. Test net8.0 library, Windows x64, NativeAOT and cross-platform CI. |
| Cost | Benchmark acquisition, 3 x 3 and 1080p loops, padded ROI, repeated shallow headers and output calls against Mat<T>, At<T> and AsRows<T>. Report elapsed time, managed allocations, native header allocations and interop calls. Keep per-element validation out of the fast loop. |

## Decision record to fill in

- Package, tag, submodule SHA and linked prototype commits
- C++ translations and downstream source and binary impact
- Selected lifetime and output rules, including failure behavior
- Choice of inheritance or composition for `Mat<T>`, typed factories and return types
- Measurements, rejected alternatives, deprecations, analyzer scope and migration examples

Keep the existing hierarchy if it can enforce the same safety contract at lower compatibility cost. Otherwise document how composition would preserve the typed use cases. A migration must preserve sharing, disposal, evaluation count and overload selection. Skip automatic fixes when equivalence cannot be established.

## Appendix - Reproduce the survey

Run the following as a Node.js CommonJS script from the OpenCvSharp root with the pinned Git objects available under `opencv`. It reads Git blobs without changing either checkout.

```js
const { execFileSync } = require('node:child_process');
const ref = 'e4f78fbcf1a773fbed69e14500e8b734963eb585';
const groups = {
  src: /^modules\/[^/]+\/src\/.*\.cpp$/,
  test: /^modules\/[^/]+\/test\/.*\.cpp$/,
  samples: /^samples\/cpp\/.*\.cpp$/,
  include: /^modules\/[^/]+\/include\/.*\.hpp$/
};
function git(args, input) {
  return execFileSync('git', args, { cwd: 'opencv', input, maxBuffer: 250000000 });
}
const paths = git(['ls-tree', '-r', '--name-only', ref]).toString().split('\n');
for (const [name, pattern] of Object.entries(groups)) {
  const files = paths.filter(path => pattern.test(path));
  const data = git(['cat-file', '--batch'], files.map(f => ref + ':' + f + '\n').join(''));
  let pos = 0, plain = 0, typed = 0, both = 0;
  for (const file of files) {
    const end = data.indexOf(10, pos);
    const header = data.toString('ascii', pos, end);
    if (!header.includes(' blob ')) throw Error(file);
    const size = Number(header.split(' ').pop());
    const src = data.toString('utf8', end + 1, end + 1 + size)
      .replace(/\/\*[\s\S]*?\*\/|\/\/[^\n]*|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\\n])*'/g, ' ');
    pos = end + 2 + size;
    const p = /\bMat\b/.test(src);
    const t = /\bMat_\s*<|\bMat[1-4][bswifd]\b/.test(src);
    plain += Number(p);
    typed += Number(t);
    both += Number(p && t);
  }
  console.log(name, files.length, plain + typed - both, plain, typed, both);
}
```
