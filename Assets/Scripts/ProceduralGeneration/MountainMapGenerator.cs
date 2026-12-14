using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class MountainMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float noiseResolution = 0.1f;
    [SerializeField] private float mountainResolution = 0.07f;
    [SerializeField] private float mountainHeightMultiplier = 3f;
    [SerializeField] private float caveResolution = 0.1f;
    [SerializeField] private AnimationCurve caveDensityCurveX;
    [SerializeField] private AnimationCurve caveDensityCurveY;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int totalVoxels = w * h * w;
        int curveResolution = 256;

        NativeArray<float> heightMapRaw = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapCleaned = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> caveDensityCurveXBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveX, curveResolution);
        NativeArray<float> caveDensityCurveYBaked = ArrayUtility.BakeCurveToNativeArray(caveDensityCurveY, curveResolution);

        GenerateMountainsJob terrainJob = new GenerateMountainsJob
        {
            Height = h,
            Width = w,
            noiseRes = noiseResolution,
            mountainHeightFactor = mountainHeightMultiplier,
            mountainNoiseRes = mountainResolution,
            caveRes = caveResolution,
            caveDensityCurveXSamples = caveDensityCurveXBaked,
            caveDensityCurveYSamples = caveDensityCurveYBaked,
            heightMap = heightMapRaw
        };
        terrainJob.Schedule(totalVoxels, 64).Complete();

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            inputHeights = terrainJob.heightMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64).Complete();

        float[,,] finalHeights = ArrayUtility.UnflattenTo3DArray(cleanupJob.outputHeights, w, h);

        heightMapRaw.Dispose();
        heightMapCleaned.Dispose();
        caveDensityCurveXBaked.Dispose();
        caveDensityCurveYBaked.Dispose();

        marchingCubes.GenerateMesh(finalHeights, noiseScale);

    }
    
}

[BurstCompile]
public struct GenerateMountainsJob: IJobParallelFor
{
    public int Width;
    public int Height;
    public float noiseRes;
    public float mountainNoiseRes;
    public float mountainHeightFactor;
    public float caveRes;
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
        float minBaseHeight = 0.05f;
        float maxBaseHeight = 0.4f;
        float rawHeight = noise.cnoise(new float2(x, z) * noiseRes);
        float currentHeight = rawHeight * maxBaseHeight;
        
        if (heightPercent < currentHeight)
        {
            heightMap[index] = 0f;
        }
        else
        {
            heightMap[index] = 1f;
        }

        if (heightPercent < minBaseHeight && heightMap[index] != 0f)
        {
            heightMap[index] = 0f;
        }

        // Create Mountains
        float2 rawMountainHeight = noise.cellular(new float2(x, z) * mountainNoiseRes);
        float currentMountainHeight = rawMountainHeight.y * rawMountainHeight.x;
        currentMountainHeight *= mountainHeightFactor;
        if (heightPercent < currentMountainHeight)
        {
            heightMap[index] = 0f;
        }

        // Create Caves
        float currentCaveHeight = Height * -noise.cnoise(new float3(x, y ,z) * caveRes);
        currentCaveHeight *= SampleNativeArrayCurve(caveDensityCurveXSamples, (float)x / (float)(Width - 1));
        currentCaveHeight *= SampleNativeArrayCurve(caveDensityCurveYSamples, (float)y / (float)(Height - 1));
        currentCaveHeight = (int)math.round(currentCaveHeight);
        if (heightMap[index] <= 0f && currentCaveHeight > 0.1f)
        {
            heightMap[index] = currentCaveHeight;
        }
    }
    public float SampleNativeArrayCurve(NativeArray<float> curveSamples, float sampleVal)
    {
        int curveIndex = (int)math.clamp(sampleVal * curveSamples.Length - 1, 0, curveSamples.Length - 1);
        return curveSamples[curveIndex];
    }
}
