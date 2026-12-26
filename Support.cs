namespace Rasteriser;

public struct int2(int x, int y)
{
    public int x = x;
    public int y = y;

    public static int2 operator +(int2 vec1, int2 vec2)
        => new int2(vec1.x + vec2.x, vec1.y + vec2.y);
    public static int2 operator -(int2 vec1, int2 vec2)
        => new int2(vec1.x - vec2.x, vec1.y - vec2.y);
    public static int2 operator *(int fac, int2 vec)
        => new int2(fac * vec.x, fac * vec.y);
    public static int2 operator *(float fac, int2 vec)
        => new int2((int) (fac * vec.x), (int) (fac * vec.y));
    public static int2 operator *(int2 fac, int2 vec)
        => new int2(fac.x * vec.x, fac.y * vec.y);
    public static int2 operator *(float2 fac, int2 vec)
        => new int2((int) (fac.x * vec.x), (int) (fac.y * vec.y));
}

public struct int3(int x, int y, int z)
{
    public int x = x;
    public int y = y;
    public int z = z;
}

public struct float2(float x, float y)
{
    public float x = x;
    public float y = y;

    public static float2 operator +(float2 vec1, float2 vec2) 
        => new float2(vec1.x + vec2.x, vec1.y + vec2.y);
    public static float2 operator -(float2 vec1, float2 vec2) 
        => new float2(vec1.x - vec2.x, vec1.y - vec2.y);
    public static float2 operator *(float fac, float2 vec) 
        => new float2(fac * vec.x, fac * vec.y);
    public static float2 operator *(int fac, float2 vec)
        => new float2(fac * vec.x, fac * vec.y);
    public static float2 operator *(float2 fac, float2 vec)
        => new float2(fac.x * vec.x, fac.y * vec.y);
    public static float2 operator *(int2 fac, float2 vec)
        => new float2(fac.x * vec.x, fac.y * vec.y);
}

public struct float3(float x, float y, float z)
{
    public float x = x;
    public float y = y;
    public float z = z;

    public float r { get => x; set => x = value; }
    public float g { get => y; set => y = value; }
    public float b { get => z; set => z = value; }

    public float2 xy = new float2(x, y);
    public float2 xz = new float2(x, z);
    public float2 yz = new float2(y, z);

    public static float3 operator *(float fac, float3 vec)
        => new float3(fac * vec.x, fac * vec.y, fac * vec.z);
    public static float3 operator *(float3 fac, float3 vec)
        => new float3(fac.x * vec.x, fac.y * vec.y, fac.z * vec.z);
    public static float3 operator +(float3 vec1, float3 vec2)
        => new float3(vec1.x + vec2.x, vec1.y + vec2.y, vec1.z + vec2.z);
    public static float3 operator -(float3 vec1, float3 vec2)
        => new float3(vec1.x - vec2.x, vec1.y - vec2.y, vec1.z - vec2.z);
    public static float3 operator *(Matrix3 mat, float3 vec)
        => new float3(Support.Dot(mat.row1, vec), Support.Dot(mat.row2, vec), Support.Dot(mat.row3, vec));

    public float GetMagnitude()
        => MathF.Sqrt(x * x + y * y + z * z);

    public float3 Normalize()
        => 1f / GetMagnitude() * this;
}

public struct Matrix3(float3 vec1, float3 vec2, float3 vec3)
{
    public float3 col1 = vec1;
    public float3 col2 = vec2;
    public float3 col3 = vec3;

    public float3 row1 = new(vec1.x, vec2.x, vec3.x);
    public float3 row2 = new(vec1.y, vec2.y, vec3.y);
    public float3 row3 = new(vec1.z, vec2.z, vec3.z);
}

public static class Support
{
    public static float Dot(float2 vec1, float2 vec2) 
        => vec1.x * vec2.x + vec1.y * vec2.y;
    public static float Dot(float3 vec1, float3 vec2)
        => vec1.x * vec2.x + vec1.y * vec2.y + vec1.z * vec2.z;
    public static float Cross(float2 vec1, float2 vec2)
        => vec1.x * vec2.y - vec1.y * vec2.x;
    public static Matrix3 GetRotation(Transform transform)
    {
        float3 rotation = transform.rotation;

        float cx = MathF.Cos(rotation.x);
        float sx = MathF.Sin(rotation.x);

        float cy = MathF.Cos(rotation.y);
        float sy = MathF.Sin(rotation.y);

        float cz = MathF.Cos(rotation.z);
        float sz = MathF.Sin(rotation.z);

        float3 col1 = new(
            cy * cz,
            cx * sz + sx * sy * cz,
            sx * sz - cx * sy * cz
        );

        float3 col2 = new(
            -cy * sz,
            cx * cz - sx * sy * sz,
            sx * cz + cx * sy * sz
        );

        float3 col3 = new(
            sy,
            -sx * cy,
            cx * cy
        );

        return new Matrix3(col1, col2, col3);
    }

    public static float Lerp(float val1, float val2, float fac)
    {
        float t = Math.Clamp(fac, 0f, 1f);

        return val1 * (1f - t) + t * val2;
    }

    public static float Remap01(float val, float min, float max)
    {
        float fac = (max - val) / (max - min);

        return Math.Clamp(fac, 0, 1);
    }
}

public class Transform
{
    public float3 position;
    public float3 rotation;
    public float3 scale;
}