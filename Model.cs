namespace Rasteriser;

using Raylib_cs;

public struct Vertex(float3 position, float3 normal, float2 texCoord)
{
    public float3 position = position; 
    public float3 normal = normal; 
    public float2 texCoord = texCoord;
}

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

    public float3 weightStepX;
    public float3 weightStepY;
    public float3 weightConstant;

    public void GetBounds()
    {
        boundsMin.x = MathF.Min(MathF.Min(vertex1.x, vertex2.x), vertex3.x);
        boundsMin.y = MathF.Min(MathF.Min(vertex1.y, vertex2.y), vertex3.y);
        boundsMax.x = MathF.Max(MathF.Max(vertex1.x, vertex2.x), vertex3.x);
        boundsMax.y = MathF.Max(MathF.Max(vertex1.y, vertex2.y), vertex3.y);
    }

    public bool IsPointInBounds(float2 point)
    {
        return (boundsMin.x <= point.x && boundsMax.x >= point.x && boundsMin.y <= point.y && boundsMax.y >= point.y);
    }

    public void GetWeights()
    {
        Edge BC = new(vertex2, vertex3);
        Edge CA = new(vertex3, vertex1);
        Edge AB = new(vertex1, vertex2);

        float area = AB.Evaluate(vertex3);
        float invArea = 1f / area;

        weightStepX = invArea * new float3(BC.A, CA.A, AB.A);
        weightStepY = invArea * new float3(BC.B, CA.B, AB.B);
        weightConstant = invArea * new float3(BC.C, CA.C, AB.C);
    }

    public float3 GetWeightsAtPoint(float2 point)
        => point.x * weightStepX + point.y * weightStepY + weightConstant;

    public bool IsPointInTriangle(float3 weights)
    {
        bool sideBC = weights.x >= 0;
        bool sideCA = weights.y >= 0;
        bool sideAB = weights.z >= 0;

        return (sideAB && sideBC && sideCA);
    }

    public float GetDepthAtPoint(float3 weights)
        => weights.x * depth1 + weights.y * depth2 + weights.z * depth3;

    public float3 GetNormalAtPoint(Triangle triangle, float3 weights)
        => weights.x * triangle.vertex1.normal + weights.y * triangle.vertex2.normal + weights.z * triangle.vertex3.normal;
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
