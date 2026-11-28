using Unity.Mathematics;
using UnityEngine;

public class MountainMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private float noiseResolution = 0.05f;
    [SerializeField] private float caveResolution = 0.1f;
    [SerializeField] private int mountainMapOffset = 10;
    [SerializeField] private AnimationCurve mountainHeightCurve;
    [SerializeField] private AnimationCurve caveDensityCurveX;
    [SerializeField] private AnimationCurve caveDensityCurveY;
    private float[,,] heights;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        GenerateBase();
        CreateMountains();
        CreateCaves();
        Cleanup();

        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void GenerateBase()
    {
        heights = new float[width + 1, height + 1, width + 1];
        for (int x = 0; x < width + 1; x++)
        {
            for (int z = 0; z < width + 1; z++)
            {
                for (int y = 0; y < height + 1; y++)
                {
                    float minBaseHeight = 0.05f;
                    float maxBaseHeight = 0.15f;
                    float rawHeight = Mathf.PerlinNoise(x * noiseResolution, z * noiseResolution);
                    float currentHeight = rawHeight * maxBaseHeight;
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent < currentHeight)
                    {
                        heights[x, y, z] = 0f;
                    }
                    else
                    {
                        heights[x, y, z] = 1f;
                    }

                    if (heightPercent < minBaseHeight && heights[x, y, z] != 0f)
                    {
                        heights[x, y, z] = 0f;
                    }

                    
                }
            }
        }
    }

    private void CreateMountains()
    {
        float[,] heightsY = new float[width + 1, width + 1];

        for (int x = 0; x < width + 1; x++)
        {
            for (int z = 0; z < width + 1; z++)
            {
                for (int y = 0; y < height + 1; y++)
                {
                    if (y == height) continue;
                    if (heights[x, y + 1, z] == 1f && heights[x, y, z] == 0f)
                    {
                        heightsY[x, z] = (float)y / (float)(height + 1);
                    }
                }
            }
        }

        for (int x = 0; x < width + 1; x++)
        {
            for (int z = 0; z < width + 1; z++)
            {
                for (int y = 0; y < height + 1; y++)
                {
                    float maxMountainHeight = 0.8f;
                    float rawHeight = Mathf.PerlinNoise((x * noiseResolution) + mountainMapOffset, (z * noiseResolution) + mountainMapOffset);
                    float currentHeight = mountainHeightCurve.Evaluate(rawHeight) * maxMountainHeight;
                    currentHeight = currentHeight + heightsY[x, z];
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

    private void CreateCaves()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float currentHeight = height * -noise.cnoise((float3)transform.position + new float3(x, y, z) * caveResolution);
                    currentHeight *= caveDensityCurveX.Evaluate((float)x / (float)(width + 1));
                    currentHeight *= caveDensityCurveY.Evaluate((float)y / (float)(height + 1));
                    currentHeight = Mathf.RoundToInt(currentHeight);
                    if (heights[x, y, z] <= 0f && currentHeight > 0.1f)
                    {
                        heights[x, y, z] = currentHeight;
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
