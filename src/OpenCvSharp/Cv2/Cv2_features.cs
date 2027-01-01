using OpenCvSharp.Internal;
using OpenCvSharp.Internal.Util;
using OpenCvSharp.Internal.Vectors;
using OpenCvSharp.XFeatures2D;

// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming

namespace OpenCvSharp;

static partial class Cv2
{
    /// <summary>
    /// Detects corners using the FAST algorithm
    /// </summary>
    /// <param name="image">grayscale image where keypoints (corners) are detected.</param>
    /// <param name="threshold">threshold on difference between intensity of the central pixel 
    /// and pixels of a circle around this pixel.</param>
    /// <param name="nonmaxSupression">if true, non-maximum suppression is applied to 
    /// detected corners (keypoints).</param>
    /// <returns>keypoints detected on the image.</returns>
    public static KeyPoint[] FAST(InputArray image, int threshold, bool nonmaxSupression = true)
    {
        using var kp = new StdVector<KeyPoint>();
        NativeMethods.HandleException(
            NativeMethods.features_FAST1(image.Proxy, kp.CvPtr, threshold, nonmaxSupression ? 1 : 0));
        GC.KeepAlive(image.Source);
        return kp.ToArray();
    }

    /// <summary>
    /// Detects corners using the FAST algorithm
    /// </summary>
    /// <param name="image">grayscale image where keypoints (corners) are detected.</param>
    /// <param name="threshold">threshold on difference between intensity of the central pixel 
    /// and pixels of a circle around this pixel.</param>
    /// <param name="nonmaxSupression">if true, non-maximum suppression is applied to 
    /// detected corners (keypoints).</param>
    /// <param name="type">one of the three neighborhoods as defined in the paper</param>
    /// <returns>keypoints detected on the image.</returns>
    public static KeyPoint[] FAST(InputArray image, int threshold, bool nonmaxSupression, FASTType type)
    {
        using var kp = new StdVector<KeyPoint>();
        NativeMethods.HandleException(
            NativeMethods.features_FAST2(image.Proxy, kp.CvPtr, threshold, nonmaxSupression ? 1 : 0, (int)type));
        GC.KeepAlive(image.Source);
        return kp.ToArray();
    }

    /// <summary>
    /// Detects corners using the AGAST algorithm
    /// </summary>
    /// <param name="image">grayscale image where keypoints (corners) are detected.</param>
    /// <param name="threshold">threshold on difference between intensity of the central pixel 
    /// and pixels of a circle around this pixel.</param>
    /// <param name="nonmaxSuppression">if true, non-maximum suppression is applied to 
    /// detected corners (keypoints).</param>
    /// <param name="type">one of the four neighborhoods as defined in the paper</param>
    /// <returns>keypoints detected on the image.</returns>
    public static KeyPoint[] AGAST(InputArray image, int threshold, bool nonmaxSuppression, AgastFeatureDetector.DetectorType type)
    {
        using var vector = new StdVector<KeyPoint>();
        NativeMethods.HandleException(
            NativeMethods.xfeatures2d_AGAST(image.Proxy, vector.CvPtr, threshold, nonmaxSuppression ? 1 : 0, (int) type));
        GC.KeepAlive(image.Source);
        return vector.ToArray();
    }

