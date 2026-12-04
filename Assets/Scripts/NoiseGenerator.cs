using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Jobs;

public static class NoiseGenerator
{
    public static float SimplexNoise3D(Vector3 coords, float resolution = 1f)
    {
        return noise.snoise(new float3(coords.x, coords.y, coords.z) * resolution);
    }

    public static float PerlinNoise3D(Vector3 coords, float resolution = 1f)
    {
        return noise.cnoise(new float3(coords.x, coords.y, coords.z) * resolution);
    }

    public static Vector2 CellularNoise3D(Vector3 coords, float resolution = 1f)
    {
        return noise.cellular(new float3(coords.x, coords.y, coords.z) * resolution);
    }
}
