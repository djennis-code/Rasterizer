namespace Rasteriser;

using Raylib_cs;
using System.Reflection.Metadata.Ecma335;

public class Window(int x, int y)
{
	public int2 size = new(x, y);
	public float2 centerOffset = new(x / 2, y / 2);

	public void Init()
	{
		Raylib.InitWindow(x, y, "rasteriser");
	}
}

public static class Renderer
{
	public static Window window;
	public static Scene scene = new();

	public static float deltaTime;

    private static Color[] albedoBuffer;
    private static float[] depthBuffer;
    private static float3[] normalBuffer;
    private static Texture2D screenTexture;

	public static void CreateWindow(int x, int y)
	{
		window = new Window(x, y);
		albedoBuffer = new Color[x * y];
		depthBuffer = new float[x * y];
        normalBuffer = new float3[x * y];
    }

	public static void Display(bool drawFPS)
	{
		window.Init();

        Image image = Raylib.GenImageColor(
            window.size.x,
            window.size.y,
            Color.Black
        );

        screenTexture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);

        while (!Raylib.WindowShouldClose())
		{
			GetInput();

            Raylib.ClearBackground(Color.Black);
            Raylib.BeginDrawing();

			RenderModels();

			unsafe
			{
                fixed (Color* pixels = albedoBuffer)
				{
					Raylib.UpdateTexture(screenTexture, pixels);
				}
			}

			Raylib.DrawTexture(screenTexture, 0, 0, Color.White);

			if (drawFPS) Raylib.DrawFPS(0, 0);

            Raylib.EndDrawing();

			deltaTime = Raylib.GetFrameTime();
			//Console.WriteLine(deltaTime);
        }

		Raylib.CloseWindow();
	}

	private static void GetInput()
	{
		const float turnSpeed = 1e-2f;

		for (int i  = 0; i < scene.models.Length; i++)
		{
			Model model = scene.models[i];

			if (Raylib.IsKeyDown(KeyboardKey.Left)) model.transform.rotation.y -= turnSpeed;
            else if (Raylib.IsKeyDown(KeyboardKey.Right)) model.transform.rotation.y += turnSpeed;

			if (Raylib.IsKeyDown(KeyboardKey.Up)) model.transform.rotation.x -= turnSpeed;
            else if (Raylib.IsKeyDown(KeyboardKey.Down)) model.transform.rotation.x += turnSpeed;
        }
	}

	private static Color[] FloatsToColors(float[] values)
	{
		Color[] colors = new Color[values.Length];

		float min = scene.camera.nearPlane;
		float max = scene.camera.farPlane;

        for (int i = 0; i < values.Length; i++)
		{
			int fac = (int) (255 * Support.Remap01(values[i], min, max));

			if (float.IsInfinity(values[i])) fac = 0;

			fac = Math.Clamp(fac, 0, 255);
			colors[i] = new Color(fac, fac, fac);
		}

		return colors;
	}

    private static Color[] FloatsToColors(float3[] values)
    {
        Color[] colors = new Color[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            float3 val = values[i];

            if (val.x == 0 && val.y == 0 && val.z == 0) colors[i] = Color.Black;
            else colors[i] = new Color(val.r, val.g, val.b);
        }

        return colors;
    }

    public static void RenderModels()
    {
        Array.Fill(albedoBuffer, Color.Black);
        Array.Fill(depthBuffer, float.PositiveInfinity);
        Array.Fill(normalBuffer, new float3());

        foreach (Model model in scene.models)
        {
            model.SortTrisByDepth();

            foreach (Triangle triangle in model.triangles)
            {
                RenderTriangle(triangle, model.transform, scene.camera);
            }
        }
    }

    private static void RenderTriangle(Triangle tri, Transform transform, Camera camera)
    {
        tri.Transform(transform);

        Triangle2D triangle = FlattenTriangle(tri, camera);
        triangle.GetBounds();

        int xMin = Math.Max(0, (int) MathF.Floor(triangle.boundsMin.x));
        int yMin = Math.Max(0, (int) MathF.Floor(triangle.boundsMin.y));

        int xMax = Math.Min(window.size.x - 1, (int) MathF.Ceiling(triangle.boundsMax.x));
        int yMax = Math.Min(window.size.y - 1, (int) MathF.Ceiling(triangle.boundsMax.y));

        if (xMin > xMax || yMin > yMax)
            return;

        // initialise the triangle weights
        triangle.GetWeights();

        // weights of the pixel at the topleft of the screen
        float3 initialWeights = triangle.GetWeightsAtPoint(
            new float2(xMin + 0.5f, yMin + 0.5f)
        );

        float3 stepX = triangle.weightStepX;
        float3 stepY = triangle.weightStepY;

        Parallel.For(yMin, yMax, y =>
        {
            int rowOffset = y * window.size.x;

            float3 weights = initialWeights + (y - yMin) * stepY;

            for (int x = xMin; x < xMax; x++, weights += stepX)
            {
                if (!triangle.IsPointInTriangle(weights)) continue;
                
                int pixelIndex = rowOffset + x;

                float depth = depthBuffer[pixelIndex];
                float newDepth = triangle.GetDepthAtPoint(weights);

                if (newDepth > depth) continue;

                float3 normal = triangle.GetNormalAtPoint(tri, weights);

                depthBuffer[pixelIndex] = newDepth;
                normalBuffer[pixelIndex] = normal;
                albedoBuffer[pixelIndex] = Color.Lerp(Color.Black, tri.col, GetDirectionalLight(normal));
            }
        });
    }

    private static Triangle2D FlattenTriangle(Triangle tri, Camera camera)
    {
        float3 vertex1 = WorldToScreen(tri.vertex1.position, camera);
        float3 vertex2 = WorldToScreen(tri.vertex2.position, camera);
        float3 vertex3 = WorldToScreen(tri.vertex3.position, camera);

        return new Triangle2D(vertex1, vertex2, vertex3);
    }

    private static float3 WorldToScreen(float3 vertex, Camera camera)
    {
        float3 cameraVertex = vertex - camera.transform.position;

        float cameraWorldHeight = MathF.Tan(camera.fov * 0.5f) * 2f;
        float pixelsPerWorldUnit = window.size.y / cameraWorldHeight / cameraVertex.z;

        float2 pixelOffset = new float2(pixelsPerWorldUnit * cameraVertex.x, pixelsPerWorldUnit * cameraVertex.y);
        float2 screenPos = pixelOffset + new float2(0.5f * window.size.x, 0.5f * window.size.y);

        return new float3(screenPos.x, screenPos.y, cameraVertex.z);
    }

    private static float GetDirectionalLight(float3 normal)
    {
        float intensity = Support.Dot(normal, scene.sunDirection) * scene.sunStrength;

        return intensity * 0.5f + 0.5f;
    }

    private static float GetGlobalLight()
    {
        return 1f;
    }
}
