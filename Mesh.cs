namespace Rasteriser;

public struct Vertex
{
    public float3 position; // Model-space coordinate
    public float3 normal;
    public float2 texCoord;
}

public class Mesh(Vertex[] vertices)
{
	public Vertex[] Vertices = vertices;

    public float3[] GetPositions()
    {
        float3[] positions = new float3[Vertices.Length];

        for(int i = 0; i < Vertices.Length; i++)
        {
            positions[i] = Vertices[i].position;
        }

        return positions;
    }

    public float3[] GetNormals()
    {
        float3[] normals = new float3[Vertices.Length];

        for (int i = 0; i < Vertices.Length; i++)
        {
            normals[i] = Vertices[i].normal;
        }

        return normals;
    }

    public float2[] GetTexCoords()
    {
        float2[] texCoords = new float2[Vertices.Length];

        for (int i = 0; i < Vertices.Length; i++)
        {
            texCoords[i] = Vertices[i].texCoord;
        }

        return texCoords;
    }
}

