using OpenCvSharp.Internal;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace OpenCvSharp;

/// <summary>
/// Settings for a TSDF, HashTSDF, ColorTSDF or ColorHashTSDF volume.
/// </summary>
public class VolumeSettings : CvObject
{
    #region Init and Disposal

    /// <summary>
    /// Constructor of settings for custom Volume type.
    /// </summary>
    /// <param name="volumeType">volume type.</param>
    public VolumeSettings(VolumeType volumeType = VolumeType.TSDF)
    {
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_new((int)volumeType, out var p));
        if (p == IntPtr.Zero)
            throw new OpenCvSharpException($"Failed to create {nameof(VolumeSettings)}");
        InitSafeHandle(p);
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    public void Release()
    {
        Dispose();
    }

    private void InitSafeHandle(IntPtr p, bool ownsHandle = true)
    {
        SetSafeHandle(new OpenCvPtrSafeHandle(p, ownsHandle,
            static h => NativeMethods.HandleException(NativeMethods.ptcloud_VolumeSettings_delete(h))));
    }

    #endregion

    #region Properties

    /// <summary>
    /// The width of the image for integration.
    /// </summary>
    public int IntegrateWidth
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getIntegrateWidth(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setIntegrateWidth(Handle, value));
        }
    }

    /// <summary>
    /// The height of the image for integration.
    /// </summary>
    public int IntegrateHeight
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getIntegrateHeight(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setIntegrateHeight(Handle, value));
        }
    }

    /// <summary>
    /// The width of the raycasted image.
    /// </summary>
    public int RaycastWidth
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getRaycastWidth(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setRaycastWidth(Handle, value));
        }
    }

    /// <summary>
    /// The height of the raycasted image.
    /// </summary>
    public int RaycastHeight
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getRaycastHeight(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setRaycastHeight(Handle, value));
        }
    }

    /// <summary>
    /// Depth factor, which is the number for depth scaling.
    /// </summary>
    public float DepthFactor
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getDepthFactor(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setDepthFactor(Handle, value));
        }
    }

    /// <summary>
    /// The size of voxel.
    /// </summary>
    public float VoxelSize
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getVoxelSize(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setVoxelSize(Handle, value));
        }
    }

    /// <summary>
    /// TSDF truncation distance.
    /// </summary>
    public float TsdfTruncateDistance
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getTsdfTruncateDistance(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setTsdfTruncateDistance(Handle, value));
        }
    }

    /// <summary>
    /// Threshold for depth truncation in meters.
    /// </summary>
    public float MaxDepth
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getMaxDepth(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setMaxDepth(Handle, value));
        }
    }

    /// <summary>
    /// Max number of frames to integrate per voxel.
    /// </summary>
    public int MaxWeight
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getMaxWeight(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setMaxWeight(Handle, value));
        }
    }

    /// <summary>
    /// Length of single raycast step.
    /// </summary>
    public float RaycastStepFactor
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getRaycastStepFactor(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setRaycastStepFactor(Handle, value));
        }
    }

    /// <summary>
    /// Gradient delta factor used for normal estimation in TSDF volumes. The default is 1 for every volume type.
    /// </summary>
    /// <remarks>
    /// The value is stored in the settings, but the OpenCV version bundled with this library does not read it: normal estimation always uses a delta of one voxel.
    /// </remarks>
    public float GradientDeltaFactor
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getGradientDeltaFactor(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setGradientDeltaFactor(Handle, value));
        }
    }

    /// <summary>
    /// Number of frames after which invisible volume units are hidden or removed, intended for HashTSDF and ColorHashTSDF volumes. The default is 10 for every volume type.
    /// </summary>
    /// <remarks>
    /// The value is stored in the settings, but the OpenCV version bundled with this library does not read it: setting it does not change which volume units are kept.
    /// </remarks>
    public int VolumeUnitHideThreshold
    {
        get
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_getVolumeUnitHideThreshold(Handle, out var ret));
            return ret;
        }
        set
        {
            ThrowIfDisposed();
            NativeMethods.HandleException(
                NativeMethods.ptcloud_VolumeSettings_setVolumeUnitHideThreshold(Handle, value));
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Sets volume pose.
    /// </summary>
    /// <param name="val">input value.</param>
    public void SetVolumePose(InputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_setVolumePose(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Gets volume pose.
    /// </summary>
    /// <param name="val">output value.</param>
    public void GetVolumePose(OutputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_getVolumePose(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Sets resolution of voxel space.
    /// </summary>
    /// <param name="val">input value.</param>
    public void SetVolumeResolution(InputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_setVolumeResolution(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Gets resolution of voxel space.
    /// </summary>
    /// <param name="val">output value.</param>
    public void GetVolumeResolution(OutputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_getVolumeResolution(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Returns 3 integers representing strides by x, y and z dimension.
    /// </summary>
    /// <param name="val">output value.</param>
    public void GetVolumeStrides(OutputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_getVolumeStrides(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Sets intrinsics of camera for integrations.
    /// </summary>
    /// <param name="val">input value.</param>
    public void SetCameraIntegrateIntrinsics(InputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_setCameraIntegrateIntrinsics(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Returns intrinsics of camera for integrations.
    /// </summary>
    /// <param name="val">output value.</param>
    public void GetCameraIntegrateIntrinsics(OutputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_getCameraIntegrateIntrinsics(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Sets camera intrinsics for raycast image.
    /// </summary>
    /// <param name="val">input value.</param>
    public void SetCameraRaycastIntrinsics(InputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_setCameraRaycastIntrinsics(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    /// <summary>
    /// Returns camera intrinsics for raycast image.
    /// </summary>
    /// <param name="val">output value.</param>
    public void GetCameraRaycastIntrinsics(OutputArray val)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_VolumeSettings_getCameraRaycastIntrinsics(Handle, val.Proxy));
        GC.KeepAlive(val.Source);
    }

    #endregion
}
