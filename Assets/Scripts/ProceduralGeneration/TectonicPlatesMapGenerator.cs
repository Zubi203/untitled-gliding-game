using UnityEngine;

public class TectonicPlatesMapGenerator : MonoBehaviour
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

    [Header("Debris")]
    [SerializeField] private float debrisNoiseResolution = 0.1f;
    [SerializeField] private float debrisClusterResolution = 0.04f;

    private float[,,] heights;
    private int[,,] debrisArea;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        heights =  new float[width + 1, height + 1, width + 1];
        debrisArea =  new int[width + 1, height + 1, width + 1];

        CreatePlates();
        CreateSpires();
        //AddFloatingRocks();
        Cleanup();


        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void CreatePlates()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    Vector3 plateCoords = new Vector3(x * plateWidthResolution, y * plateThicknessResolution, z * plateWidthResolution);
                    float plateMap = NoiseGenerator.PerlinNoise3D(plateCoords);
                    float heightPercent = (float)y / (float)(height + 1);

                    debrisArea[x, y, z] = (plateMap > 0.1f) ? 1 : 0;

                    heights[x, y, z] = (plateMap > 0.4f) ? 0f : 1f;

                    if (y == 0)
                    {
                        heights[x, y, z] = 0f;
                    }

                    if (heightPercent > maxHeightPercent)
                    {
                        heights[x, y, z] = 1f;
                    }

                }
            }
        }
    }

    private void CreateSpires()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    Vector2 spireMapRaw = NoiseGenerator.CellularNoise3D(new Vector3(x, 0f, z), spireResolution);
                    float spireMap = spireMapRaw.y - spireMapRaw.x;
                    float heightPercent = (float)y / (float)(height + 1);
                    spireMap *= spireHeightCurve.Evaluate(heightPercent);

                    if (spireMap > 0.4f)
                    {
                        heights[x, y, z] = 0f;
                    }

                    if (spireMap > 0.1f)
                    {
                        debrisArea[x, y, z] = 1;
                    }

                    

                }
            }
        }
    }

    private void AddFloatingRocks()
    {
        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    if (debrisArea[x, y, z] == 0) continue;
                    float clusterMap = NoiseGenerator.PerlinNoise3D(new Vector3(x, y, z), debrisClusterResolution);
                    clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
                    float debrisMap = NoiseGenerator.SimplexNoise3D(new Vector3(x, y, z), debrisNoiseResolution);
                    debrisMap *= clusterMap;
                    if (debrisMap > 0.6f)
                    {
                        heights[x, y, z] = 0f;
                    }

                    float heightPercent = (float)y / (float)(height + 1);
                    if (heightPercent > maxHeightPercent)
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
