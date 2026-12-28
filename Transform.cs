using Raylib_cs;

namespace Rasteriser;

public class Transform
{
    public float3 position;
    public float3 rotation; // pitch, yaw, roll
    public float3 scale = new(1f, 1f, 1f);

    public Transform parent;

    private Matrix3 basis;

    private Matrix3 invBasis;

    public float3 right => basis.i;
    public float3 up => basis.j;
    public float3 forward => basis.k;

    public Transform()
    {
        UpdateBasisVectors();
    }

    public void Set(float3 pos, float3 angles, float3 size)
    {
        position = pos;
        rotation = angles;
        scale = size;

        UpdateBasisVectors();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public float3 LocalToWorld(float3 point)
    {
        point = TransformVector(basis, point) * scale + position;
        if (parent != null) point = parent.LocalToWorld(point);

        return point;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public float3 WorldToLocal(float3 point)
    {
        if (parent != null) point = parent.WorldToLocal(point); 
        point = TransformVector(invBasis, point - position);
        return point / scale;
    }

    public void UpdateBasisVectors()
    {
        basis = GetBasisVectors();
        invBasis = basis.Transpose();
    }

    public Matrix3 GetBasisVectors()
    {
        float cx = MathF.Cos(rotation.x);
        float sx = MathF.Sin(rotation.x);

        float cy = MathF.Cos(rotation.y);
        float sy = MathF.Sin(rotation.y);

        float cz = MathF.Cos(rotation.z);
        float sz = MathF.Sin(rotation.z);

        float3 ihat = new(
            cy * cz,
            cx * sz + sx * sy * cz,
            sx * sz - cx * sy * cz
        );

        float3 jhat = new(
            -cy * sz,
            cx * cz - sx * sy * sz,
            sx * cz + cx * sy * sz
        );

        float3 khat = new(
            sy,
            -sx * cy,
            cx * cy
        );

        return new Matrix3(ihat, jhat, khat);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static float3 TransformVector(Matrix3 basis, float3 vec)
    {
        return basis * vec;
    }
}
