using UnityEngine;
using Unity.Mathematics;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;
using System.Runtime.InteropServices;

public class TectonicPlatesMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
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
        int d = depth + 1;
        int totalVoxels = w * h * d;

        //flat representation of the 3d height map array
        NativeArray<bool> heights = new NativeArray<bool>(totalVoxels, Allocator.TempJob);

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
        
        NativeArray<bool> cleanedUpHeights = new NativeArray<bool>(totalVoxels, Allocator.TempJob);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            Depth = d,
            inputHeights = terrainJob.heightMap,
            outputHeights = cleanedUpHeights
        };

        cleanupJob.Schedule(totalVoxels, 64).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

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
    public NativeArray<bool> heightMap;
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
            heightMap[index] = true;
            return;
        }

        if (heightPercent > maxHeight)
        {
            heightMap[index] = false;
            return;
        }

        //Create Plates
        float3 plateCoords = new float3(x * plateWidthRes, y * plateThicknessRes, z * plateWidthRes);
        float plateMap = noise.cnoise(plateCoords + RandomizerUtillity.GetRandomOffset3D(randomSeed));

        heightMap[index] = (plateMap > 0.4f);


        //Create Spires
        float2 spireMapRaw = noise.cellular(new float3(x, 0f, z) * spireRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float spireMap = spireMapRaw.y - spireMapRaw.x;

        int curveIndex = (int)math.clamp(heightPercent * spireCurveSamples.Length - 1, 0, spireCurveSamples.Length - 1);

        spireMap *= spireCurveSamples[curveIndex];

        if (spireMap > 0.4f)
        {
            heightMap[index] = true;
        }
    }
    
}

[BurstCompile]
public struct MapCleanupJob: IJobParallelFor
{
    public int Width;
    public int Height;
    public int Depth;
    [ReadOnly] public NativeArray<bool> inputHeights;
    [WriteOnly] public NativeArray<bool> outputHeights;

    public void Execute(int index)
    {
        bool currentVal = inputHeights[index];
        outputHeights[index] = currentVal;

        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);


        //polish map edges
        if (x >= Width - 1 || x <= 1)
        {
            outputHeights[index] = false;
        }
        if (y >= Height - 1 || y <= 0)
        {
            outputHeights[index] = false;
        }
        if (z >= Depth - 1 || z <= 0)
        {
            outputHeights[index] = false;
        }

        // remove voxels that have empty spaces on all sides
        if (!inputHeights[index]) return;
        if (x <= 1 || x >= Width - 1) return;
        if (y <= 1 || y >= Height - 1) return;
        if (z <= 1 || z >= Depth - 1) return;

        int numEmptySides = 0;


        if(!inputHeights[ConvertToFlatIndex(x + 1, y, z)]) numEmptySides++;
        if(!inputHeights[ConvertToFlatIndex(x - 1, y, z)]) numEmptySides++;
        if(!inputHeights[ConvertToFlatIndex(x, y + 1, z)]) numEmptySides++;
        if(!inputHeights[ConvertToFlatIndex(x, y - 1, z)]) numEmptySides++;
        if(!inputHeights[ConvertToFlatIndex(x, y, z + 1)]) numEmptySides++;
        if(!inputHeights[ConvertToFlatIndex(x, y, z - 1)]) numEmptySides++;

        if (numEmptySides > 5)
        {
            outputHeights[index] = false;
        }
    }

    private int ConvertToFlatIndex(int x, int y, int z)
    {
        return x + Width * (y + Height * z);
    }
}
