using OpenCvSharp.Internal;

namespace OpenCvSharp;

/// <summary>
/// Kalman filter.
/// The class implements standard Kalman filter \url{http://en.wikipedia.org/wiki/Kalman_filter}.
/// However, you can modify KalmanFilter::transitionMatrix, KalmanFilter::controlMatrix and
/// KalmanFilter::measurementMatrix to get the extended Kalman filter functionality.
/// </summary>
/// <remarks>
/// Matrix getters return independent headers sharing the current pixels. Replacing or releasing
/// a returned header leaves the filter's header intact. Use the setter to replace a field.
/// Operations on one filter are serialized. Synchronize access to shared pixels separately.
/// </remarks>
public class KalmanFilter : CvObject
{
    // A field pointer is borrowed until its header has been copied. Hold the same lock
    // across both native calls and every operation that can replace or delete the field.
    private readonly object syncRoot = new();

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        lock (syncRoot)
            base.Dispose(disposing);
    }

    #region Init & Disposal

    /// <summary>
    /// the default constructor
    /// </summary>
    public KalmanFilter()
    {
        NativeMethods.HandleException(
            NativeMethods.video_KalmanFilter_new1(out var p));
        SetSafeHandle(new OpenCvPtrSafeHandle(p, ownsHandle: false, releaseAction: null));
    }

    /// <summary>
    /// the full constructor taking the dimensionality of the state, of the measurement and of the control vector
    /// </summary>
    /// <param name="dynamParams"></param>
    /// <param name="measureParams"></param>
    /// <param name="controlParams"></param>
    /// <param name="type"></param>
    public KalmanFilter(int dynamParams, int measureParams, int controlParams = 0, int type = MatType.CV_32F)
    {
        NativeMethods.HandleException(
            NativeMethods.video_KalmanFilter_new2(
                dynamParams, measureParams, controlParams, type, out var p));
        SetSafeHandle(new OpenCvPtrSafeHandle(p, ownsHandle: false, releaseAction: null));
    }

    /// <summary>
    /// Releases unmanaged resources
    /// </summary>
    protected override void DisposeUnmanaged()
    {
        NativeMethods.HandleException(
            NativeMethods.video_KalmanFilter_delete(CvPtr));
        base.DisposeUnmanaged();
    }

    #endregion

    #region Properties

    private delegate ExceptionStatus MatrixField(OpenCvSafeHandle filter, out IntPtr field);

    private Mat GetMatrix(MatrixField accessor)
    {
        lock (syncRoot)
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(accessor(Handle, out var field));
            var result = Mat.FromBorrowedHeader(field);
            GC.KeepAlive(this);
            return result;
        }
    }

    private void SetMatrix(MatrixField accessor, Mat value)
    {
        lock (syncRoot)
        {
            ArgumentNullException.ThrowIfNull(value);
            value.ThrowIfDisposed();
            ThrowIfDisposed();
            NativeMethods.HandleException(accessor(Handle, out var field));
            // Copy directly into the filter, including when the field has no allocation yet.
            using var destination = new Mat(field, ownsHandle: false, owner: this);
            value.CopyTo(destination);
        }
    }

    /// <summary>
    /// predicted state (x'(k)): x(k)=A*x(k-1)+B*u(k)
    /// </summary>
    public Mat StatePre
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_statePre);
        set => SetMatrix(NativeMethods.video_KalmanFilter_statePre, value);
    }

    /// <summary>
    /// corrected state (x(k)): x(k)=x'(k)+K(k)*(z(k)-H*x'(k))
    /// </summary>
    public Mat StatePost
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_statePost);
        set => SetMatrix(NativeMethods.video_KalmanFilter_statePost, value);
    }

    /// <summary>
    /// state transition matrix (A)
    /// </summary>
    public Mat TransitionMatrix
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_transitionMatrix);
        set => SetMatrix(NativeMethods.video_KalmanFilter_transitionMatrix, value);
    }

    /// <summary>
    /// control matrix (B) (not used if there is no control)
    /// </summary>
    public Mat ControlMatrix
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_controlMatrix);
        set => SetMatrix(NativeMethods.video_KalmanFilter_controlMatrix, value);
    }

    /// <summary>
    /// measurement matrix (H)
    /// </summary>
    public Mat MeasurementMatrix
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_measurementMatrix);
        set => SetMatrix(NativeMethods.video_KalmanFilter_measurementMatrix, value);
    }

    /// <summary>
    /// process noise covariance matrix (Q)
    /// </summary>
    public Mat ProcessNoiseCov
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_processNoiseCov);
        set => SetMatrix(NativeMethods.video_KalmanFilter_processNoiseCov, value);
    }

    /// <summary>
    /// measurement noise covariance matrix (R)
    /// </summary>
    public Mat MeasurementNoiseCov
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_measurementNoiseCov);
        set => SetMatrix(NativeMethods.video_KalmanFilter_measurementNoiseCov, value);
    }

    /// <summary>
    /// priori error estimate covariance matrix (P'(k)): P'(k)=A*P(k-1)*At + Q)*/
    /// </summary>
    public Mat ErrorCovPre
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_errorCovPre);
        set => SetMatrix(NativeMethods.video_KalmanFilter_errorCovPre, value);
    }

    /// <summary>
    /// Kalman gain matrix (K(k)): K(k)=P'(k)*Ht*inv(H*P'(k)*Ht+R)
    /// </summary>
    public Mat Gain
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_gain);
        set => SetMatrix(NativeMethods.video_KalmanFilter_gain, value);
    }

    /// <summary>
    /// posteriori error estimate covariance matrix (P(k)): P(k)=(I-K(k)*H)*P'(k)
    /// </summary>
    public Mat ErrorCovPost
    {
        get => GetMatrix(NativeMethods.video_KalmanFilter_errorCovPost);
        set => SetMatrix(NativeMethods.video_KalmanFilter_errorCovPost, value);
    }

    #endregion

    #region Methods

    /// <summary>
    /// re-initializes Kalman filter. The previous content is destroyed.
    /// </summary>
    /// <param name="dynamParams"></param>
    /// <param name="measureParams"></param>
    /// <param name="controlParams"></param>
    /// <param name="type"></param>
    public void Init(int dynamParams, int measureParams, int controlParams = 0, int type = MatType.CV_32F)
    {
        lock (syncRoot)
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.video_KalmanFilter_init(
                    Handle, dynamParams, measureParams, controlParams, type));
        }
    }

    /// <summary>
    /// computes predicted state
    /// </summary>
    /// <param name="control"></param>
    /// <returns></returns>
    public Mat Predict(Mat? control = null)
    {
        lock (syncRoot)
        {
            ThrowIfDisposed();

            NativeMethods.HandleException(
                NativeMethods.video_KalmanFilter_predict(Handle, control?.Handle ?? OpenCvSafeHandle.Null, out var ret));
            return new Mat(ret);
        }
    }

    /// <summary>
    /// updates the predicted state from the measurement
    /// </summary>
    /// <param name="measurement"></param>
    /// <returns></returns>
    public Mat Correct(Mat measurement)
    {
        lock (syncRoot)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(measurement);
            measurement.ThrowIfDisposed();

            NativeMethods.HandleException(
                NativeMethods.video_KalmanFilter_correct(Handle, measurement.CvPtr, out var ret));
            GC.KeepAlive(measurement);
            return new Mat(ret);
        }
    }

    #endregion
}