    /// <summary>
    /// GMS (Grid-based Motion Statistics) feature matching strategy.
    /// </summary>
    /// <param name="size1">Input size of image1.</param>
    /// <param name="size2">Input size of image2.</param>
    /// <param name="keypoints1">Input keypoints of image1.</param>
    /// <param name="keypoints2">Input keypoints of image2.</param>
    /// <param name="matches1To2">Input 1-nearest neighbor matches.</param>
    /// <param name="withRotation">Take rotation transformation into account.</param>
    /// <param name="withScale">Take scale transformation into account.</param>
    /// <param name="thresholdFactor">The higher, the less matches.</param>
    /// <returns>Matches returned by the GMS matching strategy.</returns>
    public static DMatch[] MatchGMS(
        Size size1, Size size2,
        IEnumerable<KeyPoint> keypoints1, IEnumerable<KeyPoint> keypoints2,
        IEnumerable<DMatch> matches1To2,
        bool withRotation = false, bool withScale = false, double thresholdFactor = 6.0)
    {
        ArgumentNullException.ThrowIfNull(keypoints1);
        ArgumentNullException.ThrowIfNull(keypoints2);
        ArgumentNullException.ThrowIfNull(matches1To2);

        using var keypoints1Vec = new StdVector<KeyPoint>(keypoints1);
        using var keypoints2Vec = new StdVector<KeyPoint>(keypoints2);
        using var matches1To2Vec = new StdVector<DMatch>(matches1To2);
        using var matchesGMSVec = new StdVector<DMatch>();
        NativeMethods.HandleException(
            NativeMethods.xfeatures2d_matchGMS(
                size1, size2, keypoints1Vec.CvPtr, keypoints2Vec.CvPtr, matches1To2Vec.CvPtr, matchesGMSVec.CvPtr,
                withRotation ? 1 : 0, withScale ? 1 : 0, thresholdFactor));
        return matchesGMSVec.ToArray();
    }

    /// <summary>
    /// LOGOS (Local geometric support for high-outlier spatial verification) feature matching strategy.
    /// </summary>
    /// <param name="keypoints1">Input keypoints of image1.</param>
    /// <param name="keypoints2">Input keypoints of image2.</param>
    /// <param name="nn1">Index to the closest BoW centroid for each descriptors of image1.</param>
    /// <param name="nn2">Index to the closest BoW centroid for each descriptors of image2.</param>
    /// <returns>Matches returned by the LOGOS matching strategy.</returns>
    public static DMatch[] MatchLOGOS(
        IEnumerable<KeyPoint> keypoints1, IEnumerable<KeyPoint> keypoints2,
        IEnumerable<int> nn1, IEnumerable<int> nn2)
    {
        ArgumentNullException.ThrowIfNull(keypoints1);
        ArgumentNullException.ThrowIfNull(keypoints2);
        ArgumentNullException.ThrowIfNull(nn1);
        ArgumentNullException.ThrowIfNull(nn2);

        using var keypoints1Vec = new StdVector<KeyPoint>(keypoints1);
        using var keypoints2Vec = new StdVector<KeyPoint>(keypoints2);
        using var nn1Vec = new StdVector<int>(nn1);
        using var nn2Vec = new StdVector<int>(nn2);
        using var matches1To2Vec = new StdVector<DMatch>();
        NativeMethods.HandleException(
            NativeMethods.xfeatures2d_matchLOGOS(
                keypoints1Vec.CvPtr, keypoints2Vec.CvPtr, nn1Vec.CvPtr, nn2Vec.CvPtr, matches1To2Vec.CvPtr));
        return matches1To2Vec.ToArray();
    }

    /// <summary>
    /// Draw keypoints.
    /// </summary>
    /// <param name="image">Source image.</param>
    /// <param name="keypoints">Keypoints from the source image.</param>
    /// <param name="outImage">Output image. Its content depends on the flags value defining what is drawn in the output image. See possible flags bit values below.</param>
    /// <param name="color">Color of keypoints.</param>
    /// <param name="flags">Flags setting drawing features. Possible flags bit values are defined by DrawMatchesFlags.</param>
    public static void DrawKeypoints(
        InputArray image,
        IEnumerable<KeyPoint> keypoints, 
        InputOutputArray outImage,
        Scalar? color = null,
        DrawMatchesFlags flags = DrawMatchesFlags.Default)
    {
        ArgumentNullException.ThrowIfNull(keypoints);

        var keypointsArray = keypoints.CastOrToArray();
        var color0 = color.GetValueOrDefault(Scalar.All(-1));
        NativeMethods.HandleException(
            NativeMethods.features_drawKeypoints(image.Proxy, keypointsArray, keypointsArray.Length, outImage.Proxy, color0, (int)flags));

        GC.KeepAlive(image.Source);
        GC.KeepAlive(outImage.Source);
    }

