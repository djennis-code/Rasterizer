
using System.Globalization;
using System.Runtime.InteropServices;

namespace Rasteriser;

public static class ObjectParser
{
    public static Mesh LoadOBJ(string objPath)
    {
        string file = File.ReadAllText(objPath);

        List<float3> positions = new();
        List<float3> normals = new();
        List<float2> texCoords = new();
        List<Vertex> vertices = new();

        foreach (string line in file.Split('\n'))
        {
            if (line.StartsWith("v "))
            {
                float[] coords = line[2..].Split(" ").Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                positions.Add(new float3(coords[0], coords[1], coords[2]));
            }

            if (line.StartsWith("vn "))
            {
                float[] vector = line[3..].Split(" ").Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                normals.Add(new float3(vector[0], vector[1], vector[2]));
            }

            if (line.StartsWith("vt "))
            {
                float[] coords = line[3..].Split(" ").Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                texCoords.Add(new float2(coords[0], coords[1]));
            }

            if (line.StartsWith("f "))
            {
                Vertex vertex1 = new();
                Vertex vertex2 = new();
                Vertex vertex3 = new();

                String[] triangleInfo = line[2..].Split(" ");
                int[] facePositionIndices = new int[triangleInfo.Length];
                int[] faceTextureIndices = new int[triangleInfo.Length];
                int[] faceNormalIndices = new int[triangleInfo.Length];

                for (int i = 0; i < triangleInfo.Length; i++)
                {
                    facePositionIndices[i] = int.Parse(triangleInfo[i].Split("/")[0]);
                    faceTextureIndices[i] = int.Parse(triangleInfo[i].Split("/")[1]);
                    faceNormalIndices[i] = int.Parse(triangleInfo[i].Split("/")[2]);
                }

                vertex1.position = positions[facePositionIndices[0] - 1];
                vertex1.normal = normals[faceNormalIndices[0] - 1];
                vertex1.texCoord = texCoords[faceTextureIndices[0] - 1];

                for (int j = 1; j < facePositionIndices.Length - 1; j++)
                {
                    vertex2.position = positions[facePositionIndices[j + 0] - 1];
                    vertex3.position = positions[facePositionIndices[j + 1] - 1];

                    vertex2.normal = normals[faceNormalIndices[j + 0] - 1];
                    vertex3.normal = normals[faceNormalIndices[j + 1] - 1];

                    vertex2.texCoord = texCoords[faceTextureIndices[j + 0] - 1];
                    vertex3.texCoord = texCoords[faceTextureIndices[j + 1] - 1];

                    vertices.Add(vertex1);
                    vertices.Add(vertex2);
                    vertices.Add(vertex3);
                }
            }
        }
        Mesh mesh = new(vertices.ToArray());

        return mesh;
    }
}
