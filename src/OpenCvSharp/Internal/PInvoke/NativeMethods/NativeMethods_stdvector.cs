using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenCvSharp.Detail;
using OpenCvSharp.LineDescriptor;

#pragma warning disable 1591
#pragma warning disable CA1401 // P/Invokes should not be visible
#pragma warning disable CA1707 // Underscore
#pragma warning disable IDE1006 // Naming style

namespace OpenCvSharp.Internal;

partial class NativeMethods
{
    #region uchar
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_uchar_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_uchar_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_uchar_newFromArray([In] byte[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_uchar_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_uchar_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_uchar_delete(IntPtr vector);
    #endregion
    #region int
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int32_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int32_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int32_newFromArray([In] int[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_int32_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int32_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_int32_delete(IntPtr vector);
    #endregion
    #region int64
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int64_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int64_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int64_newFromArray([In] long[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_int64_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_int64_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_int64_delete(IntPtr vector);
    #endregion
    #region float
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_float_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_float_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_float_newFromArray([In] float[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_float_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_float_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_float_delete(IntPtr vector);
    #endregion
    #region double
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_double_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_double_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_double_newFromArray([In] double[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_double_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_double_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_double_delete(IntPtr vector);
    #endregion
    #region cv::Vec2f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec2f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec2f_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec2f_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec2f_delete(IntPtr vector);
    #endregion
    #region cv::Vec3f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec3f_new();

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec3f_getSize(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec3f_getPointer(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec3f_delete(IntPtr vector);
    #endregion
    #region cv::Vec4f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4f_newFromArray([In] Vec4f[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec4f_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4f_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec4f_delete(IntPtr vector);
    #endregion
    #region cv::Vec4i
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4i_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4i_newFromArray([In] Vec4i[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec4i_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec4i_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec4i_delete(IntPtr vector);
    #endregion
    #region cv::Vec6f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec6f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec6f_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec6f_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec6f_delete(IntPtr vector);
    #endregion
    #region cv::Vec6d
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec6d_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Vec6d_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Vec6d_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Vec6d_delete(IntPtr vector);
    #endregion
    #region cv::Point2i
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2i_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2i_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2i_newFromArray([In] Point[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Point2i_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2i_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Point2i_delete(IntPtr vector);
    #endregion
    #region cv::Point2f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2f_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2f_newFromArray([In] Point2f[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Point2f_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2f_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Point2f_delete(IntPtr vector);
    #endregion
    #region cv::Point2d
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2d_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Point2d_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point2d_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Point2d_delete(IntPtr vector);
    #endregion
    #region cv::Point3f
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point3f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point3f_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point3f_newFromArray([In] Point3f[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Point3f_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Point3f_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Point3f_delete(IntPtr vector);
    #endregion
    #region cv::Rect
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect_newFromArray([In] Rect[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Rect_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Rect_delete(IntPtr vector);
    #endregion
    #region cv::Rect2d
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect2d_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect2d_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect2d_newFromArray([In] Rect2d[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Rect2d_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Rect2d_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Rect2d_delete(IntPtr vector);
    #endregion
    #region cv::RotatedRect
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_RotatedRect_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_RotatedRect_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_RotatedRect_newFromArray([In] RotatedRect[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_RotatedRect_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_RotatedRect_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_RotatedRect_delete(IntPtr vector);
    #endregion
    #region cv::KeyPoint
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyPoint_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyPoint_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyPoint_newFromArray([In]KeyPoint[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_KeyPoint_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyPoint_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_KeyPoint_delete(IntPtr vector);
    #endregion
    #region cv::KeyPoint
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DMatch_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DMatch_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DMatch_newFromArray([In] DMatch[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_DMatch_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DMatch_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_DMatch_delete(IntPtr vector);
    #endregion
    #region interop::EllipticKeyPoint
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_EllipticKeyPoint_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_EllipticKeyPoint_newFromArray([In] XFeatures2D.EllipticKeyPoint[] data, nuint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_EllipticKeyPoint_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_EllipticKeyPoint_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_EllipticKeyPoint_delete(IntPtr vector);
    #endregion
    #region cv::Mat
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Mat_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Mat_newWithSize(uint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_Mat_newFromArray(IntPtr[] data, uint dataLength);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_Mat_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Mat_delete(IntPtr vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_Mat_assignToArray(OpenCvSafeHandle vector, [MarshalAs(UnmanagedType.LPArray)] IntPtr[] arr);

    #endregion

    #region cv::ml::DTrees::Node

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DTrees_Node_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_DTrees_Node_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DTrees_Node_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_DTrees_Node_delete(IntPtr vector);

    #endregion
    #region cv::ml::DTrees::Split

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DTrees_Split_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_DTrees_Split_getSize(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_DTrees_Split_getPointer(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_DTrees_Split_delete(IntPtr vector);

    #endregion
    #region cv::detail::ImageFeatures

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_ImageFeatures_new();

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_ImageFeatures_getSize(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_ImageFeatures_getElements(OpenCvSafeHandle vector, [Out] WImageFeatures[] dst);
        
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_ImageFeatures_delete(IntPtr vector);

    #endregion
    #region cv::line_descriptor::KeyLine
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyLine_new();

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static unsafe partial IntPtr vector_KeyLine_newFromArray(KeyLine* data, nuint length);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_KeyLine_getSize(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_KeyLine_getPointer(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_KeyLine_delete(IntPtr vector);
    #endregion
    #region cv::stereo::MatchQuasiDense
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_MatchQuasiDense_new();

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_MatchQuasiDense_getSize(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_MatchQuasiDense_getPointer(OpenCvSafeHandle vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_MatchQuasiDense_delete(IntPtr vector);
    #endregion

    #region vector<uchar>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_uchar_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_uchar_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_uchar_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_uchar_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_uchar_delete(IntPtr vector);
    #endregion
    #region vector<int>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_int_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_int_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_int_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_int_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_int_delete(IntPtr vector);
    #endregion
    #region vector<double>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_double_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_double_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_double_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_double_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_double_delete(IntPtr vector);
    #endregion
    #region vector<cv::KeyPoint>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_KeyPoint_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_KeyPoint_newFromArray(
        IntPtr[] values, int size1, int[] size2);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_KeyPoint_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyPoint_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyPoint_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyPoint_delete(IntPtr vector);
    #endregion
    #region vector<cv::DMatch>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_DMatch_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_DMatch_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_DMatch_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_DMatch_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_DMatch_delete(IntPtr vector);
    #endregion
    #region vector<cv::Point>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_Point_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_Point_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_Point_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point_delete(IntPtr vector);
    #endregion
    #region vector<cv::Point2f>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_Point2f_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_Point2f_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point2f_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point2f_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_Point2f_delete(IntPtr vector);
    #endregion
    #region vector<std::string>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_string_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_string_newWithSize(nuint size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_string_getSize(OpenCvSafeHandle vec);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_string_getElements(
        OpenCvSafeHandle vector,
        [MarshalAs(UnmanagedType.LPArray)] IntPtr[] cStringPointers,
        [MarshalAs(UnmanagedType.LPArray)] int[] stringLengths);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_string_delete(IntPtr vector);

    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_string_pushBack(OpenCvSafeHandle vector, [MarshalAs(UnmanagedType.LPStr)] string value);
    #endregion
    #region vector<cv::line_descriptor::KeyLine>
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial IntPtr vector_vector_KeyLine_new();
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nuint vector_vector_KeyLine_getSize1(OpenCvSafeHandle vector);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyLine_getSize2(OpenCvSafeHandle vector, [In, Out] nuint[] size);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyLine_copy(OpenCvSafeHandle vec, IntPtr[] dst);
    [LibraryImport(DllExtern), UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void vector_vector_KeyLine_delete(IntPtr vector);
    #endregion
}
