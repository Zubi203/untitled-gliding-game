using UnityEngine;

public class PlanetoidsMapGenerator : MonoBehaviour
{
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 96;
    [SerializeField] private int noiseScale = 25;

    [Header("Planet Shells")]
    [SerializeField] private float planetResolution = 0.05f;
    [SerializeField] private float planetBreakageResolution = 0.2f;
    [SerializeField] private float planetBreakageThreshold = 0.5f;

    [Header("Planet Insides")]
    [SerializeField] private float planetInnerResolution = 0.1f;

    [Header("Debris")]
    [SerializeField] private float debrisNoiseResolution = 0.1f;
    [SerializeField] private float debrisClusterResolution = 0.04f;

    private float[,,] heights;
    private float[,,] planetInsides;
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (TryGetComponent<MarchingCubes>(out MarchingCubes cubes))
        {
            marchingCubes = cubes;
        }

        if (marchingCubes == null) return;

        heights =  new float[width + 1, height + 1, width + 1];

        CreatePlanetShells();
        BreakPlanetShells();
        AddPlanetInsides();
        AddFloatingDebris();
        Cleanup();


        marchingCubes.GenerateMesh(heights, noiseScale);

    }

    private void CreatePlanetShells()
    {
        planetInsides = new float[width + 1, height + 1, width + 1];
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    Vector2 planetOuterMapRaw = NoiseGenerator.CellularNoise3D(new Vector3(x, y ,z), planetResolution);
                    float planetOuterMap = planetOuterMapRaw.x;
                    float outerThreshold = 0.35f;
                    float innerThreshold = 0.3f;

                    if (planetOuterMap < outerThreshold && planetOuterMap > innerThreshold)
                    {
                        heights[x, y ,z] = 0f;
                    }
                    else
                    {
                        heights[x, y ,z] = 1f;
                    }

                    planetInsides[x, y, z] = (planetOuterMap < innerThreshold) ? 1f : 0f;

                }
            }
        }
    }

    private void BreakPlanetShells()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    float shellBreakageMap = NoiseGenerator.PerlinNoise3D(new Vector3(x, y, z), planetBreakageResolution);
                    if (shellBreakageMap > planetBreakageThreshold && heights[x, y, z] == 0f)
                    {
                        heights[x, y, z] = 1f;
                    }
                }
            }
        }
    }

    private void AddPlanetInsides()
    {
        for(int x = 0; x < width + 1; x++)
        {
            for(int y = 0; y < height + 1; y++)
            {
                for(int z = 0; z < width + 1; z++)
                {
                    if (planetInsides[x, y, z] == 0f) continue;
                    Vector2 planetInnerMapRaw = NoiseGenerator.CellularNoise3D(new Vector3(x, y ,z), planetInnerResolution);
                    float planetInnerMap = planetInnerMapRaw.y * planetInnerMapRaw.x;
                    if (planetInnerMap > 0.4f)
                    {
                        heights[x, y, z] = 0f;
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
                    if (planetInsides[x, y, z] == 1f) continue;
                    float clusterMap = NoiseGenerator.PerlinNoise3D(new Vector3(x, y, z), debrisClusterResolution);
                    clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
                    float debrisMap = NoiseGenerator.SimplexNoise3D(new Vector3(x, y, z), debrisNoiseResolution);
                    debrisMap *= clusterMap;
                    if (debrisMap > 0.6f)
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
