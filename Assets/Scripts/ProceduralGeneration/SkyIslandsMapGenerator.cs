using NUnit.Framework;
using UnityEngine;

public class SkyIslandsMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float islandNoiseResolution = 0.05f;
    [SerializeField] private float islandDensityResolution = 0.02f;

    [Header("Island Bottom")]
    [SerializeField] private float islandBottomResolution = 0.2f;

    [Header("Island Top")]
    [SerializeField] private int terraceSteps = 15;

    [Header("Debris")]
    [SerializeField] private float debrisNoiseResolution = 0.2f;
    [SerializeField] private float debrisClusterResolution = 0.05f;

    private float[,,] heights;
    private int[,] islandBasesMap;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        heights =  new float[width + 1, height + 1, width + 1];

        CreateIslandBases();
        AddIslandBottoms();
        AddIslandTops();
        AddFloatingDebris();
        Cleanup();

        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void CreateIslandBases()
    {
        islandBasesMap = new int[width + 1, width + 1];

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float islandDensityMap = NoiseGenerator.PerlinNoise3D(new Vector3(x, y ,z), islandDensityResolution);
                    islandDensityMap = (islandDensityMap > 0.3f) ? 1f : 0f;
                    Vector2 islandMapRaw = NoiseGenerator.CellularNoise3D(new Vector3(x, 0f, z), islandNoiseResolution);
                    float islandMap = islandMapRaw.y - islandMapRaw.x;
                    islandMap *= islandDensityMap;
                    if (islandMap > 0.2f)
                    {
                        heights[x, y, z] = 0f;
                    }
                    else
                    {
                        heights[x, y, z] = 1f;
                    }

                    if (y == height || y == 0)
                    {
                        heights[x, y, z] = 1f;
                    }

                    if(y == 0) continue;

                    if (heights[x, y ,z] == 0f && heights[x, y - 1, z] == 1f)
                    {
                        islandBasesMap[x, z] = y;
                    }
                    else
                    {
                        islandBasesMap[x, z] = 0;
                    }
                }
            }
        }
    }

    private void AddIslandBottoms()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    if (islandBasesMap[x, z] == 0) continue;
                    Vector2 islandBottomMap = NoiseGenerator.CellularNoise3D(new Vector3(x, 0f, z), islandBottomResolution);
                    float islandBottoms = islandBottomMap.y - islandBottomMap.x;

                    if (islandBottoms < 0.1f) continue;

                    float maxHeightPercent = (float)islandBasesMap[x, z] / (float)(height + 1);
                    float minHeightPercent = Mathf.Clamp01(maxHeightPercent - (islandBottoms * 0.5f));
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent > minHeightPercent && heightPercent < maxHeightPercent)
                    {
                        heights[x, y ,z] = 0f;
                    }




                }
            }
        }
    }

    private void AddIslandTops()
    {
        int stepHeight = height / terraceSteps;
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    if (heights[x, y, z] == 0f && heights[x, y + 1, z] == 1f)
                    {
                        int targetY = (y / stepHeight) * stepHeight;

                        for (int carveY = y; carveY > targetY; carveY--)
                        {
                            if (heights[x, carveY, z] == 1f) break;
                            heights[x, carveY, z] = 1f;
                        }
                    }
                    
                }
            }
        }
    }

    private void AddFloatingDebris()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float clusterMap = NoiseGenerator.PerlinNoise3D(new Vector3(x, y, z), debrisClusterResolution);
                    clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
                    float debrisMap = NoiseGenerator.SimplexNoise3D(new Vector3(x, y, z), debrisNoiseResolution);
                    debrisMap *= clusterMap;
                    if (debrisMap > 0.5f)
                    {
                        heights[x, y, z] = 0f;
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
