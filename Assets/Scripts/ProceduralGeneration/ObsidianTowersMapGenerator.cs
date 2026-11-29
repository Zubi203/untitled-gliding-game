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
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        heights =  new float[width + 1, height + 1, width + 1];

        CreateBasePlatforms();
        CreateTowers();
        CreateArches();
        CreateTunnels();
        Cleanup();

        marchingCubes.GenerateMesh(heights, noiseScale);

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
                    float heightMapRaw = Mathf.PerlinNoise(x * baseNoiseResolution, z * baseNoiseResolution);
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
                    float clusterMapRaw = Mathf.PerlinNoise(x * baseNoiseResolution, z * baseNoiseResolution);
                    float2 towerMapRaw = noise.cellular(new float3(x, 0f, z) * towerDensityResolution);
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
                    float tunnelMap = height * -noise.snoise((float3)transform.position + new float3(x, y, z) * tunnelResolution);
                    tunnelMap = tunnelMap - ((y % terraceSteps) / terraceSteps) * (height / terraceSteps);
                    tunnelMap = (tunnelMap > 0) ? 1 : 0;
                    tunnelMap *= tunnelDensityCurveY.Evaluate((float)y / (float)(height + 1));
                    tunnelMap = Mathf.Round(tunnelMap);

                    float tunnelClusterMap = -noise.snoise(new float3(x, y, z) * tunnelClusterResolution);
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
