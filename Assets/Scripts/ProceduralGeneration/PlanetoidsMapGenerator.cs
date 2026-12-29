using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class PlanetoidsMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
    [SerializeField] private int noiseScale = 25;

    [Header("Planet Shells")]
    [SerializeField] private float planetResolution = 0.05f;
    [SerializeField] private float planetBreakageResolution = 0.2f;
    [SerializeField] private float planetBreakageThreshold = 0.5f;

    [Header("Planet Insides")]
    [SerializeField] private float planetInnerResolution = 0.1f;

    [Header("Debris")]
    [SerializeField] private float debrisNoiseResolution = 0.1f;
    [SerializeField] private float debrisClusterResolution = 0.04f;
    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int d = depth + 1;
        int totalVoxels = w * h * d;

        NativeArray<bool> heightMapRaw = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> heightMapCleaned = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> insidesMap = new NativeArray<bool>(totalVoxels, Allocator.TempJob);

        GeneratePlanetsJob planetsJob = new GeneratePlanetsJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            planetRes = RandomizerUtillity.RandomizeFloat(planetResolution, 0.003f, seed),
            breakageRes = RandomizerUtillity.RandomizeFloat(planetBreakageResolution, 0.02f, seed),
            breakageThreshold = RandomizerUtillity.RandomizeFloat(planetBreakageThreshold, 0.02f, seed),
            planetInsidesMap = insidesMap,
            heightMap = heightMapRaw
        };
        JobHandle baseHandle = planetsJob.Schedule(totalVoxels, 64);

        DetailPlanetsJob detailJob = new DetailPlanetsJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            planetInnerRes = RandomizerUtillity.RandomizeFloat(planetInnerResolution, 0.02f, seed),
            debrisClusterRes = RandomizerUtillity.RandomizeFloat(debrisClusterResolution, 0.01f, seed),
            debrisNoiseRes = RandomizerUtillity.RandomizeFloat(debrisNoiseResolution, 0.01f, seed),
            planetInsidesMap = planetsJob.planetInsidesMap,
            outputMap = planetsJob.heightMap
        };
        JobHandle detailHandle = detailJob.Schedule(totalVoxels, 64, baseHandle);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            Depth = d,
            inputHeights = detailJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64, detailHandle).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

        insidesMap.Dispose();
        heightMapRaw.Dispose();

    }
}

[BurstCompile]
public struct GeneratePlanetsJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public float planetRes;
    public float breakageRes;
    public float breakageThreshold;
    [WriteOnly] public NativeArray<bool> planetInsidesMap;
    public NativeArray<bool> heightMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        // Create Planet Shells
        float2 planetOuterMapRaw = noise.cellular(new float3(x, y ,z) * planetRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float planetOuterMap = planetOuterMapRaw.x;
        float outerThreshold = 0.35f;
        float innerThreshold = 0.3f;

        heightMap[index] = (planetOuterMap < outerThreshold && planetOuterMap > innerThreshold);
   

        planetInsidesMap[index] = (planetOuterMap < innerThreshold);


        // Break Planet Shells
        float shellBreakageMap = noise.cnoise(new float3(x, y, z) * breakageRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        if (shellBreakageMap > breakageThreshold && heightMap[index])
        {
            heightMap[index] = false;
        }
    }
}

[BurstCompile]
public struct DetailPlanetsJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public float planetInnerRes;
    public float debrisClusterRes;
    public float debrisNoiseRes;
    [ReadOnly] public NativeArray<bool> planetInsidesMap;
    [WriteOnly] public NativeArray<bool> outputMap;
    
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        // Add rock formations inside Planets
        if (planetInsidesMap[index])
        {
            float2 planetInnerMapRaw = noise.cellular(new float3(x, y ,z) * planetInnerRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
            float planetInnerMap = planetInnerMapRaw.y * planetInnerMapRaw.x;
            if (planetInnerMap > 0.4f)
            {
                outputMap[index] = true;
            }
        }
        

        // Add floating debris
        if (!planetInsidesMap[index])
        {
            float clusterMap = noise.cnoise(new float3(x, y, z) * debrisClusterRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
            clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
            float debrisMap = noise.snoise(new float3(x, y, z) * debrisNoiseRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
            debrisMap *= clusterMap;
            if (debrisMap > 0.6f)
            {
                outputMap[index] = true;
            }
        }
        
    }
}