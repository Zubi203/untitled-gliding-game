using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement.CodeGen;
using UnityEngine;
using Unity.Mathematics;

public class FracturedSpiresMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float noiseResolution = 0.05f;

    [Header("Base")]
    [SerializeField] private float baseHeight = 0.2f;
    [SerializeField] private AnimationCurve baseTerraceCurve;

    [Header("Spires")]
    [SerializeField] private float largeSpireAvgRadius = 0.05f;
    [SerializeField] private float largeSpireNoiseResolution = 0.03f;
    [SerializeField] private AnimationCurve spireWitherCurve;
    [SerializeField] private AnimationCurve spireBreakageCurve;
    [SerializeField] private float spireBreakageResolution = 0.1f;
    [SerializeField] private float spireWitherResolution = 0.1f;
    [SerializeField] private float spireWitherThreshold = 0.5f;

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

        CreateBase();
        CreateLargeSpires();
        WitherSpires();
        BreakSpireTops();
        Cleanup();

        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void CreateBase()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float currentHeight = Mathf.PerlinNoise(x * noiseResolution, z * noiseResolution);
                    currentHeight = baseTerraceCurve.Evaluate(currentHeight) * baseHeight;
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent < currentHeight)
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

    private void CreateLargeSpires()
    {
        float[,] spireBasePoints = new float[width + 1, width + 1];
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float spireDistribution = Mathf.PerlinNoise(x * largeSpireNoiseResolution, z * largeSpireNoiseResolution);
                    float spirePointThreshold = 1f - largeSpireAvgRadius;
                    spireDistribution = (spireDistribution > spirePointThreshold) ? 1f : 0f;
                    if (heights[x, y, z] == 0f && heights[x, y + 1, z] == 1f)
                    {
                        spireBasePoints[x, z] = (spireDistribution >= 1f) ? 1f : 0f;
                    }
                }
            }
        }

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    if (spireBasePoints[x, z] == 0f) continue;

                    int spireMaxHeight = height - y;
                    for(int i = y; i < spireMaxHeight; i++)
                    {
                        heights[x, y, z] = 0f;
                    }

                }
            }
        }
    }

    private void WitherSpires()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float currentHeight = noise.snoise((float3)transform.position + new float3(x, y, z) * spireWitherResolution);
                    float heightPercent = (float)y / (float)(height + 1);
                    currentHeight *= spireWitherCurve.Evaluate(heightPercent);
                    if (heights[x, y ,z] == 0f && currentHeight >= spireWitherThreshold)
                    {
                        heights[x, y ,z] = 1f;
                    }

                }
            }
        }
    }

    private void BreakSpireTops()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float2 rawCellularNoise = noise.cellular(new float3(x, y, z) * spireBreakageResolution);
                    float breakageMap = rawCellularNoise.y - rawCellularNoise.x;
                    float heightPercent = (float)y / (float)(height + 1);
                    float breakageThreshold = spireBreakageCurve.Evaluate(heightPercent);
                    if (breakageMap < breakageThreshold && heights[x, y, z] == 0f)
                    {
                        heights[x, y, z] = 1f;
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
