using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class ObsidianTowersMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;

    [Header("Base")]
    [SerializeField] private float baseHeight = 0.15f;
    [SerializeField] private float baseNoiseResolution = 0.05f;

    [Header("Towers")]
    [SerializeField] private float towerDensityResolution = 0.05f;
    [SerializeField] private AnimationCurve towerHeightCurve;

    [Header("Tunnels")]
    [SerializeField] private float tunnelResolution = 0.1f;
    [SerializeField] private float tunnelClusterResolution = 0.05f;
    [SerializeField] private AnimationCurve tunnelDensityCurveY;
    [SerializeField] private int terraceSteps;

    private float[,,] heights;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int h = height + 1;
        int w = width + 1;
        int totalVoxels = w * h * w;
        int curveResolution = h;

        NativeArray<float> heightMapRaw = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapCleaned = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> tunnelDensityCurveBaked = ArrayUtility.BakeCurveToNativeArray(tunnelDensityCurveY, curveResolution);

        GenerateTowersJob terrainJob = new GenerateTowersJob
        {
            Height = h,
            Width = w,
            baseMaxHeight = baseHeight,
            totalTerraceSteps = terraceSteps,
            tunnelRes = tunnelResolution,
            baseNoiseRes = baseNoiseResolution,
            towerDensityRes = towerDensityResolution,
            tunnelClusterRes = tunnelClusterResolution,
            tunnelDensityCurveSamples = tunnelDensityCurveBaked,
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
        tunnelDensityCurveBaked.Dispose();

        marchingCubes.GenerateMesh(finalHeights, noiseScale);

    }

    private void CreateBasePlatforms()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    if (y == 0)
                    {
                        heights[x, y, z] = 0f;
                        continue;
                    }
                    float heightMapRaw = NoiseGenerator.PerlinNoise2D(new Vector2(x, z), baseNoiseResolution);
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent < baseHeight && heightMapRaw > 0.5f)
                    {
                        heights[x, y, z] = 0f;
                    }
                    else
                    {
                        heights[x, y, z] = 1f;
                    }
                }
            }
        }
    }

    private void CreateTowers()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    float clusterMapRaw = NoiseGenerator.PerlinNoise2D(new Vector2(x, z), baseNoiseResolution);
                    Vector2 towerMapRaw = NoiseGenerator.CellularNoise3D(new Vector3(x, 0f, z), towerDensityResolution);
                    float heightPercent = (float)y / (float)(height + 1);
                    float towerMap = towerMapRaw.y * towerMapRaw.x;
                    float towerGapMap = towerMapRaw.y - towerMapRaw.x;
                    towerGapMap = (clusterMapRaw < 0.55f) ? 0f : towerGapMap;
                    towerGapMap = (towerGapMap > 0.2f) ? 1f : 0f;
                    towerMap *= towerGapMap;
                    if (towerMap > 0f && heightPercent < towerMap)
                    {
                        heights[x, y, z] = 0f;
                    }

                }
            }
        }
    }

    private void CreateArches()
    {
        
    }

    private void CreateTunnels()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float tunnelMap = height * -NoiseGenerator.SimplexNoise3D(new Vector3(x, y, z), tunnelResolution);
                    tunnelMap = tunnelMap - ((y % terraceSteps) / terraceSteps) * (height / terraceSteps);
                    tunnelMap = (tunnelMap > 0) ? 1 : 0;
                    tunnelMap *= tunnelDensityCurveY.Evaluate((float)y / (float)(height + 1));
                    tunnelMap = Mathf.Round(tunnelMap);

                    float tunnelClusterMap = -NoiseGenerator.SimplexNoise3D(new Vector3(x, y, z), tunnelClusterResolution);
                    tunnelClusterMap = (tunnelClusterMap > 0.3f) ? 1f : 0f;
                    tunnelMap *= tunnelClusterMap;

                    if (heights[x, y, z] <= 0f)
                    {
                        heights[x, y, z] = tunnelMap;
                    }
                }
            }
        }
    }

    private void Cleanup()
    {
        for (int x = 1; x < width; x++)
        {
            for (int y = 1; y < height; y++)
            {
                for (int z = 1; z < width; z++)
                {
                    if (heights[x, y, z] == 1f) continue;

                    int numEmptySides = 0;

                    if(heights[x + 1, y, z] == 1f) numEmptySides++;
                    if(heights[x - 1, y, z] == 1f) numEmptySides++;
                    if(heights[x, y + 1, z] == 1f) numEmptySides++;
                    if(heights[x, y - 1, z] == 1f) numEmptySides++;
                    if(heights[x, y, z + 1] == 1f) numEmptySides++;
                    if(heights[x, y, z - 1] == 1f) numEmptySides++;

                    if (numEmptySides > 5)
                    {
                        heights[x, y, z] = 1f;
                    }


                }
            }
        }
    }
}

[BurstCompile]
public struct GenerateTowersJob: IJobParallelFor
{
    public int Width;
    public int Height;
    public float baseNoiseRes;
    public float towerDensityRes;
    public float tunnelRes;
    public float tunnelClusterRes;
    public int totalTerraceSteps;
    public float baseMaxHeight;
    public NativeArray<float> heightMap;
    [ReadOnly] public NativeArray<float> tunnelDensityCurveSamples;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        float heightPercent = (float)y / (float)(Height);

        //Create Base
        if (y == 0)
        {
            heightMap[index] = 1f;
            return;
        }
        float heightMapRaw = noise.cnoise(new float2(x, z) * baseNoiseRes);
        if (heightPercent < baseMaxHeight && heightMapRaw > 0.1f)
        {
            heightMap[index] = 0f;
        }
        else
        {
            heightMap[index] = 1f;
        }

        //Create Towers
        float2 towerMapRaw = noise.cellular(new float3(x, 0f, z) * towerDensityRes);
        float towerMap = towerMapRaw.y * towerMapRaw.x;
        float towerGapMap = towerMapRaw.y - towerMapRaw.x;
        towerGapMap = (heightMapRaw < 0.4f) ? 0f : towerGapMap;
        towerGapMap = (towerGapMap > 0.2f) ? 1f : 0f;
        towerMap *= towerGapMap;
        if (towerMap > 0f)
        {
            heightMap[index] = 0f;
        }

        //Create Tunnels
        float tunnelMap = Height * -noise.snoise(new float3(x, y, z) * tunnelRes);
        tunnelMap = tunnelMap - ((y % totalTerraceSteps) / totalTerraceSteps) * (Height / totalTerraceSteps);
        tunnelMap = (tunnelMap > 0) ? 1 : 0;

        int curveIndex = (int)math.clamp(heightPercent * (tunnelDensityCurveSamples.Length - 1), 0, tunnelDensityCurveSamples.Length - 1);
        tunnelMap *= tunnelDensityCurveSamples[curveIndex];

        tunnelMap = (int)math.round(tunnelMap);

        float tunnelClusterMap = -noise.snoise(new float3(x, y, z) * tunnelClusterRes);
        tunnelClusterMap = (tunnelClusterMap > 0.2f) ? 1f : 0f;
        tunnelMap *= tunnelClusterMap;

        if (heightMap[index] <= 0f)
        {
            heightMap[index] = tunnelMap;
        }
    }
}
