namespace Rasteriser;

using Raylib_cs;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ConstrainedExecution;

public class Window(int x, int y)
{
	public int2 size = new(x, y);
	public float2 centerOffset = new(x / 2, y / 2);
    public object[] locks = new object[x * y];

    public readonly Color[] albedoBuffer = new Color[x * y];
    public readonly float[] depthBuffer = new float[x * y];
    public readonly float3[] normalBuffer = new float3[x * y];

    public void Init()
	{
		Raylib.InitWindow(x, y, "rasteriser");
    }

    public void ClearBuffers()
    {
        Array.Clear(albedoBuffer);
        Array.Fill(depthBuffer, float.PositiveInfinity);
        //Array.Clear(normalBuffer);

        if (locks[0] == null)
        {
            for (int i = 0; i < locks.Length; i++)
            {
                locks[i] = new object();
            }
        }
    }
}

public static class Renderer
{
	public static Window window;
	public static Scene scene = new();

	public static float deltaTime;

    private static Texture2D screenTexture;

	public static void CreateWindow(int x, int y)
	{
        window = new Window(x, y);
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
            scene.Update(deltaTime);

            Raylib.ClearBackground(Color.Black);
            Raylib.BeginDrawing();

            window.ClearBuffers();
            RenderModels();

            unsafe
            {
                fixed (Color* pixels = window.albedoBuffer)
                {
                    Raylib.UpdateTexture(screenTexture, pixels);
                }
            }

            Raylib.DrawTexture(screenTexture, 0, 0, Color.White);

            if (drawFPS) Raylib.DrawFPS(0, 0);

            Raylib.EndDrawing();

			deltaTime = Raylib.GetFrameTime();
        }

