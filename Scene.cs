namespace Rasteriser;

using Raylib_cs;

public class Camera(float fov)
{
    public Transform Transform = new();
    public float nearPlane = 0.01f;
    public float farPlane = 10f;
    public float fov = fov * MathF.Tau / 360f;
    
    public float walkSpeed = 2f;
    public float turnSpeed = 1f;
}

public class Scene
{
	public Model[] models;
    public Camera camera = new(60f);

	public float3 sunDirection = new(0f, -1f, 0f);
	public float sunStrength = 1f;

    public void Update(float deltaTime)
    {
        (int2 translation, int2 rotation) = GetInput();
        MoveCamera(translation, rotation, deltaTime);
    }

    private (int2, int2) GetInput()
    {
        int2 translation = new();
        int2 rotation = new();

        // translation; x=left/right, y=front/back
        if (Raylib.IsKeyDown(KeyboardKey.D)) translation.x = 1;
        else if (Raylib.IsKeyDown(KeyboardKey.A)) translation.x = -1;

        if (Raylib.IsKeyDown(KeyboardKey.W)) translation.y = 1;
        else if (Raylib.IsKeyDown(KeyboardKey.S)) translation.y = -1;

        // rotation; x=yaw, y=pitch
        if (Raylib.IsKeyDown(KeyboardKey.Right)) rotation.x = 1;
        else if (Raylib.IsKeyDown(KeyboardKey.Left)) rotation.x = -1;

        if (Raylib.IsKeyDown(KeyboardKey.Up)) rotation.y = 1;
        else if (Raylib.IsKeyDown(KeyboardKey.Down)) rotation.y = -1;

        return (translation, rotation);
    }

    private void MoveCamera(int2 translation, int2 rotation, float deltaTime)
    {
        camera.Transform.rotation += rotation.y * deltaTime * camera.turnSpeed * camera.Transform.right;
        camera.Transform.rotation += rotation.x * deltaTime * camera.turnSpeed * camera.Transform.up;

        camera.Transform.position += translation.x * deltaTime * camera.walkSpeed * camera.Transform.right;
        camera.Transform.position += translation.y * deltaTime * camera.walkSpeed * camera.Transform.forward;
        camera.Transform.position.y = 0;

        camera.Transform.UpdateBasisVectors();
    }
}
