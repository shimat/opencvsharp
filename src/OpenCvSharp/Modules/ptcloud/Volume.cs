using OpenCvSharp.Internal;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace OpenCvSharp;

/// <summary>
/// Custom volume (TSDF, HashTSDF, ColorTSDF or ColorHashTSDF) for point cloud integration and raycasting.
/// </summary>
public class Volume : CvObject
{
    #region Init and Disposal

    /// <summary>
    /// Constructor of custom volume.
    /// </summary>
    /// <param name="vtype">The volume type.</param>
    /// <param name="settings">Custom settings for the volume. If null, uses the defaults for <paramref name="vtype"/>.</param>
    public Volume(VolumeType vtype = VolumeType.TSDF, VolumeSettings? settings = null)
    {
        VolumeSettings? ownedSettings = null;
        try
        {
            var s = settings;
            if (s is null)
            {
                ownedSettings = new VolumeSettings(vtype);
                s = ownedSettings;
            }
            s.ThrowIfDisposed();

            NativeMethods.HandleException(
                NativeMethods.ptcloud_Volume_new((int)vtype, s.CvPtr, out var p));
            if (p == IntPtr.Zero)
                throw new OpenCvSharpException($"Failed to create {nameof(Volume)}");
            InitSafeHandle(p);
            GC.KeepAlive(s);
        }
        finally
        {
            ownedSettings?.Dispose();
        }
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
            static h => NativeMethods.HandleException(NativeMethods.ptcloud_Volume_delete(h))));
    }

    #endregion

    #region Integrate

    /// <summary>
    /// Integrates the input data to the volume.
    /// </summary>
    /// <param name="frame">the object from which to take depth and image data.</param>
    /// <param name="pose">the pose of camera in global coordinates.</param>
    public void IntegrateFrame(OdometryFrame frame, InputArray pose)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(frame);
        frame.ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_integrateFrame(Handle, frame.CvPtr, pose.Proxy));
        GC.KeepAlive(frame);
        GC.KeepAlive(pose.Source);
    }

    /// <summary>
    /// Integrates the input data to the volume.
    /// </summary>
    /// <param name="depth">the depth image.</param>
    /// <param name="pose">the pose of camera in global coordinates.</param>
    public void Integrate(InputArray depth, InputArray pose)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_integrate(Handle, depth.Proxy, pose.Proxy));
        GC.KeepAlive(depth.Source);
        GC.KeepAlive(pose.Source);
    }

    /// <summary>
    /// Integrates depth and color into a ColorTSDF or ColorHashTSDF volume.
    /// </summary>
    /// <param name="depth">the depth image.</param>
    /// <param name="image">The color image registered to the depth image.</param>
    /// <param name="pose">the pose of camera in global coordinates.</param>
    public void IntegrateColor(InputArray depth, InputArray image, InputArray pose)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_integrateColor(Handle, depth.Proxy, image.Proxy, pose.Proxy));
        GC.KeepAlive(depth.Source);
        GC.KeepAlive(image.Source);
        GC.KeepAlive(pose.Source);
    }

    #endregion

    #region Raycast

    /// <summary>
    /// Renders the volume contents into an image.
    /// </summary>
    /// <param name="cameraPose">the pose of camera in global coordinates.</param>
    /// <param name="points">image to store rendered points.</param>
    /// <param name="normals">image to store rendered normals corresponding to points.</param>
    public void Raycast(InputArray cameraPose, OutputArray points, OutputArray normals)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_raycast(Handle, cameraPose.Proxy, points.Proxy, normals.Proxy));
        GC.KeepAlive(cameraPose.Source);
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
    }

    /// <summary>
    /// Renders a ColorTSDF or ColorHashTSDF volume, including colors.
    /// </summary>
    /// <param name="cameraPose">the pose of camera in global coordinates.</param>
    /// <param name="points">image to store rendered points.</param>
    /// <param name="normals">image to store rendered normals corresponding to points.</param>
    /// <param name="colors">Image to store rendered colors corresponding to points.</param>
    public void RaycastColor(InputArray cameraPose, OutputArray points, OutputArray normals, OutputArray colors)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_raycastColor(Handle, cameraPose.Proxy, points.Proxy, normals.Proxy, colors.Proxy));
        GC.KeepAlive(cameraPose.Source);
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
        GC.KeepAlive(colors.Source);
    }

    /// <summary>
    /// Renders the volume contents into an image of the given size with the given intrinsics.
    /// </summary>
    /// <param name="cameraPose">the pose of camera in global coordinates.</param>
    /// <param name="height">the height of result image.</param>
    /// <param name="width">the width of result image.</param>
    /// <param name="K">camera raycast intrinsics.</param>
    /// <param name="points">image to store rendered points.</param>
    /// <param name="normals">image to store rendered normals corresponding to points.</param>
    public void RaycastEx(InputArray cameraPose, int height, int width, InputArray K, OutputArray points, OutputArray normals)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_raycastEx(Handle, cameraPose.Proxy, height, width, K.Proxy, points.Proxy, normals.Proxy));
        GC.KeepAlive(cameraPose.Source);
        GC.KeepAlive(K.Source);
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
    }

    /// <summary>
    /// Renders a ColorTSDF or ColorHashTSDF volume with the given image size and intrinsics, including colors.
    /// </summary>
    /// <param name="cameraPose">the pose of camera in global coordinates.</param>
    /// <param name="height">the height of result image.</param>
    /// <param name="width">the width of result image.</param>
    /// <param name="K">camera raycast intrinsics.</param>
    /// <param name="points">image to store rendered points.</param>
    /// <param name="normals">image to store rendered normals corresponding to points.</param>
    /// <param name="colors">Image to store rendered colors corresponding to points.</param>
    public void RaycastExColor(InputArray cameraPose, int height, int width, InputArray K, OutputArray points, OutputArray normals, OutputArray colors)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_raycastExColor(Handle, cameraPose.Proxy, height, width, K.Proxy, points.Proxy, normals.Proxy, colors.Proxy));
        GC.KeepAlive(cameraPose.Source);
        GC.KeepAlive(K.Source);
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
        GC.KeepAlive(colors.Source);
    }

    #endregion

    #region Fetch

    /// <summary>
    /// Extracts the normals corresponding to the given existing points.
    /// </summary>
    /// <param name="points">the input existing points.</param>
    /// <param name="normals">the storage of normals (corresponding to input points).</param>
    public void FetchNormals(InputArray points, OutputArray normals)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_fetchNormals(Handle, points.Proxy, normals.Proxy));
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
    }

    /// <summary>
    /// Extracts all points and corresponding normals from the volume.
    /// </summary>
    /// <param name="points">the storage of all points.</param>
    /// <param name="normals">the storage of all normals, corresponding to points.</param>
    public void FetchPointsNormals(OutputArray points, OutputArray normals)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_fetchPointsNormals(Handle, points.Proxy, normals.Proxy));
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
    }

    /// <summary>
    /// Extracts all points, normals and colors from a ColorTSDF or ColorHashTSDF volume.
    /// </summary>
    /// <param name="points">the storage of all points.</param>
    /// <param name="normals">the storage of all normals, corresponding to points.</param>
    /// <param name="colors">Output colors corresponding to points.</param>
    public void FetchPointsNormalsColors(OutputArray points, OutputArray normals, OutputArray colors)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_fetchPointsNormalsColors(Handle, points.Proxy, normals.Proxy, colors.Proxy));
        GC.KeepAlive(points.Source);
        GC.KeepAlive(normals.Source);
        GC.KeepAlive(colors.Source);
    }

    #endregion

    #region Misc

    /// <summary>
    /// Clears all data in volume.
    /// </summary>
    public void Reset()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_reset(Handle));
    }

    /// <summary>
    /// Returns visible blocks in volume.
    /// </summary>
    public int GetVisibleBlocks()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_getVisibleBlocks(Handle, out var ret));
        return ret;
    }

    /// <summary>
    /// Returns number of volume units in volume.
    /// </summary>
    public long GetTotalVolumeUnits()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_getTotalVolumeUnits(Handle, out var ret));
        return ret;
    }

    /// <summary>
    /// Gets bounding box in volume coordinates with given precision.
    /// </summary>
    /// <param name="bb">6-float 1d array containing (min_x, min_y, min_z, max_x, max_y, max_z) in volume coordinates.</param>
    /// <param name="precision">bounding box calculation precision.</param>
    public void GetBoundingBox(OutputArray bb, VolumeBoundingBoxPrecision precision)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_getBoundingBox(Handle, bb.Proxy, (int)precision));
        GC.KeepAlive(bb.Source);
    }

    /// <summary>
    /// Enables or disables new volume unit allocation during integration for HashTSDF and ColorHashTSDF.
    /// </summary>
    public void SetEnableGrowth(bool v)
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_setEnableGrowth(Handle, v ? 1 : 0));
    }

    /// <summary>
    /// Returns whether new volume units are allocated during integration for HashTSDF and ColorHashTSDF.
    /// </summary>
    public bool GetEnableGrowth()
    {
        ThrowIfDisposed();
        NativeMethods.HandleException(
            NativeMethods.ptcloud_Volume_getEnableGrowth(Handle, out var ret));
        return ret != 0;
    }

    #endregion
}
