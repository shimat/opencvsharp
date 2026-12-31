using Xunit;

namespace OpenCvSharp.Tests.Video;

public class KalmanTest : TestBase
{
    [Fact]
    public void ConcurrentReplacementKeepsAcquiredHeadersValid()
    {
        using var filter = new KalmanFilter(2, 1);
        using var small = new Mat(2, 1, MatType.CV_32FC1, Scalar.All(2));
        using var large = new Mat(3, 1, MatType.CV_32FC1, Scalar.All(3));
        filter.StatePost = small;
        Parallel.Invoke(
            () =>
            {
                for (var i = 0; i < 500; i++)
                    filter.StatePost = i % 2 == 0 ? large : small;
            },
            () =>
            {
                for (var i = 0; i < 500; i++)
                {
                    using var state = filter.StatePost;
                    Assert.InRange(state.Rows, 2, 3);
                    Assert.Equal((float)state.Rows, state.At<float>(state.Rows - 1, 0));
                }
            });
    }

    [Fact]
    public void AcquiredHeaderSurvivesFilterDisposal()
    {
        using var filter = new KalmanFilter(2, 1);
        using var state = filter.StatePost;
        filter.Dispose();
        Assert.Throws<ObjectDisposedException>(() => filter.StatePost);
        Assert.Equal(0f, state.At<float>(1, 0));
    }

    [Fact]
    public void StateHeadersSharePixelsButCanBeResizedRecreatedAndReleasedIndependently()
    {
        using var filter = new KalmanFilter(2, 1);
        using var state = filter.StatePost;
        using var other = filter.StatePost;
        Assert.NotEqual(state.CvPtr, other.CvPtr);
        Assert.Equal(state.Data, other.Data);
        state.At<float>(0, 0) = 42;
        state.Resize(1);
        Assert.Equal(2, other.Rows);
        state.Create(3, 4, MatType.CV_8UC1);
        Assert.Equal(MatType.CV_32FC1, other.Type());
        other.Release();
        using var current = filter.StatePost;
        Assert.Equal(new Size(1, 2), current.Size());
        Assert.Equal(42f, current.At<float>(0, 0));
        using var prediction = filter.Predict();
        Assert.Equal(42f, prediction.At<float>(0, 0));
    }

    [Fact]
    public void AssigningAFieldReplacesStorageWithoutInvalidatingEarlierHeaders()
    {
        using var filter = new KalmanFilter();
        using var original = new Mat(2, 1, MatType.CV_32FC1, Scalar.All(7));
        filter.StatePost = original;
        using var previous = filter.StatePost;
        using var replacement = new Mat(3, 1, MatType.CV_32FC1, Scalar.All(9));
        filter.StatePost = replacement;
        using var current = filter.StatePost;
        Assert.Equal(3, current.Rows);
        Assert.Equal(9f, current.At<float>(2, 0));
        Assert.Equal(2, previous.Rows);
        Assert.Equal(7f, previous.At<float>(1, 0));
    }

    [Fact]
    public void StatePre()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.StatePre;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.StatePre = mat;
        IsDataEqual(mat, kalman.StatePre);
    }

    [Fact]
    public void StatePost()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.StatePost;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.StatePost = mat;
        IsDataEqual(mat, kalman.StatePost);
    }

    [Fact]
    public void TransitionMatrix()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.TransitionMatrix;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.TransitionMatrix = mat;
        IsDataEqual(mat, kalman.TransitionMatrix);
    }

    [Fact]
    public void ControlMatrix()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.ControlMatrix;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.ControlMatrix = mat;
        IsDataEqual(mat, kalman.ControlMatrix);
    }

    [Fact]
    public void MeasurementMatrix()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.MeasurementMatrix;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.MeasurementMatrix = mat;
        IsDataEqual(mat, kalman.MeasurementMatrix);
    }

    [Fact]
    public void ProcessNoiseCov()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.ProcessNoiseCov;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.ProcessNoiseCov = mat;
        IsDataEqual(mat, kalman.ProcessNoiseCov);
    }

    [Fact]
    public void MeasurementNoiseCov()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.MeasurementNoiseCov;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.MeasurementNoiseCov = mat;
        IsDataEqual(mat, kalman.MeasurementNoiseCov);
    }

    [Fact]
    public void ErrorCovPre()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.ErrorCovPre;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.ErrorCovPre = mat;
        IsDataEqual(mat, kalman.ErrorCovPre);
    }

    [Fact]
    public void Gain()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.Gain;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.Gain = mat;
        IsDataEqual(mat, kalman.Gain);
    }

    [Fact]
    public void ErrorCovPost()
    {
        using var kalman = new KalmanFilter();
        using var propValue = kalman.ErrorCovPost;
        Assert.NotNull(propValue);
        Assert.True(propValue.Empty());

        using var mat = Mat.WrapPixelData(2, 2, MatType.CV_8U, new byte[,]
        {
            { 1, 1 },
            { 0, 1 }
        });
        kalman.ErrorCovPost = mat;
        IsDataEqual(mat, kalman.ErrorCovPost);
    }

    [Fact]
    public void PredictWithoutControl()
    {
        using var kalman = new KalmanFilter();
        kalman.Init(2, 1);

        using var predicted = kalman.Predict();

        Assert.NotNull(predicted);
        Assert.False(predicted.Empty());
    }

    [Fact]
    public void PredictWithControl()
    {
        using var kalman = new KalmanFilter();
        kalman.Init(2, 1, controlParams: 1);

        using var control = Mat.WrapPixelData(1, 1, MatType.CV_32F, ControlData);
        using var predicted = kalman.Predict(control);

        Assert.NotNull(predicted);
        Assert.False(predicted.Empty());
    }

    private static readonly float[] ControlData = [1.0f];

    private static void IsDataEqual(Mat lhs, Mat rhs)
    {
        Assert.Equal(lhs.Size(), rhs.Size());
        Assert.Equal(lhs.Type(), rhs.Type());
        Assert.Equal(Cv2.Sum(lhs), Cv2.Sum(rhs));

        using Mat diff = lhs - rhs;
        Assert.Equal(Scalar.Black, Cv2.Sum(diff));
    }

    [Fact]
    public void DisposeTwice()
    {
        var filter = new KalmanFilter(2, 1);
        filter.Dispose();
        filter.Dispose();
        Assert.True(filter.IsDisposed);
    }

    [Fact]
    public void UseAfterDisposeThrows()
    {
        var filter = new KalmanFilter(2, 1);
        filter.Dispose();

        using var mat = new Mat(1, 1, MatType.CV_32FC1, Scalar.All(1));
        Assert.Throws<ObjectDisposedException>(() => filter.Init(2, 1));
        Assert.Throws<ObjectDisposedException>(() => filter.Predict());
        Assert.Throws<ObjectDisposedException>(() => filter.Correct(mat));
        Assert.Throws<ObjectDisposedException>(() => filter.StatePost = mat);
    }

}
