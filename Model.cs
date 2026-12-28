using Raylib_cs;
using System.Reflection.Metadata.Ecma335;

namespace Rasteriser;

public struct RasterPoint
{
    public float2 position; // Screen-space coordinate
    public float depth;
    public float3 normal;
    public float2 texCoord;
}

public class Model(string name="Untitled")
{
    public readonly string Name = name;

    public Transform Transform = new();
    public List<RasterPoint> RasterPoints = new();

    public float3[] positions;
    public float3[] normals;
    public float2[] texCoords;

    public static Model FromMesh(Mesh mesh)
    {
        Model model = new();

        model.positions = mesh.GetPositions();
        model.normals = mesh.GetNormals();
        model.texCoords = mesh.GetTexCoords();

        return model;
    }
        
}
