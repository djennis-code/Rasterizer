namespace Rasteriser;

using Raylib_cs;

public class Texture
{   
    public int width;
    public int height;

    public float3[] data;

    public static unsafe Texture Load(string path)
    {
        Texture texture = new();

        Image image = Raylib.LoadImage(path);
        texture.width = image.Width; 
        texture.height = image.Height;

        Color* colors = Raylib.LoadImageColors(image);

        int size = texture.width * texture.height;
        texture.data = new float3[size];

        for (int i = 0; i < size; i++)
        {
            Color col = colors[i];
            texture.data[i] = (1f / 255f) * new float3(col.R, col.G, col.B);
        }

        Raylib.UnloadImageColors(colors);
        Raylib.UnloadImage(image);

        return texture;
    }

    public float3 Sample(float2 uv)
    {
        if (data == null) 
        {
            return new float3(1, 0, 1);
        }

        //nearest neighbour sampling
        int2 texCoord = uv * new int2(width, height);
        int pixelIndex = texCoord.y * width + texCoord.x;
        int index = Math.Clamp(pixelIndex, 0, width * height - 1);

        return data[index];
    }
}
