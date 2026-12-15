using UnityEngine;
using Unity.Mathematics;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;

public class TectonicPlatesMapGenerator : MapGenerator
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;

    [Header("Plates")]
    [SerializeField] private float plateWidthResolution = 0.05f;
    [SerializeField] private float plateThicknessResolution = 0.5f;
    [SerializeField] private float maxHeightPercent = 0.8f;

    [Header("Spires")]
    [SerializeField] private float spireResolution = 0.05f;
    [SerializeField] private AnimationCurve spireHeightCurve;

    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int totalVoxels = w * h * w;

        //flat representation of the 3d height map array
        NativeArray<float> heights = new NativeArray<float>(totalVoxels, Allocator.TempJob);

        //bake spire height curve into native array
        NativeArray<float> curveSamples = ArrayUtility.BakeCurveToNativeArray(spireHeightCurve, h);

        GeneratePlatesMapJob terrainJob = new GeneratePlatesMapJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            heightMap = heights,
            maxHeight = RandomizerUtillity.RandomizeFloat(maxHeightPercent, 0.1f, seed),
            plateThicknessRes = RandomizerUtillity.RandomizeFloat(plateThicknessResolution, 0.1f, seed),
            plateWidthRes = RandomizerUtillity.RandomizeFloat(plateWidthResolution, 0.01f, seed),
            spireRes = RandomizerUtillity.RandomizeFloat(spireResolution, 0.02f, seed),
            spireCurveSamples = curveSamples
        };

        terrainJob.Schedule(totalVoxels, 64).Complete();
        
        NativeArray<float> cleanedUpHeights = new NativeArray<float>(totalVoxels, Allocator.TempJob);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            inputHeights = terrainJob.heightMap,
            outputHeights = cleanedUpHeights
        };

        cleanupJob.Schedule(totalVoxels, 64).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, w, noiseScale);

        curveSamples.Dispose();
        heights.Dispose();

    }

    
}

[BurstCompile]
public struct GeneratePlatesMapJob: IJobParallelFor
{
    public uint randomSeed;
    public int Height;
    public int Width;
    public NativeArray<float> heightMap;
    public float maxHeight;
    public float plateWidthRes;
    public float plateThicknessRes;
    public float spireRes;
    [ReadOnly] public NativeArray<float> spireCurveSamples;

    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height + 1);

        if (y == 1)
        {
            heightMap[index] = 0f;
            return;
        }

        if (heightPercent > maxHeight)
        {
            heightMap[index] = 1f;
            return;
        }

        //Create Plates
        float3 plateCoords = new float3(x * plateWidthRes, y * plateThicknessRes, z * plateWidthRes);
        float plateMap = noise.cnoise(plateCoords + RandomizerUtillity.GetRandomOffset3D(randomSeed));

        heightMap[index] = (plateMap > 0.4f) ? 0f : 1f;


        //Create Spires
        float2 spireMapRaw = noise.cellular(new float3(x, 0f, z) * spireRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float spireMap = spireMapRaw.y - spireMapRaw.x;

        int curveIndex = (int)math.clamp(heightPercent * spireCurveSamples.Length - 1, 0, spireCurveSamples.Length - 1);

        spireMap *= spireCurveSamples[curveIndex];

        if (spireMap > 0.4f)
        {
            heightMap[index] = 0f;
        }
    }
    
}

[BurstCompile]
public struct MapCleanupJob: IJobParallelFor
{
    public int Width;
    public int Height;
    [ReadOnly] public NativeArray<float> inputHeights;
    [WriteOnly] public NativeArray<float> outputHeights;

    public void Execute(int index)
    {
        float currentVal = inputHeights[index];
        outputHeights[index] = currentVal;

        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        if (inputHeights[index] == 1f) return;
        if (x <= 1 || x >= Width - 1) return;
        if (y <= 1 || y >= Height - 1) return;
        if (z <= 1 || z >= Width - 1) return;

        int numEmptySides = 0;


        if(inputHeights[ConvertToFlatIndex(x + 1, y, z)] == 1f) numEmptySides++;
        if(inputHeights[ConvertToFlatIndex(x - 1, y, z)] == 1f) numEmptySides++;
        if(inputHeights[ConvertToFlatIndex(x, y + 1, z)] == 1f) numEmptySides++;
        if(inputHeights[ConvertToFlatIndex(x, y - 1, z)] == 1f) numEmptySides++;
        if(inputHeights[ConvertToFlatIndex(x, y, z + 1)] == 1f) numEmptySides++;
        if(inputHeights[ConvertToFlatIndex(x, y, z - 1)] == 1f) numEmptySides++;

        if (numEmptySides > 5)
        {
            outputHeights[index] = 1f;
        }
    }

    private int ConvertToFlatIndex(int x, int y, int z)
    {
        return x + Width * (y + Height * z);
    }
}
