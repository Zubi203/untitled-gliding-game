using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;

public class CanyonMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 100;
    [SerializeField] private int height = 100;
    [SerializeField] private int noiseScale = 25;
    [SerializeField] private int terraceSteps = 15;
    [SerializeField] private float noiseResolution = 0.05f;
    [SerializeField] private float caveResolution = 0.1f;
    [SerializeField] private bool visualizeNoise;
    [SerializeField] private AnimationCurve caveDensityCurveX;
    [SerializeField] private AnimationCurve caveDensityCurveY;
    [SerializeField] private AnimationCurve mountainDensityCurve;
    [SerializeField] private AnimationCurve mountainHeightCurve;
    private float[,,] heights;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        SetCanyonBase();
        SetMountains();
        CreateTunnels();
        TerraceTerrain();
        FlattenTops();
        Cleanup();
        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void SetCanyonBase()
    {
        heights = new float[width + 1, height + 1, width + 1];

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float newHeight = 1f;

                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent < 0.7f)
                    {
                        newHeight = 0f;
                    }

                    Vector3Int currentPoint = new Vector3Int(x, y, z);
                    Vector3Int middlePoint = new Vector3Int(width / 2, height / 2, z);
                    float radius = width * 0.4f;
                    if (Vector3Int.Distance(middlePoint, currentPoint) < radius)
                    {
                        newHeight = 1f;
                    }

                    if (heightPercent < 0.2f)
                    {
                        newHeight = 0f;
                    }
                

                    heights[x, y, z] = newHeight;
                }
            }
        }
    }

    private void SetMountains()
    {
        float[,] heightsY = new float[width + 1, width + 1];

        for (int x = 0; x < width + 1; x++)
        {
            for (int z = 0; z < width + 1; z++)
            {
                for (int y = 0; y < height + 1; y++)
                {
                    if (y == height) continue;
                    if (heights[x, y + 1, z] == 1f)
                    {
                        heightsY[x, z] = (float)y / (float)(height + 1);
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
                    float heightNoise = Mathf.PerlinNoise(transform.position.x + x * noiseResolution, transform.position.z +  z * noiseResolution);
                    float additionalHeight = height * mountainHeightCurve.Evaluate(heightNoise);
                    additionalHeight = additionalHeight * mountainDensityCurve.Evaluate((float)x / (float)width) * 0.02f;
                

                    heightsY[x, z] = additionalHeight;
                }
            }
        }

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent < heightsY[x, z])
                    {
                        heights[x, y, z] = 0f;
                    }
                }
            }
        }
    }

    private void FlattenTops()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent > 0.7f)
                    {
                        heights[x, y, z] = 1f;
                    }
                }
            }
        }
    }

    private void CreateTunnels()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    float currentHeight = height * noise.snoise((float3)transform.position + new float3(x, y, z) * caveResolution);
                    currentHeight = currentHeight - ((y % terraceSteps) / terraceSteps) * (height / terraceSteps);
                    currentHeight = (currentHeight > 0) ? 1 : 0;
                    currentHeight *= caveDensityCurveX.Evaluate((float)x / (float)(width + 1));
                    currentHeight *= caveDensityCurveY.Evaluate((float)y / (float)(height + 1));
                    currentHeight = Mathf.RoundToInt(currentHeight);
                    if (heights[x, y, z] <= 0f)
                    {
                        heights[x, y, z] = currentHeight;
                    }


                }
            }
        }
    }

    private void TerraceTerrain()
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