		Raylib.CloseWindow();
	}

	private static Color[] DepthToColors()
	{
		Color[] colors = new Color[window.depthBuffer.Length];

		float min = scene.camera.nearPlane;
		float max = scene.camera.farPlane;

        Parallel.For(0, window.depthBuffer.Length, i =>
        {
            int fac = (int)(255 * Support.Remap01(window.depthBuffer[i], min, max));

            if (float.IsInfinity(window.depthBuffer[i])) fac = 0;

            colors[i] = new Color(fac, fac, fac);
        });

		return colors;
	}

    private static Color[] NormalToColors()
    {
        Color[] colors = new Color[window.normalBuffer.Length];

        for (int i = 0; i < window.normalBuffer.Length; i++)
        {
            float3 val = window.normalBuffer[i];

            if (val.x == 0 && val.y == 0 && val.z == 0) colors[i] = Color.Black;
            else colors[i] = new Color(-val.r, -val.g, -val.b);
        }

        return colors;
    }

    private static void RenderModels()
    {
        Parallel.ForEach(scene.models, ProcessModel);

        foreach (Model model in scene.models)
        {
            int triangleCount = model.RasterPoints.Count / 3;

            Parallel.For(0, triangleCount, n =>
            {
                RenderTriangle(model, n);
            });
        }
    }

    private static void RenderTriangle(Model model, int triangleIndex)
    {
        int i = triangleIndex * 3;

        RasterPoint r1 = model.RasterPoints[i + 0];
        RasterPoint r2 = model.RasterPoints[i + 1];
        RasterPoint r3 = model.RasterPoints[i + 2];

        float2 p1 = r1.position;
        float2 p2 = r2.position;
        float2 p3 = r3.position;

        (float2 boundsMin, float2 boundsMax) = Triangle.GetBounds(p1, p2, p3);

        int xMin = Math.Max(0, (int) MathF.Floor(boundsMin.x));
        int yMin = Math.Max(0, (int) MathF.Floor(boundsMin.y));

        int xMax = Math.Min(window.size.x - 1, (int) MathF.Ceiling(boundsMax.x));
        int yMax = Math.Min(window.size.y - 1, (int) MathF.Ceiling(boundsMax.y));

        // early exit if bounds are too small
        if (xMin > xMax || yMin > yMax) return;

        float3 depths = new(r1.depth, r2.depth, r3.depth);
        Matrix3 normals = new(r1.normal, r2.normal, r3.normal);

        //initialise the triangle weights
        Matrix3 weightMatrix = Triangle.GetWeights(p1, p2, p3);

        // weights of the pixel at the topleft of the screen
        float2 pixelOrigin = new float2(xMin + 0.5f, yMin + 0.5f);
        float3 initialWeights = Triangle.GetWeightsAtPoint(pixelOrigin, weightMatrix);

        float3 depthMatrix = Triangle.DepthsFromWeights(depths, weightMatrix);
        float initialDepth = Triangle.GetDepthAtPoint(depths, initialWeights);

        Matrix3 normalMatrix = Triangle.NormalsFromWeights(normals, weightMatrix);
        float3 initialNormal = Triangle.GetNormalAtPoint(normals, initialWeights);

        for (int y = yMin; y < yMax; y++)
        {
            int rowOffset = y * window.size.x;

            float3 weights = initialWeights + (y - yMin) * weightMatrix.col2;
            float depth = initialDepth + (y - yMin) * depthMatrix.y;
            float3 normal = initialNormal + (y - yMin) * normalMatrix.col2;

            for (int x = xMin; x < xMax; x++, weights += weightMatrix.col1, depth += depthMatrix.x, normal += normalMatrix.col1)
            {
                if (!Triangle.IsPointInTriangle(weights)) continue;

                int pixelIndex = rowOffset + x;

                // Thread-safe pixel update
                lock (window.locks[pixelIndex])
                {
                    if (depth >= window.depthBuffer[pixelIndex]) continue;

                    window.depthBuffer[pixelIndex] = depth;
                    window.normalBuffer[pixelIndex] = normal;
                    window.albedoBuffer[pixelIndex] = GetDirectionalLight(pixelIndex);
                }
            }
        }
    }

    private static void ProcessModel(Model model)
    {
        model.RasterPoints.Clear();

        Span<float3> viewPoints = stackalloc float3[3];

        for (int i = 0; i < model.positions.Length; i += 3)
        {
            viewPoints[0] = WorldToView(model.positions[i + 0], model.Transform);
            viewPoints[1] = WorldToView(model.positions[i + 1], model.Transform);
            viewPoints[2] = WorldToView(model.positions[i + 2], model.Transform);

            float clipDepth = scene.camera.nearPlane;

            if (viewPoints[0].z > clipDepth && viewPoints[1].z > clipDepth && viewPoints[2].z > clipDepth)
            {
                AddRasterisedPoint(model, viewPoints[0], i + 0);
                AddRasterisedPoint(model, viewPoints[1], i + 1);
                AddRasterisedPoint(model, viewPoints[2], i + 2);
            }
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Color GetDirectionalLight(int pixelIndex)
    {
        float3 normal = window.normalBuffer[pixelIndex].Normalize();

        float fac = 0.5f * Support.Dot(normal, -scene.sunDirection) + 0.5f;
        fac = Math.Clamp(fac, 0f, 1f);

        return Color.Lerp(Color.Black, Color.White, fac);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static float3 WorldToView(float3 vertexPosition, Transform transform)
    {
        float3 vertexWorldPos = transform.LocalToWorld(vertexPosition);
        float3 vertexViewPos = scene.camera.Transform.WorldToLocal(vertexWorldPos);

        return vertexViewPos;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static float2 ViewToScreen(float3 viewPosition, Transform transform)
    {
        float screenHeight_world = MathF.Tan(scene.camera.fov / 2) * 2;
        float pixelsPerWorldUnit = window.size.y / screenHeight_world / viewPosition.z;

        float2 pixelOffset = pixelsPerWorldUnit * viewPosition.xy;
        float2 vertex_screen = 0.5f * window.size + pixelOffset;
        return vertex_screen;
    }

    private static void AddRasterisedPoint(Model model, float3 viewPoint, int vertIndex)
    {
        model.RasterPoints.Add(new RasterPoint()
        {
            depth = viewPoint.z,
            position = ViewToScreen(viewPoint, model.Transform),
            texCoord = model.texCoords[vertIndex],
            normal = model.normals[vertIndex],
        });
    }
}
