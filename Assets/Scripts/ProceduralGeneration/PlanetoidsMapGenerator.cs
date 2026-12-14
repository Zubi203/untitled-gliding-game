using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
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
    private MarchingCubes marchingCubes;

    private void Start()
    {
        if (!TryGetComponent(out MarchingCubes marchingCubes)) return;

        int w = width + 1;
        int h = height + 1;
        int totalVoxels = w * h * w;

        NativeArray<float> heightMapRaw = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> heightMapCleaned = new NativeArray<float>(totalVoxels, Allocator.TempJob);
        NativeArray<float> insidesMap = new NativeArray<float>(totalVoxels, Allocator.TempJob);

        GeneratePlanetsJob planetsJob = new GeneratePlanetsJob
        {
            Height = h,
            Width = w,
            planetRes = planetResolution,
            breakageRes = planetBreakageResolution,
            breakageThreshold = planetBreakageThreshold,
            planetInsidesMap = insidesMap,
            heightMap = heightMapRaw
        };
        planetsJob.Schedule(totalVoxels, 64).Complete();

        DetailPlanetsJob detailJob = new DetailPlanetsJob
        {
            Height = h,
            Width = w,
            planetInnerRes = planetInnerResolution,
            debrisClusterRes = debrisClusterResolution,
            debrisNoiseRes = debrisNoiseResolution,
            planetInsidesMap = planetsJob.planetInsidesMap,
            outputMap = planetsJob.heightMap
        };
        detailJob.Schedule(totalVoxels, 64).Complete();

        MapCleanupJob cleanupJob = new MapCleanupJob
        {
            Height = h,
            Width = w,
            inputHeights = detailJob.outputMap,
            outputHeights = heightMapCleaned
        };
        cleanupJob.Schedule(totalVoxels, 64).Complete();

        float[,,] finalHeights = ArrayUtility.UnflattenTo3DArray(cleanupJob.outputHeights, w, h);

        heightMapRaw.Dispose();
        heightMapCleaned.Dispose();
        insidesMap.Dispose();

        marchingCubes.GenerateMesh(finalHeights, noiseScale);

    }
}

[BurstCompile]
public struct GeneratePlanetsJob: IJobParallelFor
{
    public int Height;
    public int Width;
    public float planetRes;
    public float breakageRes;
    public float breakageThreshold;
    [WriteOnly] public NativeArray<float> planetInsidesMap;
    public NativeArray<float> heightMap;
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        // Create Planet Shells
        float2 planetOuterMapRaw = noise.cellular(new float3(x, y ,z) * planetRes);
        float planetOuterMap = planetOuterMapRaw.x;
        float outerThreshold = 0.35f;
        float innerThreshold = 0.3f;

        if (planetOuterMap < outerThreshold && planetOuterMap > innerThreshold)
        {
            heightMap[index] = 0f;
        }
        else
        {
            heightMap[index] = 1f;
        }

        planetInsidesMap[index] = (planetOuterMap < innerThreshold) ? 1f : 0f;


        // Break Planet Shells
        float shellBreakageMap = noise.cnoise(new float3(x, y, z) * breakageRes);
        if (shellBreakageMap > breakageThreshold && heightMap[index] == 0f)
        {
            heightMap[index] = 1f;
        }
    }
}

[BurstCompile]
public struct DetailPlanetsJob: IJobParallelFor
{
    public int Height;
    public int Width;
    public float planetInnerRes;
    public float debrisClusterRes;
    public float debrisNoiseRes;
    [ReadOnly] public NativeArray<float> planetInsidesMap;
    [WriteOnly] public NativeArray<float> outputMap;
    
    public void Execute(int index)
    {
        int x = index % Width;
        int y = (index / Width) % Height;
        int z = index / (Width * Height);

        // Add rock formations inside Planets
        if (planetInsidesMap[index] != 0f)
        {
            float2 planetInnerMapRaw = noise.cellular(new float3(x, y ,z) * planetInnerRes);
            float planetInnerMap = planetInnerMapRaw.y * planetInnerMapRaw.x;
            if (planetInnerMap > 0.4f)
            {
                outputMap[index] = 0f;
            }
        }
        

        // Add floating debris
        if (planetInsidesMap[index] != 1f)
        {
            float clusterMap = noise.cnoise(new float3(x, y, z) * debrisClusterRes);
            clusterMap = (clusterMap > 0.3f) ? 1f : 0f;
            float debrisMap = noise.snoise(new float3(x, y, z) * debrisNoiseRes);
            debrisMap *= clusterMap;
            if (debrisMap > 0.6f)
            {
                outputMap[index] = 0f;
            }
        }
        
    }
}