using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class TowersMapGenerator : MapGenerator
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 96;
    [SerializeField] private int depth = 128;
    [SerializeField] private int noiseScale = 25;

    [Header("Base")]
    [SerializeField] private float baseHeight = 0.15f;
    [SerializeField] private float baseNoiseResolution = 0.05f;

    [Header("Towers")]
    [SerializeField] private float towerDensityResolution = 0.05f;
    [SerializeField] private float rocksResolution = 0.08f;

    [Header("Tunnels")]
    [SerializeField] private float tunnelResolution = 0.1f;
    [SerializeField] private float tunnelClusterResolution = 0.05f;
    [SerializeField] private AnimationCurve tunnelDensityCurveY;
    [SerializeField] private int terraceSteps = 20;
    private MarchingCubes marchingCubes;

    public override void GenerateMap(uint seed)
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int h = height + 1;
        int w = width + 1;
        int d = depth + 1;
        int totalVoxels = w * h * d;
        int curveResolution = h;

        NativeArray<bool> heightMapRaw = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<bool> heightMapCleaned = new NativeArray<bool>(totalVoxels, Allocator.TempJob);
        NativeArray<float> tunnelDensityCurveBaked = ArrayUtility.BakeCurveToNativeArray(tunnelDensityCurveY, curveResolution);

        GenerateTowersJob terrainJob = new GenerateTowersJob
        {
            randomSeed = seed,
            Height = h,
            Width = w,
            baseMaxHeight = RandomizerUtillity.RandomizeFloat(baseHeight, 0.05f, seed),
            totalTerraceSteps = RandomizerUtillity.RandomizeInt(terraceSteps, 3, seed),
            tunnelRes = RandomizerUtillity.RandomizeFloat(tunnelResolution, 0.02f, seed),
            rocksDensityRes = RandomizerUtillity.RandomizeFloat(rocksResolution, 0.02f, seed),
            baseNoiseRes = RandomizerUtillity.RandomizeFloat(baseNoiseResolution, 0.01f, seed),
            towerDensityRes = RandomizerUtillity.RandomizeFloat(towerDensityResolution, 0.02f, seed),
            tunnelClusterRes = RandomizerUtillity.RandomizeFloat(tunnelClusterResolution, 0.02f, seed),
            tunnelDensityCurveSamples = tunnelDensityCurveBaked,
            heightMap = heightMapRaw
        };
        JobHandle terrainHandle = terrainJob.Schedule(totalVoxels, 64);

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            Depth = d,
            inputHeights = terrainJob.heightMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64, terrainHandle).Complete();

        marchingCubes.GenerateMesh(cleanupJob.outputHeights, w, h, d, seed, noiseScale);

        heightMapRaw.Dispose();
        tunnelDensityCurveBaked.Dispose();

    }

}

[BurstCompile]
public struct GenerateTowersJob: IJobParallelFor
{
    public uint randomSeed;
    public int Width;
    public int Height;
    public float baseNoiseRes;
    public float towerDensityRes;
    public float rocksDensityRes;
    public float tunnelRes;
    public float tunnelClusterRes;
    public int totalTerraceSteps;
    public float baseMaxHeight;
    public NativeArray<bool> heightMap;
    [ReadOnly] public NativeArray<float> tunnelDensityCurveSamples;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height);

        //Create Base
        if (y == 0 || y >= Height - 1)
        {
            heightMap[index] = false;
            return;
        }
        float heightMapRaw = noise.cnoise(new float2(x, z) * baseNoiseRes + RandomizerUtillity.GetRandomOffset2D(randomSeed));

        heightMap[index] = (heightPercent < baseMaxHeight && heightMapRaw > 0.1f);


        //Create Towers
        float2 towerMapRaw = noise.cellular(new float3(x, 0f, z) * towerDensityRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float towerMap = towerMapRaw.y * towerMapRaw.x;
        float towerGapMap = towerMapRaw.y - towerMapRaw.x;
        towerGapMap = (heightMapRaw < 0.4f) ? 0f : towerGapMap;
        towerGapMap = (towerGapMap > 0.2f) ? 1f : 0f;
        towerMap *= towerGapMap;
        if (towerMap > 0f)
        {
            heightMap[index] = true;
        }

        //Create Floating Rocks
        float2 RocksMapRaw = noise.cellular(new float3(x, 0f, z) * rocksDensityRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        float rocksMap = RocksMapRaw.y * RocksMapRaw.x;
        float rocksGapMap = RocksMapRaw.y - RocksMapRaw.x;
        rocksGapMap = (heightMapRaw < 0.3f) ? 0f : rocksGapMap;
        rocksGapMap = (rocksGapMap > 0.15f) ? 1f : 0f;
        rocksMap *= rocksGapMap;
        if (rocksMap > 0 && heightPercent < 0.6f)
        {
            heightMap[index] = true;
        }

        //Create Tunnels
        float tunnelMap = Height * -noise.snoise(new float3(x, y, z) * tunnelRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        tunnelMap = tunnelMap - ((y % totalTerraceSteps) / totalTerraceSteps) * (Height / totalTerraceSteps);
        tunnelMap = (tunnelMap > 0) ? 1 : 0;

        int curveIndex = (int)math.clamp(heightPercent * (tunnelDensityCurveSamples.Length - 1), 0, tunnelDensityCurveSamples.Length - 1);
        tunnelMap *= tunnelDensityCurveSamples[curveIndex];

        tunnelMap = (int)math.round(tunnelMap);

        float tunnelClusterMap = -noise.snoise(new float3(x, y, z) * tunnelClusterRes + RandomizerUtillity.GetRandomOffset3D(randomSeed));
        tunnelClusterMap = (tunnelClusterMap > 0.2f) ? 1f : 0f;
        tunnelMap *= tunnelClusterMap;

        if (heightMap[index] && tunnelMap > 0.5f)
        {
            heightMap[index] = false;
        }
    }
}
