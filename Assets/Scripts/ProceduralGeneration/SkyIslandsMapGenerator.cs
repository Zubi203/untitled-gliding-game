using NUnit.Framework;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using UnityEngine;
using Unity.Mathematics;

public class SkyIslandsMapGenerator : MapGenerator
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float islandNoiseResolution = 0.05f;
    [SerializeField] private float islandDensityResolution = 0.02f;

    [Header("Island Bottom")]
    [SerializeField] private float islandBottomResolution = 0.2f;

    [Header("Island Top")]
    [SerializeField] private int terraceSteps = 15;

    [Header("Debris")]
    [SerializeField] private float debrisNoiseResolution = 0.2f;
    [SerializeField] private float debrisClusterResolution = 0.05f;

    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int h = height + 1;
        int w = width + 1;
        int totalVoxels = w * h * w;
        int totalColumns = w * w;

        NativeArray<float> heightMapRaw = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapTerraced = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapDetailed = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapCleaned = new NativeArray<float>(totalVoxels, Allocator.TempJob);


        GenerateIslandBasesJob islandBasesJob = new GenerateIslandBasesJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            islandNoiseRes = RandomizerUtillity.RandomizeFloat(islandNoiseResolution, 0.02f, seed),
            islandDensityRes = RandomizerUtillity.RandomizeFloat(islandDensityResolution, 0.01f, seed),
            outputMap = heightMapRaw  
        };
        islandBasesJob.Schedule(totalVoxels, 64).Complete();


        TerraceTerrainJob terraceJob = new TerraceTerrainJob
        {
            Height = h,
            Width = w,
            inputMap = islandBasesJob.outputMap,
            outputMap = heightMapTerraced,
            totalSteps = RandomizerUtillity.RandomizeInt(terraceSteps, 3, seed)
        };
        terraceJob.Schedule(totalColumns, 64).Complete();


        DetailIslandsJob detailJob = new DetailIslandsJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            islandBottomRes = RandomizerUtillity.RandomizeFloat(islandBottomResolution, 0.05f, seed),
            debrisClusterRes = RandomizerUtillity.RandomizeFloat(debrisClusterResolution, 0.01f, seed),
            debrisNoiseRes = RandomizerUtillity.RandomizeFloat(debrisNoiseResolution, 0.02f, seed),
            inputMap = terraceJob.outputMap,
            outputMap = heightMapDetailed
        };
        detailJob.Schedule(totalVoxels, 64).Complete();


        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Width = w,
            Height = h,
            inputHeights = detailJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, w, noiseScale);

        heightMapRaw.Dispose();
        heightMapDetailed.Dispose();
        heightMapTerraced.Dispose();

    }
}

[BurstCompile]
public struct GenerateIslandBasesJob: IJobParallelFor
{
    public uint randomSeed;
    public int Width;
    public int Height;
    public float islandDensityRes;
    public float islandNoiseRes;
    public NativeArray<float> outputMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        if (y >= Height - 1 || y <= 1)
        {
            outputMap[index] = 1f;
        }

        float islandDensityMap = noise.cnoise(new float3(x, y ,z) * islandDensityRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        islandDensityMap = (islandDensityMap > 0.3f) ? 1f : 0f;
        float2 islandMapRaw = noise.cellular(new float3(x, 0f, z) * islandNoiseRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float islandMap = islandMapRaw.y - islandMapRaw.x;
        islandMap *= islandDensityMap;
        if (islandMap > 0.2f)
        {
            outputMap[index] = 0f;
        }
        else
        {
            outputMap[index] = 1f;
        }
    }
}

[BurstCompile]
public struct DetailIslandsJob: IJobParallelFor
{
    public uint randomSeed;
    public int Width;
    public int Height;
    public float debrisClusterRes;
    public float debrisNoiseRes;
    public float islandBottomRes;
    [ReadOnly] public NativeArray<float> inputMap;
    [WriteOnly] public NativeArray<float> outputMap;

    public void Execute(int index)
    {
        outputMap[index] = inputMap[index];

        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        if (y == 0)
        {
            outputMap[index] = 1f;
            return;
        }

        // Add pointy rocks to island bottoms

        float maxHeightPercent;
        if (inputMap[ConvertToFlatIndex(x, y, z)] == 0f && inputMap[ConvertToFlatIndex(x, y - 1, z)] == 1f)
        {
            maxHeightPercent = (float)y / (float)(Height + 1);
        }
        else
        {
            maxHeightPercent = 0;
        }

        if (maxHeightPercent != 0)
        {
            float2 islandBottomMap = noise.cellular(new float3(x, 0f, z) * islandBottomRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
            float islandBottoms = islandBottomMap.y - islandBottomMap.x;

            if (islandBottoms > 0.1f)
            {
                float minHeightPercent = math.clamp(maxHeightPercent - (islandBottoms * 0.5f), 0f, 1f);
                float heightPercent = (float)y / (float)(Height + 1);
                if (heightPercent > minHeightPercent && heightPercent < maxHeightPercent)
                {
                    outputMap[index] = 0f;
                }
            }
        }
        

        // Add floating debris

        float clusterMap = noise.cnoise(new float3(x, y, z) * debrisClusterRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
        float debrisMap = noise.snoise(new float3(x, y, z) * debrisNoiseRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        debrisMap *= clusterMap;
        if (debrisMap > 0.5f)
        {
            outputMap[index] = 0f;
        }
    }
    private int ConvertToFlatIndex(int x, int y, int z)
    {
        return x + Width * (y + Height * z);
    }
}

[BurstCompile]
public struct TerraceTerrainJob: IJobParallelFor
{
    public int Width;
    public int Height;
    public int totalSteps;

    [NativeDisableParallelForRestriction]
    [ReadOnly] public NativeArray<float> inputMap;

    [NativeDisableParallelForRestriction]
    [WriteOnly] public NativeArray<float> outputMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int z = index / Width;

        int stepHeight = Height / totalSteps;

        for (int y = 0; y < Height; y++)
        {
            int flatIdx = ConvertToFlatIndex(x, y, z);
            outputMap[flatIdx] = inputMap[flatIdx];
        }

        for (int y = 0; y < Height - 1; y++)
        {
            if (inputMap[ConvertToFlatIndex(x, y, z)] == 0f && inputMap[ConvertToFlatIndex(x, y + 1, z)] == 1f)
            {
                int targetY = (y / stepHeight) * stepHeight;

                for (int carveY = y; carveY > targetY; carveY--)
                {
                    int carveIdx = ConvertToFlatIndex(x, carveY, z);
                    if (inputMap[carveIdx] == 1f) break;
                    outputMap[carveIdx] = 1f;
                }
            }
        }

        
    }

    private int ConvertToFlatIndex(int x, int y, int z)
    {
        return x + Width * (y + Height * z);
    }
}