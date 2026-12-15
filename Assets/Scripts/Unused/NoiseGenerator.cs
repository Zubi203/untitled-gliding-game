using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Jobs;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;

public static class NoiseGenerator
{
    public static float SimplexNoise3D(Vector3 coords, float resolution = 1f)
    {
        NativeArray<float> returnValue = new NativeArray<float>(1, Allocator.TempJob);

        SimplexNoise3DJob simplexNoise3DJob = new SimplexNoise3DJob
        {
            coordinates = new float3(coords.x, coords.y, coords.z),
            noiseResolution = resolution,
            returnVal = returnValue
        };
        simplexNoise3DJob.Schedule().Complete();
        float result = simplexNoise3DJob.returnVal[0];
        returnValue.Dispose();
        return result;
    }

    public static float SimplexNoise2D(Vector2 coords, float resolution = 1f)
    {
        NativeArray<float> returnValue = new NativeArray<float>(1, Allocator.TempJob);

        SimplexNoise2DJob simplexNoise2DJob = new SimplexNoise2DJob
        {
            coordinates = new float2(coords.x, coords.y),
            noiseResolution = resolution,
            returnVal = returnValue
        };
        simplexNoise2DJob.Schedule().Complete();
        float result = simplexNoise2DJob.returnVal[0];
        returnValue.Dispose();
        return result;
    }

    public static float PerlinNoise3D(Vector3 coords, float resolution = 1f)
    {
        NativeArray<float> returnValue = new NativeArray<float>(1, Allocator.TempJob);

        PerlinNoise3DJob perlinNoise3DJob = new PerlinNoise3DJob
        {
            coordinates = new float3(coords.x, coords.y, coords.z),
            noiseResolution = resolution,
            returnVal = returnValue
        };
        perlinNoise3DJob.Schedule().Complete();
        float result = perlinNoise3DJob.returnVal[0];
        returnValue.Dispose();
        return result;
    }

    public static float PerlinNoise2D(Vector2 coords, float resolution = 1f)
    {
        NativeArray<float> returnValue = new NativeArray<float>(1, Allocator.TempJob);

        PerlinNoise2DJob perlinNoise2DJob = new PerlinNoise2DJob
        {
            coordinates = new float2(coords.x, coords.y),
            noiseResolution = resolution,
            returnVal = returnValue
        };
        perlinNoise2DJob.Schedule().Complete();
        float result = perlinNoise2DJob.returnVal[0];
        returnValue.Dispose();
        return result;
    }

    public static Vector2 CellularNoise3D(Vector3 coords, float resolution = 1f)
    {
        NativeArray<float2> returnValue = new NativeArray<float2>(1, Allocator.TempJob);

        CellularNoiseJob cellularNoiseJob = new CellularNoiseJob
        {
            coordinates = new float3(coords.x, coords.y, coords.z),
            noiseResolution = resolution,
            returnVal = returnValue
        };
        cellularNoiseJob.Schedule().Complete();
        Vector2 result = cellularNoiseJob.returnVal[0];
        returnValue.Dispose();
        return result;
    }
}

[BurstCompile]
public struct SimplexNoise3DJob: IJob
{
    public float3 coordinates;
    public float noiseResolution;
    public NativeArray<float> returnVal;

    public void Execute()
    {
        returnVal[0] = noise.snoise(coordinates * noiseResolution);
    }
}

[BurstCompile]
public struct PerlinNoise3DJob: IJob
{
    public float3 coordinates;
    public float noiseResolution;
    public NativeArray<float> returnVal;

    public void Execute()
    {
        returnVal[0] = noise.cnoise(coordinates * noiseResolution);
    }
}

[BurstCompile]
public struct SimplexNoise2DJob: IJob
{
    public float2 coordinates;
    public float noiseResolution;
    public NativeArray<float> returnVal;

    public void Execute()
    {
        returnVal[0] = noise.snoise(coordinates * noiseResolution);
    }
}

[BurstCompile]
public struct PerlinNoise2DJob: IJob
{
    public float2 coordinates;
    public float noiseResolution;
    public NativeArray<float> returnVal;

    public void Execute()
    {
        returnVal[0] = noise.cnoise(coordinates * noiseResolution);
    }
}

[BurstCompile]
public struct CellularNoiseJob: IJob
{
    public float3 coordinates;
    public float noiseResolution;
    public NativeArray<float2> returnVal;

    public void Execute()
    {
        returnVal[0] = noise.cellular(coordinates * noiseResolution);
    }
}