    /// <summary>
    /// Draws the found matches of keypoints from two images.
    /// </summary>
    /// <param name="img1">First source image.</param>
    /// <param name="keypoints1">Keypoints from the first source image.</param>
    /// <param name="img2">Second source image.</param>
    /// <param name="keypoints2">Keypoints from the second source image.</param>
    /// <param name="matches1To2">Matches from the first image to the second one, which means that keypoints1[i]
    /// has a corresponding point in keypoints2[matches[i]] .</param>
    /// <param name="outImg">Output image. Its content depends on the flags value defining what is drawn in the
    /// output image. See possible flags bit values below.</param>
    /// <param name="matchColor">Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1),
    /// the color is generated randomly.</param>
    /// <param name="singlePointColor">Color of single keypoints (circles), which means that keypoints do not
    /// have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.</param>
    /// <param name="matchesMask">Mask determining which matches are drawn. If the mask is empty, all matches are drawn.</param>
    /// <param name="flags">Flags setting drawing features. Possible flags bit values are defined by DrawMatchesFlags.</param>
    public static void DrawMatches(
        Mat img1, 
        IEnumerable<KeyPoint> keypoints1,
        Mat img2,
        IEnumerable<KeyPoint> keypoints2,
        IEnumerable<DMatch> matches1To2,
        Mat outImg,
        Scalar? matchColor = null,
        Scalar? singlePointColor = null,
        IEnumerable<byte>? matchesMask = null,
        DrawMatchesFlags flags = DrawMatchesFlags.Default)
    {
        ArgumentNullException.ThrowIfNull(img1);
        ArgumentNullException.ThrowIfNull(img2);
        ArgumentNullException.ThrowIfNull(outImg);
        ArgumentNullException.ThrowIfNull(keypoints1);
        ArgumentNullException.ThrowIfNull(keypoints2);
        ArgumentNullException.ThrowIfNull(matches1To2);
        img1.ThrowIfDisposed();
        img2.ThrowIfDisposed();
        outImg.ThrowIfDisposed();

        var keypoints1Array = keypoints1.CastOrToArray();
        var keypoints2Array = keypoints2.CastOrToArray();
        var matches1To2Array = matches1To2.CastOrToArray();
        var matchColor0 = matchColor.GetValueOrDefault(Scalar.All(-1));
        var singlePointColor0 = singlePointColor.GetValueOrDefault(Scalar.All(-1));

        var matchesMaskArray = matchesMask?.CastOrToArray(); 
        var matchesMaskLength = matchesMaskArray?.Length ?? 0;

        NativeMethods.HandleException(
            NativeMethods.features_drawMatches_Output(
                img1.CvPtr, keypoints1Array, keypoints1Array.Length,
                img2.CvPtr, keypoints2Array, keypoints2Array.Length,
                matches1To2Array, matches1To2Array.Length, outImg.OutputProxy,
                matchColor0, singlePointColor0, matchesMaskArray, matchesMaskLength, (int) flags));

        GC.KeepAlive(img1);
        GC.KeepAlive(img2);
        GC.KeepAlive(outImg);
    }

