namespace Rasteriser;

public struct int2(int x, int y)
{
    public int x = x;
    public int y = y;

    public static int2 operator +(int2 vec1, int2 vec2)
        => new(vec1.x + vec2.x, vec1.y + vec2.y);
    public static int2 operator -(int2 vec1, int2 vec2)
        => new(vec1.x - vec2.x, vec1.y - vec2.y);
    public static int2 operator *(int fac, int2 vec)
        => new(fac * vec.x, fac * vec.y);
    public static float2 operator *(float fac, int2 vec)
        => new(fac * vec.x, fac * vec.y);
    public static int2 operator *(int2 fac, int2 vec)
        => new(fac.x * vec.x, fac.y * vec.y);
    public static int2 operator *(float2 fac, int2 vec)
        => new((int) (fac.x * vec.x), (int) (fac.y * vec.y));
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
        => new(vec1.x + vec2.x, vec1.y + vec2.y);
    public static float2 operator -(float2 vec1, float2 vec2) 
        => new(vec1.x - vec2.x, vec1.y - vec2.y);
    public static float2 operator *(float fac, float2 vec) 
        => new(fac * vec.x, fac * vec.y);
    public static float2 operator *(int fac, float2 vec)
        => new(fac * vec.x, fac * vec.y);
    public static float2 operator *(float2 fac, float2 vec)
        => new(fac.x * vec.x, fac.y * vec.y);
    public static float2 operator *(int2 fac, float2 vec)
        => new(fac.x * vec.x, fac.y * vec.y);
    public static float2 operator /(float2 vec, float fac)
        => new(vec.x / fac, vec.y / fac);
    public static float2 operator /(float fac, float2 vec)
        => new(fac / vec.x, fac / vec.y);
}

public struct float3(float x, float y, float z)
{
    public float x = x;
    public float y = y;
    public float z = z;

    public float r { get => x; set => x = value; }
    public float g { get => y; set => y = value; }
    public float b { get => z; set => z = value; }

    public float2 xy = new(x, y);
    public float2 xz = new(x, z);
    public float2 yz = new(y, z);

    public static float3 operator -(float3 vec)
        => new(-vec.x, -vec.y, -vec.z);
    public static float3 operator *(float fac, float3 vec)
        => new(fac * vec.x, fac * vec.y, fac * vec.z);
    public static float3 operator *(float3 fac, float3 vec)
        => new(fac.x * vec.x, fac.y * vec.y, fac.z * vec.z);
    public static float3 operator /(float3 vec, float fac)
        => new(vec.x / fac, vec.y / fac, vec.z / fac);
    public static float3 operator /(float fac, float3 vec)
        => new(fac / vec.x, fac / vec.y, fac / vec.z);
    public static float3 operator /(float3 fac, float3 vec)
        => new(fac.x / vec.x, fac.y / vec.y, fac.z / vec.z);
    public static float3 operator +(float3 vec1, float3 vec2)
        => new(vec1.x + vec2.x, vec1.y + vec2.y, vec1.z + vec2.z);
    public static float3 operator -(float3 vec1, float3 vec2)
        => new(vec1.x - vec2.x, vec1.y - vec2.y, vec1.z - vec2.z);
    public static float3 operator *(Matrix3 mat, float3 vec)
        => new(Support.Dot(mat.row1, vec), Support.Dot(mat.row2, vec), Support.Dot(mat.row3, vec));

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

    public float3 i { get => col1; set => col1 = value; }
    public float3 j { get => col2; set => col2 = value; }
    public float3 k { get => col3; set => col3 = value; }

    public float3 row1 = new(vec1.x, vec2.x, vec3.x);
    public float3 row2 = new(vec1.y, vec2.y, vec3.y);
    public float3 row3 = new(vec1.z, vec2.z, vec3.z);

    public Matrix3 Transpose()
    {
        float3 col1 = new(vec1.x, vec2.x, vec3.x);
        float3 col2 = new(vec1.y, vec2.y, vec3.y);
        float3 col3 = new(vec1.z, vec2.z, vec3.z);

        return new Matrix3(col1, col2, col3);
    }
}

public struct Matrix3x2(float2 vec1, float2 vec2, float2 vec3)
{
    public float2 col1 = vec1;
    public float2 col2 = vec2;
    public float2 col3 = vec3;

    public float3 row1 = new(vec1.x, vec2.x, vec3.x);
    public float3 row2 = new(vec1.y, vec2.y, vec3.y);

    public static float2 operator *(Matrix3x2 mat, float3 vec)
        => new(Support.Dot(mat.row1, vec), Support.Dot(mat.row2, vec));
    public static Matrix3x2 operator *(float fac, Matrix3x2 mat)
        => new(fac * mat.col1, fac * mat.col2, fac * mat.col3);
    public static Matrix3x2 operator /(Matrix3x2 mat, float fac)
        => new(mat.col1 / fac, mat.col2 / fac, mat.col3 / fac);
    public static Matrix3x2 operator /(Matrix3x2 mat, float3 fac)
        => new(mat.col1 / fac.x, mat.col2 / fac.y, mat.col3 / fac.z);
    public static Matrix3x2 operator /(float fac, Matrix3x2 mat)
        => new(fac / mat.col1, fac / mat.col2, fac / mat.col3);
}

public static class Support
{
    public static float Dot(float3 vec1, float3 vec2)
        => vec1.x * vec2.x + vec1.y * vec2.y + vec1.z * vec2.z;

    public static float Remap01(float val, float min, float max)
    {
        float fac = (max - val) / (max - min);

        return Math.Clamp(fac, 0, 1);
    }
}