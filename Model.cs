namespace Rasteriser;

using Raylib_cs;

public struct Vertex(float3 position, float3 normal, float2 texCoord)
{
    public float3 position = position; 
    public float3 normal = normal; 
    public float2 texCoord = texCoord;
}

public struct Triangle(Vertex vertex1, Vertex vertex2, Vertex vertex3)
{
    public Vertex vertex1 = vertex1;
    public Vertex vertex2 = vertex2;
    public Vertex vertex3 = vertex3;

    public Color col = Color.White;

    public float depthEstimate;

    public void Transform(Transform transform)
    {
        Matrix3 rotation = Support.GetRotation(transform);

        vertex1.position = transform.scale * (rotation * vertex1.position) + transform.position;
        vertex2.position = transform.scale * (rotation * vertex2.position) + transform.position;
        vertex3.position = transform.scale * (rotation * vertex3.position) + transform.position;

        vertex1.normal = rotation * vertex1.normal;
        vertex2.normal = rotation * vertex2.normal;
        vertex3.normal = rotation * vertex3.normal;
    }

    public float3 GetCenter()
        => 1f / 3f * (vertex1.position + vertex2.position + vertex3.position);
}

public struct Triangle2D(float3 p1, float3 p2, float3 p3)
{
    public float2 vertex1 = p1.xy;
    public float2 vertex2 = p2.xy;
    public float2 vertex3 = p3.xy;

    public float depth1 = p1.z;
    public float depth2 = p2.z;
    public float depth3 = p3.z;

    public float2 boundsMin;
    public float2 boundsMax;

    private float invArea;

    public void GetBounds()
    {
        boundsMin.x = MathF.Min(MathF.Min(vertex1.x, vertex2.x), vertex3.x);
        boundsMin.y = MathF.Min(MathF.Min(vertex1.y, vertex2.y), vertex3.y);
        boundsMax.x = MathF.Max(MathF.Max(vertex1.x, vertex2.x), vertex3.x);
        boundsMax.y = MathF.Max(MathF.Max(vertex1.y, vertex2.y), vertex3.y);

        float area = GetTriangleArea(vertex1, vertex2, vertex3);
        invArea = 1f / area;
    }

    public bool IsPointInBounds(float2 point)
    {
        return (boundsMin.x <= point.x && boundsMax.x >= point.x && boundsMin.y <= point.y && boundsMax.y >= point.y);
    }

    private float GetTriangleArea(float2 a, float2 b, float2 p)
    {
        float2 ab = b - a;
        float2 ap = p - a;

        return 0.5f * Support.Cross(ab, ap);
    } 

    public float3 GetWeightsAtPoint(float2 point)
    {
        float weightAB = GetTriangleArea(vertex1, vertex2, point);
        float weightBC = GetTriangleArea(vertex2, vertex3, point);
        float weightCA = GetTriangleArea(vertex3, vertex1, point);

        return new float3(weightBC, weightCA, weightAB);
    }

    public bool IsPointInTriangle(float3 weights)
    {
        bool sideBC = weights.x <= 0;
        bool sideCA = weights.y <= 0;
        bool sideAB = weights.z <= 0;

        return (sideAB && sideBC && sideCA);
    }

    public float GetDepthAtPoint(float3 weights)
        => (weights.x * depth1 + weights.y * depth2 + weights.z * depth3) * invArea;

    public float3 GetNormalAtPoint(Triangle triangle, float3 weights)
        => invArea * (weights.x * triangle.vertex1.normal + weights.y * triangle.vertex2.normal + weights.z * triangle.vertex3.normal);
}

public class Model
{
    public Transform transform = new();
    public Triangle[] triangles;

    public void GetRandomColors()
    {
        Random rand = new();

        for (int i = 0; i < triangles.Length; i++)
        {
            int randR = rand.Next(255);
            int randG = rand.Next(255);
            int randB = rand.Next(255);

            triangles[i].col = new Color(randR, randG, randB);
        }
    }

    public void PrintInfo()
    {
        for (int i = 0; i < triangles.Length;i++)
        {
            Triangle tri = triangles[i];

            Console.WriteLine($"Triangle{i}");
            Console.WriteLine($"Vertex 1: {tri.vertex1.position.x}, {tri.vertex1.position.y}, {tri.vertex1.position.z}");
            Console.WriteLine($"Vertex 2: {tri.vertex2.position.x}, {tri.vertex2.position.y}, {tri.vertex2.position.z}");
            Console.WriteLine($"Vertex 3: {tri.vertex3.position.x}, {tri.vertex3.position.y}, {tri.vertex3.position.z}");
        }
    }

    public void SortTrisByDepth()
    {
        for (int i = 0; i < triangles.Length; i++)
        {
            Triangle tri = triangles[i];
            tri.depthEstimate = tri.GetCenter().z;
        }

        Array.Sort(triangles, (a, b) => a.depthEstimate.CompareTo(b.depthEstimate));
    }
}