    /// <summary>
    /// Draws the found matches of keypoints from two images.
    /// </summary>
    /// <param name="img1">First source image.</param>
    /// <param name="keypoints1">Keypoints from the first source image.</param>
    /// <param name="img2">Second source image.</param>
    /// <param name="keypoints2">Keypoints from the second source image.</param>
    /// <param name="matches1To2">Matches from the first image to the second one, which means that keypoints1[i]
    /// has a corresponding point in keypoints2[matches[i]] .</param>
    /// <param name="outImg">Output image. Its content depends on the flags value defining what is drawn in the
    /// output image. See possible flags bit values below.</param>
    /// <param name="matchColor">Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1),
    /// the color is generated randomly.</param>
    /// <param name="singlePointColor">Color of single keypoints (circles), which means that keypoints do not
    /// have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.</param>
    /// <param name="matchesMask">Mask determining which matches are drawn. If the mask is empty, all matches are drawn.</param>
    /// <param name="flags">Flags setting drawing features. Possible flags bit values are defined by DrawMatchesFlags.</param>
    /// <exception cref="ArgumentException">A row of <paramref name="matchesMask"/> differs in length from the matches row,
    /// or a match to be drawn has an index outside the keypoints.</exception>
    public static void DrawMatchesKnn(
        Mat img1, 
        IEnumerable<KeyPoint> keypoints1,
        Mat img2, 
        IEnumerable<KeyPoint> keypoints2,
        IEnumerable<IEnumerable<DMatch>> matches1To2,
        Mat outImg,
        Scalar? matchColor = null,
        Scalar? singlePointColor = null,
        IEnumerable<IEnumerable<byte>>? matchesMask = null,
        DrawMatchesFlags flags = DrawMatchesFlags.Default)
    {
        ArgumentNullException.ThrowIfNull(img1);
        ArgumentNullException.ThrowIfNull(img2);
        ArgumentNullException.ThrowIfNull(outImg);
        ArgumentNullException.ThrowIfNull(keypoints1);
        ArgumentNullException.ThrowIfNull(keypoints2);
        ArgumentNullException.ThrowIfNull(matches1To2);
        img1.ThrowIfDisposed();
        img2.ThrowIfDisposed();
        outImg.ThrowIfDisposed();

        var keypoints1Array = keypoints1.CastOrToArray();
        var keypoints2Array = keypoints2.CastOrToArray();
        var matches1To2Array = matches1To2.Select(m => m.ToArray()).ToArray();
        var matches1To2Size1 = matches1To2Array.Length;
        var matches1To2Size2 = matches1To2Array.Select(dm => dm.Length).ToArray();
        var matchColor0 = matchColor.GetValueOrDefault(Scalar.All(-1));
        var singlePointColor0 = singlePointColor.GetValueOrDefault(Scalar.All(-1));

        using var matches1To2Ptr = new ArrayAddress2<DMatch>(matches1To2Array);
        if (matchesMask is null)
        {
            ThrowIfMatchIndexOutOfRange(matches1To2Array, null, keypoints1Array.Length, keypoints2Array.Length);
            NativeMethods.HandleException(
                NativeMethods.features_drawMatchesKnn_Output(
                    img1.CvPtr, keypoints1Array, keypoints1Array.Length,
                    img2.CvPtr, keypoints2Array, keypoints2Array.Length,
                    matches1To2Ptr.GetPointer(), matches1To2Size1, matches1To2Size2,
                    outImg.OutputProxy, matchColor0, singlePointColor0,
                    null, 0, null, (int) flags));
        }
        else
        {
            var matchesMaskArray = matchesMask.Select(m => m.ToArray()).ToArray();
            var matchesMaskSize1 = matchesMaskArray.Length;
            var matchesMaskSize2 = matchesMaskArray.Select(dm => dm.Length).ToArray();
            // OpenCV rejects a different number of rows, but does not check the length of each row.
            if (matchesMaskSize1 == matches1To2Size1 && !matchesMaskSize2.SequenceEqual(matches1To2Size2))
                throw new ArgumentException("Each row of the mask must have the same length as the corresponding row of matches.", nameof(matchesMask));
            ThrowIfMatchIndexOutOfRange(matches1To2Array, matchesMaskArray, keypoints1Array.Length, keypoints2Array.Length);
            using var matchesMaskPtr = new ArrayAddress2<byte>(matchesMaskArray);
            NativeMethods.HandleException(
                NativeMethods.features_drawMatchesKnn_Output(
                    img1.CvPtr, keypoints1Array, keypoints1Array.Length,
                    img2.CvPtr, keypoints2Array, keypoints2Array.Length,
                    matches1To2Ptr.GetPointer(), matches1To2Size1, matches1To2Size2,
                    outImg.OutputProxy, matchColor0, singlePointColor0,
                    matchesMaskPtr.GetPointer(), matchesMaskSize1, matchesMaskSize2, (int) flags));
        }
        GC.KeepAlive(img1);
        GC.KeepAlive(img2);
        GC.KeepAlive(outImg);
    }

