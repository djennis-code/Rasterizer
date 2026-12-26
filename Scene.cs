namespace Rasteriser;

using Raylib_cs;

public class Camera(float fov)
{
    public Transform transform = new();
    public float nearPlane = 1f;
    public float farPlane = 10f;
    public float fov = fov * MathF.Tau / 360f;
}

public class Scene
{
	public Model[] models;
    public Camera camera = new(60f);

	public float3 sunDirection = new(0f, -1f, 0f);
	public float sunStrength = 1f;
}
