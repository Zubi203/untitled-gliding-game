using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class CanyonMapGenerator : MapGenerator
{
    [SerializeField] private int width = 100;
    [SerializeField] private int height = 100;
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
        int totalVoxels = w * h * w;
        int totalColumns = w * w;
        int curveResolution = 256;

        NativeArray<float> heightMapRaw = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapTerraced = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapCleaned = new NativeArray<float>(totalVoxels, Allocator.TempJob);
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
            noiseRes = RandomizerUtillity.RandomizeFloat(noiseResolution, 0.01f, seed),
            caveRes = RandomizerUtillity.RandomizeFloat(caveResolution, 0.01f, seed),
            mountainHeightCurveSamples = mountainHeightCurveBaked,
            mountainDensityCurveSamples = mountainDensityCurveBaked,
            caveDensityCurveXSamples = caveDensityCurveXBaked,
            caveDensityCurveYSamples = caveDensityCurveYBaked,
            heightMap = heightMapRaw
        };
        terrainJob.Schedule(totalVoxels, 64).Complete();

        TerraceTerrainJob terraceJob = new TerraceTerrainJob
        {
            Width = w,
            Height = h,
            totalSteps = terraceSteps,
            inputMap = terrainJob.heightMap,
            outputMap = heightMapTerraced
        };
        terraceJob.Schedule(totalColumns, 64).Complete();

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Width = w,
            Height = h,
            inputHeights = terraceJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, w, noiseScale);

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
    public NativeArray<float> heightMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height);

        // Create Base
        if(heightPercent < 0.1f)
        {
            heightMap[index] = 0f;
            return;
        }

        // Create Mountains
        float mountainDistribution = noise.cnoise(new float2(x, z) * noiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));
        float mountainHeight = Height * SampleNativeArrayCurve(mountainHeightCurveSamples, mountainDistribution);
        mountainHeight = mountainHeight * SampleNativeArrayCurve(mountainDensityCurveSamples, (float)x / (float)(Width - 1)) * 0.02f;
        if (heightPercent < mountainHeight)
        {
            heightMap[index] = 0f;
        }
        else
        {
            heightMap[index] = 1f;
        }


        // Create Tunnels
        float currentHeight = Height * noise.snoise(new float3(x, y ,z) * caveRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        currentHeight = currentHeight - ((y % totalTerraceSteps) / totalTerraceSteps) * (Height / totalTerraceSteps);
        currentHeight = (currentHeight > 0) ? 1 : 0;
        currentHeight *= SampleNativeArrayCurve(caveDensityCurveXSamples, (float)x / (float)(Width - 1));
        currentHeight *= SampleNativeArrayCurve(caveDensityCurveYSamples, (float)y / (float)(Height - 1));
        currentHeight = (int)math.round(currentHeight);
        if (heightMap[index] <= 0f)
        {
            heightMap[index] = currentHeight;
        }

        // Flatten Top of Map
        if(heightPercent > 0.8f)
        {
            heightMap[index] = 1f;
        }

    }

    public float SampleNativeArrayCurve(NativeArray<float> curveSamples, float sampleVal)
    {
        int curveIndex = (int)math.clamp(sampleVal * curveSamples.Length - 1, 0, curveSamples.Length - 1);
        return curveSamples[curveIndex];
    }
}
