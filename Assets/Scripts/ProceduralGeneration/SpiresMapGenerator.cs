//using System.ComponentModel;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class SpiresMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float noiseResolution = 0.05f;

    [Header("Base")]
    [SerializeField] private float baseHeight = 0.2f;
    [SerializeField] private AnimationCurve baseTerraceCurve;

    [Header("Spires")]
    [SerializeField] private float largeSpireAvgRadius = 0.5f;
    [SerializeField] private float largeSpireNoiseResolution = 0.03f;
    [SerializeField] private AnimationCurve spireWitherCurve;
    [SerializeField] private AnimationCurve spireBreakageCurve;
    [SerializeField] private float spireBreakageResolution = 0.1f;
    [SerializeField] private float spireWitherResolution = 0.1f;
    [SerializeField] private float spireWitherThreshold = 0.5f;
    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int d = depth + 1;
        int totalVoxels = w * h * d;
        int curveResolution = h;

        NativeArray<bool> heightMapRaw = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> heightMapCleaned = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<float> witherCurveBaked = ArrayUtility.BakeCurveToNativeArray(spireWitherCurve, curveResolution);
        NativeArray<float> terraceCurveBaked = ArrayUtility.BakeCurveToNativeArray(baseTerraceCurve, curveResolution);
        NativeArray<float> breakageCurveBaked = ArrayUtility.BakeCurveToNativeArray(spireBreakageCurve, curveResolution);

        GenerateBaseSpireMapJob baseMapJob = new GenerateBaseSpireMapJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            noiseRes = RandomizerUtillity.RandomizeFloat(noiseResolution, 0.01f, seed),
            spireAvgRadius = RandomizerUtillity.RandomizeFloat(largeSpireAvgRadius, 0.1f, seed),
            spireNoiseRes = RandomizerUtillity.RandomizeFloat(largeSpireNoiseResolution, 0.01f, seed),
            baseMaxHeight = RandomizerUtillity.RandomizeFloat(baseHeight, 0.02f, seed),
            baseTerraceCurveSamples = terraceCurveBaked,
            heightMap = heightMapRaw
        };
        JobHandle baseHandle = baseMapJob.Schedule(totalVoxels, 64);

        DetailSpireMapJob detailJob = new DetailSpireMapJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            witherCurveSamples = witherCurveBaked,
            breakageCurveSamples = breakageCurveBaked,
            witherRes = RandomizerUtillity.RandomizeFloat(spireWitherResolution, 0.01f, seed),
            witherThreshold = RandomizerUtillity.RandomizeFloat(spireWitherThreshold, 0.05f, seed),
            breakageRes = RandomizerUtillity.RandomizeFloat(spireBreakageResolution, 0.01f, seed),
            heightMap = baseMapJob.heightMap
        };
        JobHandle detailHandle = detailJob.Schedule(totalVoxels, 64, baseHandle);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            Depth = d,
            inputHeights = detailJob.heightMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64, detailHandle).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

        heightMapRaw.Dispose();
        witherCurveBaked.Dispose();
        terraceCurveBaked.Dispose();
        breakageCurveBaked.Dispose();
    }
}

[BurstCompile]
public struct GenerateBaseSpireMapJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public float noiseRes;
    public float baseMaxHeight;
    public float spireNoiseRes;
    public float spireAvgRadius;
    [ReadOnly] public NativeArray<float> baseTerraceCurveSamples;
    public NativeArray<bool> heightMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        //Create Map Base
        float currentHeight = noise.cnoise(new float2(x, z) * noiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));

        int curveIndex = (int)math.clamp(currentHeight * baseTerraceCurveSamples.Length - 1, 0, baseTerraceCurveSamples.Length - 1);
        currentHeight = baseTerraceCurveSamples[curveIndex] * baseMaxHeight;

        float heightPercent = (float)y / (float)(Height);

        heightMap[index] = (heightPercent < currentHeight || y <= 1);


        //Create Spires
        float spireDistribution = noise.cnoise(new float2(x, z) * spireNoiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));
        float spirePointThreshold = 1f - spireAvgRadius;
        spireDistribution = (spireDistribution > spirePointThreshold) ? 1f : 0f;

        if (spireDistribution == 1f)
        {
            heightMap[index] = true;
        }
        
    }
}

[BurstCompile]
public struct DetailSpireMapJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public float witherRes;
    public float witherThreshold;
    public float breakageRes;
    [ReadOnly] public NativeArray<float> witherCurveSamples;
    [ReadOnly] public NativeArray<float> breakageCurveSamples;
    public NativeArray<bool> heightMap;

    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height);

        //Wither spires
        float currentHeight = noise.snoise(new float3(x, y, z) * witherRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));

        int witherCurveIndex = (int)math.clamp(heightPercent * witherCurveSamples.Length - 1, 0, witherCurveSamples.Length - 1);
        currentHeight *= witherCurveSamples[witherCurveIndex];

        if (heightMap[index] && currentHeight >= witherThreshold)
        {
            heightMap[index] = false;
        }

        //Break spire tops
        float2 rawCellularNoise = noise.cellular(new float3(x, y, z) * breakageRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float breakageMap = rawCellularNoise.y - rawCellularNoise.x;

        int breakageCurveIndex = (int)math.clamp(heightPercent * breakageCurveSamples.Length - 1, 0, breakageCurveSamples.Length - 1);
        float breakageThreshold = breakageCurveSamples[breakageCurveIndex];

        if (breakageMap < breakageThreshold && heightMap[index])
        {
            heightMap[index] = false;
        }
    }
}
