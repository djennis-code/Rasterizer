using Rasteriser;
using System.Drawing;

public struct Edge
{
    public float A;
    public float B;
    public float C;

    public Edge(float2 p1, float2 p2)
    {
        A = p1.y - p2.y;
        B = p2.x - p1.x;
        C = p1.x * p2.y - p1.y * p2.x;
    }

    public float Evaluate(float2 point)
        => A * point.x + B * point.y + C;
}

public static class Triangle
{
    public static (float2, float2) GetBounds(float2 p1, float2 p2, float2 p3)
    {
        float2 boundsMin = new();
        float2 boundsMax = new();

        boundsMin.x = Math.Min(Math.Min(p1.x, p2.x), p3.x);
        boundsMin.y = Math.Min(Math.Min(p1.y, p2.y), p3.y);
        boundsMax.x = Math.Max(Math.Max(p1.x, p2.x), p3.x);
        boundsMax.y = Math.Max(Math.Max(p1.y, p2.y), p3.y);

        return (boundsMin, boundsMax);
    }

    public static Matrix3 GetWeights(float2 a, float2 b, float2 c)
    {
        Edge BC = new(b, c);
        Edge CA = new(c, a);
        Edge AB = new(a, b);

        float area = AB.Evaluate(c);
        float invArea = 1f / area;

        float3 weightStepX = invArea * new float3(BC.A, CA.A, AB.A);
        float3 weightStepY = invArea * new float3(BC.B, CA.B, AB.B);
        float3 weightConst = invArea * new float3(BC.C, CA.C, AB.C);

        return new Matrix3(weightStepX, weightStepY, weightConst);
    }

    public static float3 DepthsFromWeights(float3 depths, Matrix3 weightMatrix)
    {
        float depthStepX = Support.Dot(depths, weightMatrix.col1);
        float depthStepY = Support.Dot(depths, weightMatrix.col2);
        float depthConst = Support.Dot(depths, weightMatrix.col3);

        return new(depthStepX, depthStepY, depthConst);
    }

    public static Matrix3 NormalsFromWeights(Matrix3 normals, Matrix3 weightMatrix)
    {
        float3 normalStepX = normals * weightMatrix.col1;
        float3 normalStepY = normals * weightMatrix.col2;
        float3 normalConst = normals * weightMatrix.col3;

        return new(normalStepX, normalStepY, normalConst);
    }

    public static Matrix3x2 TexelFromWeights(Matrix3x2 texels, Matrix3 weightMatrix)
    {
        float2 colorStepX = texels * weightMatrix.col1;
        float2 colorStepY = texels * weightMatrix.col2;
        float2 colorConst = texels * weightMatrix.col3;

        return new(colorStepX, colorStepY, colorConst);
    }

    public static float3 GetWeightsAtPoint(float2 point, Matrix3 weights)
        => point.x * weights.col1 + point.y * weights.col2 + weights.col3;

    public static bool IsPointInTriangle(float3 weights)
    {
        bool sideBC = weights.x >= 0;
        bool sideCA = weights.y >= 0;
        bool sideAB = weights.z >= 0;

        return sideAB && sideBC && sideCA;
    }

    public static float GetDepthAtPoint(float3 depths, float3 weights)
        => Support.Dot(weights, depths);

    public static float3 GetNormalAtPoint(Matrix3 normals, float3 weights)
        => weights.x * normals.col1 + weights.y * normals.col2 + weights.z * normals.col3;

    public static float2 GetTexCoordAtPoint(Matrix3x2 texCoords, float3 weights)
        => weights.x * texCoords.col1 + weights.y * texCoords.col2 + weights.z * texCoords.col3;
}
