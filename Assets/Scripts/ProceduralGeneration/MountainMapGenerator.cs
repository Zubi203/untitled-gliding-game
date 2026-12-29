using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class MountainMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float noiseResolution = 0.1f;
    [SerializeField] private float mountainResolution = 0.07f;
    [SerializeField] private float mountainHeightMultiplier = 3f;
    [SerializeField] private float caveResolution = 0.1f;
    [SerializeField] private AnimationCurve caveDensityCurveX;
    [SerializeField] private AnimationCurve caveDensityCurveY;
    [SerializeField] private int terraceSteps = 17;
    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int d = depth + 1;
        int totalVoxels = w * h * d;
        int totalColumns = w * d;
        int curveResolution = 256;

        NativeArray<bool> heightMapRaw = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> heightMapTerraced = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> heightMapCleaned = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<float> caveDensityCurveXBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveX, curveResolution);
        NativeArray<float> caveDensityCurveYBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveY, curveResolution);

        GenerateMountainsJob terrainJob = new GenerateMountainsJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            noiseRes = RandomizerUtillity.RandomizeFloat(noiseResolution, 0.01f, seed),
            mountainHeightFactor = RandomizerUtillity.RandomizeFloat(mountainHeightMultiplier, 0.2f, seed),
            mountainNoiseRes = RandomizerUtillity.RandomizeFloat(mountainResolution, 0.005f, seed),
            caveRes = RandomizerUtillity.RandomizeFloat(caveResolution, 0.02f, seed),
            caveDensityCurveXSamples = caveDensityCurveXBaked,
            caveDensityCurveYSamples = caveDensityCurveYBaked,
            heightMap = heightMapRaw
        };
        JobHandle terrainHandle = terrainJob.Schedule(totalVoxels, 64);

        TerraceTerrainJob terraceJob = new TerraceTerrainJob
        {
            Width = w,
            Height = h,
            totalSteps = RandomizerUtillity.RandomizeInt(terraceSteps, 5, seed),
            inputMap = terrainJob.heightMap,
            outputMap = heightMapTerraced
        };
        JobHandle terraceHandle = terraceJob.Schedule(totalColumns, 64, terrainHandle);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            Depth = d,
            inputHeights = terraceJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64, terraceHandle).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

        heightMapRaw.Dispose();
        heightMapTerraced.Dispose();
        caveDensityCurveXBaked.Dispose();
        caveDensityCurveYBaked.Dispose();

    }
    
}

[BurstCompile]
public struct GenerateMountainsJob: IJobParallelFor
{
    public uint randomSeed;
    public int Width;
    public int Height;
    public float noiseRes;
    public float mountainNoiseRes;
    public float mountainHeightFactor;
    public float caveRes;
    [ReadOnly] public NativeArray<float> caveDensityCurveXSamples;
    [ReadOnly] public NativeArray<float> caveDensityCurveYSamples;
    public NativeArray<bool> heightMap;

    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height);

        // Create Base
        float minBaseHeight = 0.05f;
        float maxBaseHeight = 0.4f;
        float rawHeight = noise.cnoise(new float2(x, z) * noiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));
        float currentHeight = rawHeight * maxBaseHeight;
        
        heightMap[index] = (heightPercent < currentHeight);


        if (heightPercent < minBaseHeight && !heightMap[index])
        {
            heightMap[index] = true;
        }

        // Create Mountains
        float2 rawMountainHeight = noise.cellular(new float2(x, z) * mountainNoiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));
        float currentMountainHeight = rawMountainHeight.y * rawMountainHeight.x;
        currentMountainHeight *= mountainHeightFactor;
        if (heightPercent < currentMountainHeight)
        {
            heightMap[index] = true;
        }

        // Create Caves
        float currentCaveHeight = Height * -noise.cnoise(new float3(x, y ,z) * caveRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        currentCaveHeight *= SampleNativeArrayCurve(caveDensityCurveXSamples, (float)x / (float)(Width - 1));
        currentCaveHeight *= SampleNativeArrayCurve(caveDensityCurveYSamples, (float)y / (float)(Height - 1));
        currentCaveHeight = (int)math.round(currentCaveHeight);
        if (heightMap[index] && currentCaveHeight > 0.3f)
        {
            heightMap[index] = false;
        }
    }
    public float SampleNativeArrayCurve(NativeArray<float> curveSamples, float sampleVal)
    {
        int curveIndex = (int)math.clamp(sampleVal * curveSamples.Length - 1, 0, curveSamples.Length - 1);
        return curveSamples[curveIndex];
    }
}
