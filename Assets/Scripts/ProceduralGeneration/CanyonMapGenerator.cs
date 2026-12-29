using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class CanyonMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private int terraceSteps = 15;
    [SerializeField] private float noiseResolution = 0.05f;
    [SerializeField] private float caveResolution = 0.1f;
    [SerializeField] private AnimationCurve caveDensityCurveX;
    [SerializeField] private AnimationCurve caveDensityCurveY;
    [SerializeField] private AnimationCurve mountainDensityCurve;
    [SerializeField] private AnimationCurve mountainHeightCurve;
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
        NativeArray<float> mountainHeightCurveBaked = ArrayUtility.BakeCurveToNativeArray(mountainHeightCurve, curveResolution);
        NativeArray<float> mountainDensityCurveBaked = ArrayUtility.BakeCurveToNativeArray(mountainDensityCurve, curveResolution);
        NativeArray<float> caveDensityCurveXBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveX, curveResolution);
        NativeArray<float> caveDensityCurveYBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveY, curveResolution);

        GenerateCanyonJob terrainJob = new GenerateCanyonJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            totalTerraceSteps = RandomizerUtillity.RandomizeInt(terraceSteps, 3, seed),
            noiseRes = RandomizerUtillity.RandomizeFloat(noiseResolution, 0.005f, seed),
            caveRes = RandomizerUtillity.RandomizeFloat(caveResolution, 0.01f, seed),
            mountainHeightCurveSamples = mountainHeightCurveBaked,
            mountainDensityCurveSamples = mountainDensityCurveBaked,
            caveDensityCurveXSamples = caveDensityCurveXBaked,
            caveDensityCurveYSamples = caveDensityCurveYBaked,
            heightMap = heightMapRaw
        };
        JobHandle terrainHandle = terrainJob.Schedule(totalVoxels, 64);

        TerraceTerrainJob terraceJob = new TerraceTerrainJob
        {
            Width = w,
            Height = h,
            totalSteps = terraceSteps,
            inputMap = terrainJob.heightMap,
            outputMap = heightMapTerraced
        };
        JobHandle terraceHandle = terraceJob.Schedule(totalColumns, 64, terrainHandle);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Width = w,
            Height = h,
            Depth = d,
            inputHeights = terraceJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64, terraceHandle).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

        heightMapRaw.Dispose();
        heightMapTerraced.Dispose();
        mountainDensityCurveBaked.Dispose();
        mountainHeightCurveBaked.Dispose();
        caveDensityCurveXBaked.Dispose();
        caveDensityCurveYBaked.Dispose();

    }
}

[BurstCompile]
public struct GenerateCanyonJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public float noiseRes;
    public int totalTerraceSteps;
    public float caveRes;
    [ReadOnly] public NativeArray<float> mountainHeightCurveSamples;
    [ReadOnly] public NativeArray<float> mountainDensityCurveSamples;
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
        if(heightPercent < 0.1f)
        {
            heightMap[index] = true;
            return;
        }

        // Create Mountains
        float mountainDistribution = noise.cnoise(new float2(x, z) * noiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));
        float mountainHeight = Height * SampleNativeArrayCurve(mountainHeightCurveSamples, mountainDistribution);
        mountainHeight = mountainHeight * SampleNativeArrayCurve(mountainDensityCurveSamples, (float)x / (float)(Width - 1)) * 0.02f;

        heightMap[index] = (heightPercent < mountainHeight);
  


        // Create Tunnels
        float currentHeight = Height * noise.snoise(new float3(x, y ,z) * caveRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        currentHeight = currentHeight - ((y % totalTerraceSteps) / totalTerraceSteps) * (Height / totalTerraceSteps);
        currentHeight = (currentHeight > 0) ? 1 : 0;
        currentHeight *= SampleNativeArrayCurve(caveDensityCurveXSamples, (float)x / (float)(Width - 1));
        currentHeight *= SampleNativeArrayCurve(caveDensityCurveYSamples, (float)y / (float)(Height - 1));
        currentHeight = (int)math.round(currentHeight);
        if (heightMap[index] && currentHeight > 0.3f)
        {
            heightMap[index] = false;
        }

        // Flatten Top of Map
        if(heightPercent > 0.8f)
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
