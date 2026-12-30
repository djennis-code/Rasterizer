namespace Rasteriser;

public struct RasterPoint
{
    public float2 position; // Screen-space coordinate
    public float depth;
    public float3 normal;
    public float2 texCoord;
}

public class Model(string name="untitled")
{
    public readonly string Name = name;

    public Transform Transform = new();
    public Texture Texture = new();
    public List<RasterPoint> RasterPoints = new();

    public float3[] positions;
    public float3[] normals;
    public float2[] texCoords;

    public static Model FromMesh(Mesh mesh, string name="untitled")
    {
        Model model = new(name)
        {
            positions = mesh.GetPositions(),
            normals = mesh.GetNormals(),
            texCoords = mesh.GetTexCoords()
        };

        Console.WriteLine($"Model '{name}' loaded successfully!");

        return model;
    }
        
}
