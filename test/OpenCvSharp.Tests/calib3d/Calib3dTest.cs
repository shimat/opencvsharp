using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Xunit;

// ReSharper disable UnusedVariable
// ReSharper disable RedundantArgumentDefaultValue
// ReSharper disable JoinDeclarationAndInitializer

namespace OpenCvSharp.Tests.Calib3D;

public class Calib3DTest(ITestOutputHelper output) : TestBase
{
    [Fact]
    public void Rodrigues()
    {
        const double angle = 45;
        var cos = Math.Cos(angle * Math.PI / 180);
        var sin = Math.Sin(angle * Math.PI / 180);
        var matrix = new double[3, 3]
        {
            {cos, -sin, 0},
            {sin, cos, 0},
            {0, 0, 1}
        };

        Cv2.Rodrigues(matrix, out var vector, out var jacobian);

        Assert.NotNull(vector);
        Assert.Equal(3, vector.Length);
        Assert.Equal(0, vector[0], 3);
        Assert.Equal(0, vector[1], 3);
        Assert.Equal(0.785, vector[2], 3);
        Assert.NotNull(jacobian);
        Assert.Equal(9, jacobian.GetLength(0));
        Assert.Equal(3, jacobian.GetLength(1));

        Cv2.Rodrigues(vector, out var matrix2, out var jacobian2);

        Assert.NotNull(matrix2);
        Assert.NotNull(jacobian2);
        Assert.Equal(3, matrix2.GetLength(0));
        Assert.Equal(3, matrix2.GetLength(1));
        for (var i = 0; i < matrix2.GetLength(0); i++)
        for (var j = 0; j < matrix2.GetLength(1); j++)
            Assert.Equal(matrix[i, j], matrix2[i, j], 3);
    }

    [Fact]
    public void CalibrateRobotWorldHandEye()
    {
        // Smoke test for the Span<double> output marshalling: the native side writes the 3x3 result
        // matrices into the pinned Span-backed double[,] buffers, so they must come back populated.
        var rWorld2Cam = new List<Mat>();
        var tWorld2Cam = new List<Mat>();
        var rBase2Gripper = new List<Mat>();
        var tBase2Gripper = new List<Mat>();
        try
        {
            for (var i = 1; i <= 4; i++)
            {
                rWorld2Cam.Add(RotationMat(0.1 * i, 0.2 * i, 0.3 * i));
                tWorld2Cam.Add(Vec3(i, i * 0.5, i * 0.25));
                rBase2Gripper.Add(RotationMat(0.3 * i, 0.1 * i, 0.2 * i));
                tBase2Gripper.Add(Vec3(i * 0.2, i, i * 0.3));
            }

            Cv2.CalibrateRobotWorldHandEye(
                rWorld2Cam, tWorld2Cam, rBase2Gripper, tBase2Gripper,
                out var rBase2World, out var tBase2World,
                out var rGripper2Cam, out var tGripper2Cam);

            Assert.Equal(3, rBase2World.GetLength(0));
            Assert.Equal(3, rBase2World.GetLength(1));
            Assert.Equal(3, rGripper2Cam.GetLength(0));
            Assert.Equal(3, rGripper2Cam.GetLength(1));
            Assert.Equal(3, tBase2World.Length);
            Assert.Equal(3, tGripper2Cam.Length);

            // Write-back through the Span actually happened (a rotation matrix is not all-zero).
            Assert.Contains(Flatten(rBase2World), v => v != 0.0);
            Assert.Contains(Flatten(rGripper2Cam), v => v != 0.0);
        }
        finally
        {
            foreach (var m in rWorld2Cam) m.Dispose();
            foreach (var m in tWorld2Cam) m.Dispose();
            foreach (var m in rBase2Gripper) m.Dispose();
            foreach (var m in tBase2Gripper) m.Dispose();
        }

        static Mat Vec3(double x, double y, double z) => Mat.FromArray(new[,] { { x }, { y }, { z } });

        static Mat RotationMat(double rx, double ry, double rz)
        {
            using var rvec = Vec3(rx, ry, rz);
            var rmat = new Mat();
            Cv2.Rodrigues(rvec, rmat);
            return rmat;
        }

        static IEnumerable<double> Flatten(double[,] a)
        {
            foreach (var v in a)
                yield return v;
        }
    }

    [Fact]
    public void CheckChessboard()
    {
        var patternSize = new Size(10, 7);

        using var image1 = LoadImage("calibration/00.jpg", ImreadModes.Grayscale);
        using var image2 = LoadImage("lenna.png", ImreadModes.Grayscale);
        Assert.True(Cv2.CheckChessboard(image1, patternSize));
        Assert.False(Cv2.CheckChessboard(image2, patternSize));
    }

    [Fact]
    public void FindChessboardCorners()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat();
        var found = Cv2.FindChessboardCorners(image, patternSize, corners);

        if (Debugger.IsAttached)
        {
            Cv2.DrawChessboardCorners(image, patternSize, corners, found);
            Window.ShowImages(image);
        }

