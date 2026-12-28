namespace Rasteriser;

public static class Program
{
    static float3 position = new(0f, 0.0f, 5f);
    static float3 scale = new(1f, 1f, 1f);
    static float3 rotation = new(3.14f, 0f, 0f);

    static Scene scene = new();

    public static int Main()
    {
        Renderer.CreateWindow(1200, 800);

        Mesh mesh = ObjectParser.LoadOBJ("../../../models/dragonLowRes.obj");
        Model model = Model.FromMesh(mesh);

        model.Transform.Set(position, rotation, scale);

        //model.GetRandomColors();
        //model.PrintInfo();

        scene.sunDirection = new float3(-1, -1, -1).Normalize();
        scene.models = [model];
        Renderer.scene = scene;

        Renderer.Display(true);

        return 0;
    }
}