    // The KnnMatch overload of cv::drawMatches, unlike the DMatch one, does not range-check the indices of the matches it draws.
    private static void ThrowIfMatchIndexOutOfRange(DMatch[][] matches1To2, byte[][]? matchesMask, int keypoints1Length, int keypoints2Length)
    {
        // An empty mask draws every match. OpenCV rejects any other mask with a different number of rows.
        if (matchesMask is { Length: 0 })
            matchesMask = null;
        if (matchesMask is not null && matchesMask.Length != matches1To2.Length)
            return;

        for (var i = 0; i < matches1To2.Length; i++)
        {
            for (var j = 0; j < matches1To2[i].Length; j++)
            {
                if (matchesMask is not null && matchesMask[i][j] == 0)
                    continue;

                var match = matches1To2[i][j];
                if ((uint)match.QueryIdx >= (uint)keypoints1Length || (uint)match.TrainIdx >= (uint)keypoints2Length)
                    throw new ArgumentException($"The match at [{i}][{j}] has an index outside the keypoints.", nameof(matches1To2));
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="img1"></param>
    /// <param name="img2"></param>
    /// <param name="H1to2"></param>
    /// <param name="keypoints1"></param>
    /// <param name="keypoints2"></param>
    /// <param name="repeatability"></param>
    /// <param name="correspCount"></param>
    public static void EvaluateFeatureDetector(
        Mat img1, Mat img2, Mat H1to2,
        ref KeyPoint[] keypoints1, ref KeyPoint[] keypoints2,
        out float repeatability, out int correspCount)
    {
        ArgumentNullException.ThrowIfNull(img1);
        ArgumentNullException.ThrowIfNull(img2);
        ArgumentNullException.ThrowIfNull(H1to2);
        ArgumentNullException.ThrowIfNull(keypoints1);
        ArgumentNullException.ThrowIfNull(keypoints2);

        using var keypoints1Vec = new StdVector<KeyPoint>(keypoints1);
        using var keypoints2Vec = new StdVector<KeyPoint>(keypoints2);
        NativeMethods.HandleException(
            NativeMethods.features_evaluateFeatureDetector(
                img1.CvPtr, img2.CvPtr, H1to2.CvPtr,
                keypoints1Vec.CvPtr, keypoints2Vec.CvPtr,
                out repeatability, out correspCount));
        GC.KeepAlive(img1);
        GC.KeepAlive(img2);
        GC.KeepAlive(H1to2);
        keypoints1 = keypoints1Vec.ToArray();
        keypoints2 = keypoints2Vec.ToArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="matches1to2"></param>
    /// <param name="correctMatches1to2Mask"></param>
    /// <returns>recallPrecisionCurve</returns>
    public static Point2f[] ComputeRecallPrecisionCurve(
        DMatch[][] matches1to2, byte[][] correctMatches1to2Mask)
    {
        ArgumentNullException.ThrowIfNull(matches1to2);
        ArgumentNullException.ThrowIfNull(correctMatches1to2Mask);

        using var dm = new ArrayAddress2<DMatch>(matches1to2);
        using var cm = new ArrayAddress2<byte>(correctMatches1to2Mask);
        using var recall = new StdVector<Point2f>();
        NativeMethods.HandleException(
            NativeMethods.features_computeRecallPrecisionCurve(
                dm.GetPointer(), dm.GetDim1Length(), dm.GetDim2Lengths(),
                cm.GetPointer(), cm.GetDim1Length(), cm.GetDim2Lengths(),
                recall.CvPtr));
        return recall.ToArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="recallPrecisionCurve"></param>
    /// <param name="lPrecision"></param>
    /// <returns></returns>
    public static float GetRecall(
        IEnumerable<Point2f> recallPrecisionCurve, float lPrecision)
    {
        ArgumentNullException.ThrowIfNull(recallPrecisionCurve);

        var recallPrecisionCurveArray = recallPrecisionCurve.CastOrToArray();
        NativeMethods.HandleException( 
            NativeMethods.features_getRecall(
                recallPrecisionCurveArray, recallPrecisionCurveArray.Length, lPrecision, out var ret));
        return ret;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="recallPrecisionCurve"></param>
    /// <param name="lPrecision"></param>
    /// <returns></returns>
    public static int GetNearestPoint(
        IEnumerable<Point2f> recallPrecisionCurve, float lPrecision)
    {
        ArgumentNullException.ThrowIfNull(recallPrecisionCurve);

        var recallPrecisionCurveArray = recallPrecisionCurve.CastOrToArray();
        NativeMethods.HandleException(
            NativeMethods.features_getNearestPoint(
                recallPrecisionCurveArray, recallPrecisionCurveArray.Length, lPrecision, out var ret));
        return ret;
    }
}