        Assert.True(found);
        Assert.Equal(70, corners.Total());
        Assert.Equal(MatType.CV_32FC2, corners.Type());
    }

    [Fact]
    public void Find4QuadCornerSubpix()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg", ImreadModes.Grayscale);
        using var corners = new Mat();
        Assert.True(Cv2.FindChessboardCorners(image, patternSize, corners));

        var refined = Cv2.Find4QuadCornerSubpix(image, corners, new Size(5, 5));

        Assert.True(refined);
        Assert.Equal(70, corners.Total());
    }

    [Fact]
    public void FindChessboardCornersSB()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat();
        var found = Cv2.FindChessboardCornersSB(image, patternSize, corners);

        if (Debugger.IsAttached)
        {
            Cv2.DrawChessboardCorners(image, patternSize, corners, found);
            Window.ShowImages(image);
        }

        // TODO fail on appveyor
        //Assert.True(found);
        if (found)
        {
            Assert.Equal(70, corners.Total());
            Assert.Equal(MatType.CV_32FC2, corners.Type());
        }
        else
        {
            output.WriteLine(@"!!! [FindChessboardCornersSB] chessboard not found");
        }
    }

    [Fact]
    public void CalibrateCameraByArray()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat<Point2f>();
        Cv2.FindChessboardCorners(image, patternSize, corners);

        var objectPoints = Create3DChessboardCorners(patternSize, 1.0f);
        var imagePoints = corners.ToArray();
        var cameraMatrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
        var distCoeffs = new double[5];

        var rms = Cv2.CalibrateCamera([objectPoints], [imagePoints], image.Size(), cameraMatrix,
            distCoeffs, out var rotationVectors, out var translationVectors,
            CalibrationFlags.UseIntrinsicGuess | CalibrationFlags.FixK5);

        // OpenCV 5's camera calibration produces a slightly different RMS (~5.16) than OpenCV 4 (~6.16).
        Assert.Equal(5.16, rms, 2);
        Assert.Contains(distCoeffs, d => Math.Abs(d) > 1e-20);
    }

    [Fact]
    public void CalibrateCameraByMat()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat<Point2f>();
        Cv2.FindChessboardCorners(image, patternSize, corners);

        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();
        var imagePointsArray = corners.ToArray();

        using var objectPoints = Mat<Point3f>.FromArray(objectPointsArray);
        using var imagePoints = Mat<Point2f>.FromArray(imagePointsArray);
        using var cameraMatrix = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs = new Mat<double>();
        var rms = Cv2.CalibrateCamera([objectPoints], [imagePoints], image.Size(), cameraMatrix,
            distCoeffs, out var rotationVectors, out var translationVectors,
            CalibrationFlags.UseIntrinsicGuess | CalibrationFlags.FixK5);

        var distCoeffValues = distCoeffs.ToArray();
        // OpenCV 5's camera calibration produces a slightly different RMS (~5.16) than OpenCV 4 (~6.16).
        Assert.Equal(5.16, rms, 2);
        Assert.Contains(distCoeffValues, d => Math.Abs(d) > 1e-20);
    }

    // The "releasing object" method (calibrateCameraRO) needs multiple independent views to
    // usefully solve for per-point corrections, so this uses synthetic multi-view data
    // (projected from a known camera) rather than the single real calibration photo in the
    // fixture set, following the same Rodrigues/ProjectPoints-based synthesis as CalibrateHandEye.
    [Fact]
    public void CalibrateCameraRO()
    {
        var patternSize = new Size(10, 7);
        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();

        var trueCameraMatrix = new double[,]
        {
            { 800, 0, 320 },
            { 0, 800, 240 },
            { 0, 0, 1 }
        };
        var trueDistCoeffs = new double[] { 0, 0, 0, 0, 0 };

        var views = new (double[] rvec, double[] tvec)[]
        {
            (new double[] { 0.10, 0.05, 0.00 }, new double[] { 0.0, 0.0, 8.0 }),
            (new double[] { 0.15, -0.05, 0.05 }, new double[] { 0.5, 0.2, 8.5 }),
            (new double[] { -0.10, 0.10, -0.05 }, new double[] { -0.3, -0.2, 9.0 }),
        };

        var objectPoints = new List<Mat>();
        var imagePoints = new List<Mat>();
        try
        {
            foreach (var (rvec, tvec) in views)
            {
                Cv2.ProjectPoints(objectPointsArray, rvec, tvec, trueCameraMatrix, trueDistCoeffs, out var imagePointsArray, out _);
                objectPoints.Add(Mat<Point3f>.FromArray(objectPointsArray));
                imagePoints.Add(Mat<Point2f>.FromArray(imagePointsArray));
            }

            using var cameraMatrix = Mat.EyeMat(3, 3, MatType.CV_64FC1);
            using var distCoeffs = new Mat<double>();
            using var newObjPoints = new Mat();

            var iFixedPoint = patternSize.Width - 1;
            var rms = Cv2.CalibrateCameraRO(
                objectPoints, imagePoints, new Size(640, 480), iFixedPoint,
                cameraMatrix, distCoeffs, out var rvecs, out var tvecs, newObjPoints);

            Assert.False(double.IsNaN(rms));
            Assert.False(double.IsInfinity(rms));
            Assert.Equal(views.Length, rvecs.Length);
            Assert.Equal(views.Length, tvecs.Length);
            Assert.False(newObjPoints.Empty());
            Assert.Equal(objectPointsArray.Length, (int)newObjPoints.Total());
        }
        finally
        {
            foreach (var m in objectPoints) m.Dispose();
            foreach (var m in imagePoints) m.Dispose();
        }
    }

    [Fact]
    public void FishEyeCalibrate()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat<Point2f>();
        Cv2.FindChessboardCorners(image, patternSize, corners);

        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();
        var imagePointsArray = corners.ToArray();

        using var objectPoints = Mat<Point3f>.FromArray(objectPointsArray);
        using var imagePoints = Mat<Point2f>.FromArray(imagePointsArray);
        using var cameraMatrix = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs = new Mat<double>();
        var rms = Cv2.FishEye.Calibrate([objectPoints], [imagePoints], image.Size(), cameraMatrix,
            distCoeffs, out var rotationVectors, out var translationVectors);

        Assert.Contains(distCoeffs.ToArray(), d => Math.Abs(d) > 1e-20);
        using var rotation = Assert.Single(rotationVectors);
        using var translation = Assert.Single(translationVectors);
        AssertFishEyeReprojection(rms, objectPoints, imagePoints, cameraMatrix, distCoeffs, rotation, translation);
    }

    // Regression test for issue #2080-adjacent enum drift: FishEyeCalibrationFlags used to carry
    // stale OpenCV4 fisheye-only bit values instead of the OpenCV5 aliased CALIB_* values, so
    // FixK1..FixK4 silently set the wrong native bits. If the flags don't reach native correctly,
    // the corresponding distortion coefficients are optimized freely instead of being held at 0.
    [Fact]
    public void FishEyeCalibrateWithFixedDistortion()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat<Point2f>();
        Cv2.FindChessboardCorners(image, patternSize, corners);

        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();
        var imagePointsArray = corners.ToArray();

        using var objectPoints = Mat<Point3f>.FromArray(objectPointsArray);
        using var imagePoints = Mat<Point2f>.FromArray(imagePointsArray);
        using var cameraMatrix = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs = new Mat<double>();
        Cv2.FishEye.Calibrate([objectPoints], [imagePoints], image.Size(), cameraMatrix,
            distCoeffs, out _, out _,
            FishEyeCalibrationFlags.FixK1 | FishEyeCalibrationFlags.FixK2 |
            FishEyeCalibrationFlags.FixK3 | FishEyeCalibrationFlags.FixK4);

        var distCoeffValues = distCoeffs.ToArray();
        Assert.All(distCoeffValues, d => Assert.Equal(0.0, d, 10));
    }

    [Fact]
    public void FishEyeCalibrateWithNonContinuousPoints()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        using var corners = new Mat<Point2f>();
        Cv2.FindChessboardCorners(image, patternSize, corners);

        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();
        var imagePointsArray = corners.ToArray();

        // Build each per-view points Mat as column 0 of a wider (Nx2) Mat, so it is a
        // non-continuous view. Regression test for the toRow() workaround in
        // calib_fisheye_calibrate, which used to call reshape() on such a Mat directly
        // (reshape requires a continuous Mat).
        using var objectPointsWide = new Mat(objectPointsArray.Length, 2, MatType.CV_32FC3);
        using var imagePointsWide = new Mat(imagePointsArray.Length, 2, MatType.CV_32FC2);
        for (var i = 0; i < objectPointsArray.Length; i++)
        {
            objectPointsWide.Set(i, 0, objectPointsArray[i]);
            objectPointsWide.Set(i, 1, objectPointsArray[i]);
        }
        for (var i = 0; i < imagePointsArray.Length; i++)
        {
            imagePointsWide.Set(i, 0, imagePointsArray[i]);
            imagePointsWide.Set(i, 1, imagePointsArray[i]);
        }

        using var objectPoints = objectPointsWide.Col(0);
        using var imagePoints = imagePointsWide.Col(0);
        Assert.False(objectPoints.IsContinuous());
        Assert.False(imagePoints.IsContinuous());

        using var cameraMatrix = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs = new Mat<double>();

        var rms = Cv2.FishEye.Calibrate([objectPoints], [imagePoints], image.Size(), cameraMatrix,
            distCoeffs, out var rotationVectors, out var translationVectors);

        using var rotation = Assert.Single(rotationVectors);
        using var translation = Assert.Single(translationVectors);
        AssertFishEyeReprojection(rms, objectPoints, imagePoints, cameraMatrix, distCoeffs, rotation, translation);
    }

    private static void AssertFishEyeReprojection(
        double rms, Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rotation, Mat translation)
    {
        // This single-view fixture can converge to different solutions across builds.
        // Verify the reported RMS against the points projected by the fitted camera.
        using var contiguousObjectPoints = objectPoints.Clone();
        using var projected = new Mat();
        var alpha = cameraMatrix.At<double>(0, 1) / cameraMatrix.At<double>(0, 0);
        Cv2.FishEye.ProjectPoints(contiguousObjectPoints, projected, rotation, translation, cameraMatrix, distCoeffs, alpha);
        using var projectedColumn = projected.ReshapeChannels(2, imagePoints.Rows);
        var reprojectionRms = Cv2.Norm(imagePoints, projectedColumn, NormTypes.L2) / Math.Sqrt(imagePoints.Total());

        Assert.True(double.IsFinite(rms), $"rms = {rms}");
        Assert.Equal(reprojectionRms, rms, 3);
    }

    /// <summary>
    /// https://stackoverflow.com/questions/25244603/opencvs-projectpoints-function
    /// </summary>
    [Fact]
    [SuppressMessage("ReSharper", "RedundantTypeArgumentsOfMethod")]
    public void ProjectPoints()
    {
        var objectPointsArray = Generate3DPoints().ToArray();
        using var objectPoints = Mat.WrapPixelData(objectPointsArray.Length, 1, MatType.CV_64FC3, objectPointsArray);

        using var intrinsicMat = new Mat(3, 3, MatType.CV_64FC1);
        intrinsicMat.Set<double>(0, 0, 1.6415318549788924e+003);
        intrinsicMat.Set<double>(1, 0, 0);
        intrinsicMat.Set<double>(2, 0, 0);
        intrinsicMat.Set<double>(0, 1, 0);
        intrinsicMat.Set<double>(1, 1, 1.7067753507885654e+003);
        intrinsicMat.Set<double>(2, 1, 0);
        intrinsicMat.Set<double>(0, 2, 5.3262822453148601e+002);
        intrinsicMat.Set<double>(1, 2, 3.8095355839052968e+002);
        intrinsicMat.Set<double>(2, 2, 1);

        using var rVec = new Mat(3, 1, MatType.CV_64FC1);
        rVec.Set<double>(0, -3.9277902400761393e-002);
        rVec.Set<double>(1, 3.7803824407602084e-002);
        rVec.Set<double>(2, 2.6445674487856268e-002);

        using var tVec = new Mat(3, 1, MatType.CV_64FC1);
        tVec.Set<double>(0, 2.1158489381208221e+000);
        tVec.Set<double>(1, -7.6847683212704716e+000);
        tVec.Set<double>(2, 2.6169795190294256e+001);

        using var distCoeffs = new Mat(4, 1, MatType.CV_64FC1);
        distCoeffs.Set<double>(0, 0);
        distCoeffs.Set<double>(1, 0);
        distCoeffs.Set<double>(2, 0);
        distCoeffs.Set<double>(3, 0);

        // without jacobian
        using var imagePoints = new Mat();
        Cv2.ProjectPoints(objectPoints, rVec, tVec, intrinsicMat, distCoeffs, imagePoints);

        // with jacobian
        using var jacobian = new Mat();
        Cv2.ProjectPoints(objectPoints, rVec, tVec, intrinsicMat, distCoeffs, imagePoints, jacobian);
    }

    /// <summary>
    /// https://stackoverflow.com/questions/25244603/opencvs-projectpoints-function
    /// </summary>
    [Fact]
    [SuppressMessage("ReSharper", "RedundantTypeArgumentsOfMethod")]
    public void FishEyeProjectPoints()
    {
        var objectPointsArray = Generate3DPoints().ToArray();
        using var objectPoints = Mat.WrapPixelData(objectPointsArray.Length, 1, MatType.CV_64FC3, objectPointsArray);

        using var intrisicMat = new Mat(3, 3, MatType.CV_64FC1);
        intrisicMat.Set<double>(0, 0, 1.6415318549788924e+003);
        intrisicMat.Set<double>(1, 0, 0);
        intrisicMat.Set<double>(2, 0, 0);
        intrisicMat.Set<double>(0, 1, 0);
        intrisicMat.Set<double>(1, 1, 1.7067753507885654e+003);
        intrisicMat.Set<double>(2, 1, 0);
        intrisicMat.Set<double>(0, 2, 5.3262822453148601e+002);
        intrisicMat.Set<double>(1, 2, 3.8095355839052968e+002);
        intrisicMat.Set<double>(2, 2, 1);

        using var rVec = new Mat(3, 1, MatType.CV_64FC1);
        rVec.Set<double>(0, -3.9277902400761393e-002);
        rVec.Set<double>(1, 3.7803824407602084e-002);
        rVec.Set<double>(2, 2.6445674487856268e-002);

        using var tVec = new Mat(3, 1, MatType.CV_64FC1);
        tVec.Set<double>(0, 2.1158489381208221e+000);
        tVec.Set<double>(1, -7.6847683212704716e+000);
        tVec.Set<double>(2, 2.6169795190294256e+001);

        using var distCoeffs = new Mat(4, 1, MatType.CV_64FC1);
        distCoeffs.Set<double>(0, 0);
        distCoeffs.Set<double>(1, 0);
        distCoeffs.Set<double>(2, 0);
        distCoeffs.Set<double>(3, 0);

        // without jacobian
        using var imagePoints = new Mat();
        Cv2.FishEye.ProjectPoints(objectPoints, imagePoints, rVec, tVec, intrisicMat, distCoeffs, 0);

        // with jacobian
        using var jacobian = new Mat();
        Cv2.FishEye.ProjectPoints(objectPoints, imagePoints, rVec, tVec, intrisicMat, distCoeffs, 0, jacobian);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SolvePnPTestByArray(bool useExtrinsicGuess)
    {
        var rvec = new double[] { 3, 0, 0 };
        var tvec = new double[] { 0, 0, -10 };
        var cameraMatrix = new double[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };
        var dist = new double[] { 0, 0, 0, 0, 0 };

        var objPts = new[]
        {
            new Point3f(0,0,1),
            new Point3f(1,0,1),
            new Point3f(0,1,1),
            new Point3f(1,1,1),
            new Point3f(1,0,2),
            new Point3f(0,1,2)
        };

        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var imgPts, out var jacobian);

        Cv2.SolvePnP(objPts, imgPts, cameraMatrix, dist, ref rvec, ref tvec, useExtrinsicGuess: useExtrinsicGuess);
    }

    [Theory]
    [InlineData(SolvePnPMethod.P3P)]
    [InlineData(SolvePnPMethod.AP3P)]
    [InlineData(SolvePnPMethod.IPPE)]
    [InlineData(SolvePnPMethod.SQPNP)]
    public void SolvePnPTestByArrayMethods(SolvePnPMethod method)
    {
        var rvec = new double[] { 3, 0, 0 };
        var tvec = new double[] { 0, 0, 10 };
        var cameraMatrix = new double[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };
        var dist = new double[] { 0, 0, 0, 0, 0 };

        var objPts = new[]
        {
            new Point3f(0,0,1),
            new Point3f(1,0,1),
            new Point3f(0,1,1),
            new Point3f(1,1,1)
        };

        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var imgPts, out _);

        Cv2.SolvePnP(objPts, imgPts, cameraMatrix, dist, ref rvec, ref tvec, flags: method);

        // Verify the recovered pose actually reprojects onto imgPts (rather than just "didn't throw"):
        // a stale/misdirected enum value can silently dispatch to a different native solver that
        // still runs to completion without throwing, but produces a wrong pose.
        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var reprojected, out _);
        for (var i = 0; i < imgPts.Length; i++)
        {
            Assert.Equal(imgPts[i].X, reprojected[i].X, 3);
            Assert.Equal(imgPts[i].Y, reprojected[i].Y, 3);
        }
    }

    [Fact]
    public void SolvePnPTestByArrayIPPESquare()
    {
        var rvec = new double[] { 3, 0, 0 };
        var tvec = new double[] { 0, 0, 10 };
        var cameraMatrix = new double[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };
        var dist = new double[] { 0, 0, 0, 0, 0 };

        var objPts = new[]
        {
            new Point3f(-0.5f, 0.5f, 0),
            new Point3f(0.5f, 0.5f, 0),
            new Point3f(0.5f, -0.5f, 0),
            new Point3f(-0.5f, -0.5f, 0)
        };

        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var imgPts, out _);

        Cv2.SolvePnP(objPts, imgPts, cameraMatrix, dist, ref rvec, ref tvec, flags: SolvePnPMethod.IPPESquare);

        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var reprojected, out _);
        for (var i = 0; i < imgPts.Length; i++)
        {
            Assert.Equal(imgPts[i].X, reprojected[i].X, 3);
            Assert.Equal(imgPts[i].Y, reprojected[i].Y, 3);
        }
    }

    [Fact]
    public void SolvePnPTestByMat()
    {
        var rvec = new double[] { 0, 0, 0 };
        var tvec = new double[] { 0, 0, 0 };
        var cameraMatrix = new double[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };
        var dist = new double[] { 0, 0, 0, 0, 0 };

        var objPts = new[]
        {
            new Point3f(0,0,1),
            new Point3f(1,0,1),
            new Point3f(0,1,1),
            new Point3f(1,1,1),
            new Point3f(1,0,2),
            new Point3f(0,1,2)
        };

        Cv2.ProjectPoints(objPts, rvec, tvec, cameraMatrix, dist, out var imgPts, out var jacobian);

        using var objPtsMat = Mat.WrapPixelData(objPts.Length, 1, MatType.CV_32FC3, objPts);
        using var imgPtsMat = Mat.WrapPixelData(imgPts.Length, 1, MatType.CV_32FC2, imgPts);
        using var cameraMatrixMat = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distMat = Mat.ZerosMat(5, 0, MatType.CV_64FC1);
        using var rvecMat = new Mat();
        using var tvecMat = new Mat();
        Cv2.SolvePnP(objPtsMat, imgPtsMat, cameraMatrixMat, distMat, rvecMat, tvecMat);
    }

    [Fact]
    public void FindFundamentalMat()
    {
        // Use varied depths and positions instead of the numerically fragile rectangle fixture.
        var worldPoints = new[]
        {
            new Point3d(-1.2, -0.8, 3.0),
            new Point3d(-0.4, 0.3, 4.5),
            new Point3d(0.6, -0.5, 5.2),
            new Point3d(1.3, 0.7, 3.7),
            new Point3d(-0.9, 1.1, 6.0),
            new Point3d(0.2, -1.0, 4.0),
            new Point3d(1.5, 0.2, 5.5),
            new Point3d(-1.4, 0.5, 3.4),
            new Point3d(0.8, 1.2, 4.8),
            new Point3d(-0.2, -0.3, 6.5),
        };
        const double focalLength = 800;
        const double baseline = 0.25;
        var imgPt1 = new Point2d[worldPoints.Length];
        var imgPt2 = new Point2d[worldPoints.Length];
        for (var i = 0; i < worldPoints.Length; i++)
        {
            var point = worldPoints[i];
            imgPt1[i] = new Point2d(
                320 + focalLength * point.X / point.Z,
                240 + focalLength * point.Y / point.Z);
            imgPt2[i] = new Point2d(
                320 + focalLength * (point.X - baseline) / point.Z,
                240 + focalLength * point.Y / point.Z);
        }

        using var f = Cv2.FindFundamentalMat(imgPt1, imgPt2, FundamentalMatMethods.Point8);
        Assert.False(f.Empty());
        Assert.Equal(3, f.Rows);
        Assert.Equal(3, f.Cols);
        Assert.Equal(MatType.CV_64FC1, f.Type());

        for (var i = 0; i < imgPt1.Length; i++)
        {
            var p1 = imgPt1[i];
            var p2 = imgPt2[i];
            var a = f.Get<double>(0, 0) * p1.X + f.Get<double>(0, 1) * p1.Y + f.Get<double>(0, 2);
            var b = f.Get<double>(1, 0) * p1.X + f.Get<double>(1, 1) * p1.Y + f.Get<double>(1, 2);
            var c = f.Get<double>(2, 0) * p1.X + f.Get<double>(2, 1) * p1.Y + f.Get<double>(2, 2);
            var distance = Math.Abs(a * p2.X + b * p2.Y + c) / Math.Sqrt(a * a + b * b);
            Assert.True(double.IsFinite(distance));
            Assert.InRange(distance, 0, 1e-3);
        }
    }

    // https://github.com/shimat/opencvsharp/issues/1069
    [Fact]
    public void RecoverPose()
    {
        var essentialData = new double[,]
        {
            {1.503247056657373e-16, -7.074103796034695e-16, -7.781514175638166e-16},
            {6.720398606232961e-16, -6.189840821530359e-17, -0.7071067811865476},
            {7.781514175638166e-16, 0.7071067811865475, -2.033804841359975e-16}
        };
        using var essential = Mat.FromArray(essentialData);

        var p1Data = new[]
        {
            new Point2d(1017.0883, 848.23529),
            new Point2d(1637, 848.23529),
            new Point2d(1637, 1648.7059),
            new Point2d(1017.0883, 1648.7059),
            new Point2d(2282.2144, 772),
            new Point2d(3034.9644, 772),
            new Point2d(3034.9644, 1744),
            new Point2d(2282.2144, 1744)
        };
        var p2Data = new[]
        {
            new Point2d(414.88824, 848.23529),
            new Point2d(1034.8, 848.23529),
            new Point2d(1034.8, 1648.7059),
            new Point2d(414.88824, 1648.7059),
            new Point2d(1550.9714, 772),
            new Point2d(2303.7214, 772),
            new Point2d(2303.7214, 1744),
            new Point2d(1550.9714, 1744)
        };
        using var p1 = Mat.FromArray(p1Data);
        using var p2 = Mat.FromArray(p2Data);

        var kData = new double[,]
        {
            {3011, 0, 1637},
            {0, 3024, 1204},
            {0, 0, 1}
        };
        using var k = Mat.FromArray(kData);

        using var r = new Mat();
        using var t = new Mat();
        Cv2.RecoverPose(essential, p1, p2, k, r, t);

        Assert.False(r.Empty());
        Assert.False(t.Empty());
    }

    // https://github.com/shimat/opencvsharp/issues/1410
    [Fact]
    public void RecoverPoseWithTriangulatedPoints()
    {
        var points1 = new[,]
        {
            { 0.38813609924847137, 0.02447841812986895 },
            { 0.08423523188782245, 0.10197624851964165 },
            { 0.29981091670244864, 0.10563331155486635 },
            { 0.2692439454334949, 0.11443490334674666 },
            { -0.041948288655290975, -0.05514874152548128 },
            { 0.03992329933832534, 0.007632737039647461 },
            { 0.050901003100829574, 0.05711866453816542 },
            { -0.03948646783477256, 0.025999204793101333 },
            { -0.06209751680095625, 0.04221654108790821 },
            { -0.016555534818875183, 0.06435009173308306 },
            { -0.16903822109902406, -0.07257834381179194 },
            { 0.41642570198356116, 0.12256932045317968 },
            { 0.39861580051504203, 0.16142837173027308 },
            { 0.04655404967444799, -0.010591253965935497 },
            { 0.03556041780480632, -0.006437507577777012 },
            { 0.41248124653016055, 0.02397771978349527 },
            { 0.3801891632514438, 0.026561067331762406 },
            { 0.42808861337304654, 0.029163367387340686 },
            { 0.4318539553218957, 0.03833957070243556 },
            { 0.44248180108275476, 0.04785089487375638 },
            { 0.4262027536470637, 0.050711978734889696 },
            { 0.0874961830532552, 0.1031790076314136 },
            { 0.2700899364672753, 0.11163060447412339 },
            { 0.3582427322108526, 0.11545310747602498 },
            { 0.041542631217902054, -0.02727039291563037 },
            { 0.4303139947145481, 0.03949740376628924 },
            { 0.06001969886286597, 0.046760602502455145 },
            { -0.03946697379884526, 0.021581967008446938 },
            { -0.1642986257578312, -0.06865176910206553 },
            { 0.03938910580334193, -0.07728559157122807 },
            { 0.06254455304488589, -0.03771698379780937 },
            { -0.07909181296840861, -0.03482664261191252 },
            { -0.08020047248432952, -0.04234032884282042 },
        };
        var points2 = new[,]
        {
            { -0.2789943914026892, 0.30720648107100057 },
            { -0.03211411217735307, 0.0552583557497171 },
            { -0.29157998452774253, 0.1485318201443865 },
            { -0.2702940577548254, 0.12072539127028371 },
            { 0.2477206015038991, 0.2415913262853919 },
            { 0.06618681525128994, 0.17127756148205156 },
            { 0.042038487143667536, 0.10712379560384284 },
            { 0.17024542526228917, 0.09981948720558462 },
            { 0.19885502624141976, 0.06308992557874996 },
            { 0.12763100053213033, 0.058938319107061155 },
            { 0.46339803911837213, 0.1987904682083972 },
            { -0.433620692570429, 0.16921885039668041 },
            { -0.46932283702262495, 0.10055432703225901 },
            { 0.07157221583536884, 0.2046623745409314 },
            { 0.08044325517579885, 0.1909797723911897 },
            { -0.30160697877887155, 0.31671400091223556 },
            { -0.2720897728043967, 0.30219843720518874 },
            { -0.3233379323990584, 0.31416448403147024 },
            { -0.3395905678403646, 0.3015414353998168 },
            { -0.36075032186748296, 0.291377190103051 },
            { -0.34930563708219925, 0.2816288831915651 },
            { -0.03776495756263569, 0.054842338028296626 },
            { -0.26713013306303746, 0.1259610178894828 },
            { -0.366032826498244, 0.15698442478244704 },
            { 0.09215684671120347, 0.2314028881588346 },
            { -0.3382650691409414, 0.2996505624675723 },
            { 0.032134959390848615, 0.12605425231232353 },
            { 0.17160473809736793, 0.10638491555956729 },
            { 0.45231703093455844, 0.19440993018522748 },
            { 0.14987665442569326, 0.319307869795434 },
            { 0.06438724162613875, 0.256554254526816 },
            { 0.268219830870227, 0.17746488412848505 },
            { 0.27588351860241883, 0.19031175105448103 },
        };

        using var points1m = Mat<double>.FromArray(points1);
        using var points2m = Mat<double>.FromArray(points2);
        using var K = Mat.EyeMat(3, 3, MatType.CV_64F);
        using var inliers = new Mat();
        using var E = Cv2.FindEssentialMat(points1m, points2m, K, EssentialMatMethod.LMedS, 0.99, 1.0, inliers);

        using var R = new Mat();
        using var t = new Mat();
        using var triangulatedPoints = new Mat();
        int numInliers = Cv2.RecoverPose(E, points1m, points2m, K, R, t, 50.0, inliers, triangulatedPoints);

        Assert.True(numInliers > 0);
        Assert.False(R.Empty());
        Assert.False(t.Empty());
        Assert.False(triangulatedPoints.Empty());
    }

    [Fact]
    public void FindHomographyValidatesTheTypedMaskBeforeReturningTheMatrix()
    {
        using var points = Mat.FromArray(new Point2f[]
        {
            new(0, 0), new(1, 0), new(0, 1), new(1, 1)
        });
        using var wrongMask = new Mat<Vec3b>(1, 1, Scalar.All(42));
        Assert.Throws<OpenCVException>(() =>
        {
            using var result = Cv2.FindHomography(points, points, mask: wrongMask);
        });
        Assert.Equal(MatType.CV_8UC3, wrongMask.Type());
        Assert.Equal(new Size(1, 1), wrongMask.Size());

        using var mask = new Mat<byte>();
        using var homography = Cv2.FindHomography(points, points, mask: mask);
        Assert.Equal(new Size(3, 3), homography.Size());
        Assert.Equal(4L, mask.Total());
    }

    [Fact]
    public void FindHomography()
    {
        var points1 = new Point2f[]
        {
            new(10, 20),
            new(20, 30),
            new(30, 40),
            new(40, 50),
            new(50, 60),
        };
        var points2 = new Point2f[]
        {
            new(11, 22),
            new(22, 33),
            new(33, 44),
            new(44, 55),
            new(55, 66),
        };

        using var m1 = Mat.FromArray(points1);
        using var m2 = Mat.FromArray(points2);

        using var dst = Cv2.FindHomography(m1, m2);

        Assert.False(dst.Empty());
        Assert.Equal(3, dst.Rows);
        Assert.Equal(3, dst.Cols);
        Assert.True(dst.GetArray(out double[] dstArray));
        Assert.Equal(9, dstArray.Length);
        Assert.All(dstArray, d =>
        {
            Assert.False(double.IsNaN(d));
            Assert.False(double.IsInfinity(d));
        });
    }

    [Fact]
    public void FindHomographyUsac()
    {
        var points1 = Enumerable.Range(1, 5).Select(i => new Point2f(i * 10, i * 20)).ToArray();
        var points2 = points1.Select(p => new Point2f(p.X + p.X / 10, p.Y + p.Y / 10)).ToArray();

        using var m1 = Mat.FromArray(points1);
        using var m2 = Mat.FromArray(points2);
        using var mask = new Mat();
        var usacParams = new UsacParams();

        using var dst = Cv2.FindHomography(m1, m2, mask, usacParams);

        // TODO
        /*
        Assert.False(dst.Empty());
        Assert.Equal(3, dst.Rows);
        Assert.Equal(3, dst.Cols);
        Assert.True(dst.GetArray(out double[] dstArray));
        Assert.Equal(9, dstArray.Length);
        Assert.All(dstArray, d =>
        {
            Assert.False(double.IsNaN(d));
            Assert.False(double.IsInfinity(d));
        });*/
    }

    [Fact]
    public void StereoCalibrateByMat()
    {
        var patternSize = new Size(10, 7);

        using var image = LoadImage("calibration/00.jpg");
        Cv2.FindChessboardCorners(image, patternSize, out var cornerPoints);

        var objectPointsArray = Create3DChessboardCorners(patternSize, 1.0f).ToArray();

        using var objectPoints = Mat<Point3f>.FromArray(objectPointsArray);
        using var imagePoints = Mat<Point2f>.FromArray(cornerPoints);
        using var cameraMatrix1 = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs1 = new Mat<double>();
        using var cameraMatrix2 = Mat.EyeMat(3, 3, MatType.CV_64FC1);
        using var distCoeffs2 = new Mat<double>();
        using var R = new Mat();
        using var T = new Mat();
        using var E = new Mat();
        using var F = new Mat();

        var rms = Cv2.StereoCalibrate(
            new[] { objectPoints }, new[] { imagePoints }, new[] { imagePoints },
            cameraMatrix1, distCoeffs1,
            cameraMatrix2, distCoeffs2,
            image.Size(), R, T, E, F,
            CalibrationFlags.UseIntrinsicGuess);

        Assert.False(double.IsNaN(rms));
        Assert.False(double.IsInfinity(rms));
    }

    [Fact]
    public void CalibrateHandEye()
    {
        var rGripper2Base = new List<Mat>();
        var tGripper2Base = new List<Mat>();
        var rTarget2Cam = new List<Mat>();
        var tTarget2Cam = new List<Mat>();
        try
        {
            for (var i = 1; i <= 4; i++)
            {
                rGripper2Base.Add(RotationMat(0.1 * i, 0.2 * i, 0.3 * i));
                tGripper2Base.Add(Vec3(i, i * 0.5, i * 0.25));
                rTarget2Cam.Add(RotationMat(0.3 * i, 0.1 * i, 0.2 * i));
                tTarget2Cam.Add(Vec3(i * 0.2, i, i * 0.3));
            }

            using var rCam2Gripper = new Mat();
            using var tCam2Gripper = new Mat();
            Cv2.CalibrateHandEye(
                rGripper2Base, tGripper2Base, rTarget2Cam, tTarget2Cam,
                rCam2Gripper, tCam2Gripper);

            Assert.Equal(3, rCam2Gripper.Rows);
            Assert.Equal(3, rCam2Gripper.Cols);
            Assert.Equal(3, (int) tCam2Gripper.Total());
        }
        finally
        {
            foreach (var m in rGripper2Base) m.Dispose();
            foreach (var m in tGripper2Base) m.Dispose();
            foreach (var m in rTarget2Cam) m.Dispose();
            foreach (var m in tTarget2Cam) m.Dispose();
        }

        static Mat Vec3(double x, double y, double z) => Mat.FromArray(new[,] { { x }, { y }, { z } });

        static Mat RotationMat(double rx, double ry, double rz)
        {
            using var rvec = Vec3(rx, ry, rz);
            var rmat = new Mat();
            Cv2.Rodrigues(rvec, rmat);
            return rmat;
        }
    }

    [Fact]
    public void FindCirclesGrid()
    {
        // Smoke test for the ArrayProxy wiring: lenna.png has no circle grid, so detection
        // is expected to fail, but the P/Invoke call must complete without throwing.
        using var image = LoadImage("lenna.png", ImreadModes.Grayscale);
        using var centers = new Mat();
        var found = Cv2.FindCirclesGrid(image, new Size(4, 3), centers);
        Assert.False(found);
    }

    private static IEnumerable<Point3f> Create3DChessboardCorners(Size boardSize, float squareSize)
    {
        for (var y = 0; y < boardSize.Height; y++)
        {
            for (var x = 0; x < boardSize.Width; x++)
            {
                yield return new Point3f(x * squareSize, y * squareSize, 0);
            }
        }
    }

    private static IEnumerable<Point3d> Generate3DPoints()
    {
        double x, y, z;

        x = .5; y = .5; z = -.5;
        yield return new Point3d(x, y, z);

        x = .5; y = .5; z = .5;
        yield return new Point3d(x, y, z);

        x = -.5; y = .5; z = .5;
        yield return new Point3d(x, y, z);

        x = -.5; y = .5; z = -.5;
        yield return new Point3d(x, y, z);

        x = .5; y = -.5; z = -.5;
        yield return new Point3d(x, y, z);

        x = -.5; y = -.5; z = -.5;
        yield return new Point3d(x, y, z);

        x = -.5; y = -.5; z = .5;
        yield return new Point3d(x, y, z);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InitCameraMatrix2DRecoversFocalLengths(bool useMats)
    {
        const double fx = 800, fy = 700;
        var imageSize = new Size(640, 480);
        var cx = (imageSize.Width - 1) * 0.5;
        var cy = (imageSize.Height - 1) * 0.5;
        var board = (from y in Enumerable.Range(0, 5)
                     from x in Enumerable.Range(0, 6)
                     select new Point3f(x - 2.5f, y - 2f, 0)).ToArray();
        var views = new[] { (Rx: 0.4, Ry: 0.2), (Rx: -0.3, Ry: 0.5), (Rx: 0.2, Ry: -0.45) }
            .Select(pose => board.Select(p =>
            {
                // Rotate about x, then y, then move the board 12 units in front of the camera.
                var y1 = Math.Cos(pose.Rx) * p.Y;
                var z1 = Math.Sin(pose.Rx) * p.Y;
                var x2 = Math.Cos(pose.Ry) * p.X + Math.Sin(pose.Ry) * z1;
                var z2 = -Math.Sin(pose.Ry) * p.X + Math.Cos(pose.Ry) * z1 + 12;
                return new Point2f((float)(fx * x2 / z2 + cx), (float)(fy * y1 / z2 + cy));
            }).ToArray())
            .ToArray();

        Mat cameraMatrix;
        if (useMats)
        {
            Mat[] objectMats = views.Select(Mat (_) => Mat.FromArray(board)).ToArray();
            Mat[] imageMats = views.Select(Mat (v) => Mat.FromArray(v)).ToArray();
            try
            {
                cameraMatrix = Cv2.InitCameraMatrix2D(objectMats, imageMats, imageSize, aspectRatio: 0);
                GC.KeepAlive(objectMats);
                GC.KeepAlive(imageMats);
            }
            finally
            {
                foreach (var mat in objectMats.Concat(imageMats))
                    mat.Dispose();
            }
        }
        else
        {
            cameraMatrix = Cv2.InitCameraMatrix2D(views.Select(_ => board), views, imageSize, aspectRatio: 0);
        }

        using (cameraMatrix)
        {
            Assert.Equal(new Size(3, 3), cameraMatrix.Size());
            Assert.Equal(fx, cameraMatrix.At<double>(0, 0), 0.1);
            Assert.Equal(fy, cameraMatrix.At<double>(1, 1), 0.1);
            Assert.Equal(cx, cameraMatrix.At<double>(0, 2), 1e-9);
            Assert.Equal(cy, cameraMatrix.At<double>(1, 2), 1e-9);
            Assert.Equal(1, cameraMatrix.At<double>(2, 2), 1e-9);
        }
    }

    [Fact]
    public void EstimateChessboardSharpnessReflectsBlur()
    {
        const int square = 40, margin = 40, black = 30, white = 220;
        var patternSize = new Size(5, 4);
        using var sharp = new Mat(
            (patternSize.Height + 1) * square + 2 * margin,
            (patternSize.Width + 1) * square + 2 * margin,
            MatType.CV_8UC1, Scalar.All(white));
        for (var row = 0; row <= patternSize.Height; row++)
        {
            for (var col = 0; col <= patternSize.Width; col++)
            {
                if ((row + col) % 2 == 0)
                {
                    Cv2.Rectangle(sharp,
                        new Rect(margin + col * square, margin + row * square, square, square),
                        Scalar.All(black), -1);
                }
            }
        }
        using var blurred = new Mat();
        Cv2.GaussianBlur(sharp, blurred, new Size(0, 0), 2);
        var corners = (from row in Enumerable.Range(1, patternSize.Height)
                       from col in Enumerable.Range(1, patternSize.Width)
                       select new Point2f(margin + col * square - 0.5f, margin + row * square - 0.5f)).ToArray();
        using var cornersMat = Mat.FromArray(corners);

        var sharpResult = Cv2.EstimateChessboardSharpness(sharp, patternSize, cornersMat);
        var blurredResult = Cv2.EstimateChessboardSharpness(blurred, patternSize, cornersMat);

        // (average 10%-90% edge rise distance in pixels, average dark level, average bright level)
        Assert.InRange(sharpResult.Val0, 0, 2);
        Assert.Equal(black, sharpResult.Val1, 5.0);
        Assert.Equal(white, sharpResult.Val2, 5.0);
        // For a Gaussian-blurred step the 10%-90% rise distance is 2.563 * sigma.
        Assert.Equal(2.563 * 2, blurredResult.Val0, 1.0);
    }
}
