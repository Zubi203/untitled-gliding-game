using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;

public class MapManager : Service
{
    #region Service
    void Awake()
    {
        RegisterToServiceLocator(this);
    }

    void OnDestroy()
    {
        UnregisterFromServiceLocator<MapManager>();
    }
    #endregion

    [SerializeField] private List<MapGenerator> mapGenerators = new List<MapGenerator>();
    [SerializeField] private Material terrainMaterial;
    private SeedData seedData;

    public void BuildLevel()
    {
        //read current seed from seed data
        seedData = Resources.Load<SeedData>(nameof(SeedData));
        uint seed = seedData.CurrentSeed;

        //choose a random map generator and generate map using seed
        if (mapGenerators.Count == 0) return;
        int randomIndex = RandomizerUtillity.RandomInt(0, mapGenerators.Count, seed);
        mapGenerators[randomIndex].GenerateMap(seed);

        //pick random color palette for map 
        if (terrainMaterial == null) return;
        terrainMaterial.SetColor("_KeyColor1", RandomizerUtillity.RandomColor(seed));
        terrainMaterial.SetColor("_KeyColor2", RandomizerUtillity.RandomColor(seed));
        terrainMaterial.SetColor("_KeyColor3", RandomizerUtillity.RandomColor(seed));
        terrainMaterial.SetColor("_KeyColor4", RandomizerUtillity.RandomColor(seed));

        RenderSettings.fogColor = terrainMaterial.GetColor("_KeyColor" + RandomizerUtillity.RandomInt(1, 5, seed));
    }
}

public abstract class MapGenerator: MonoBehaviour
{
    public abstract void GenerateMap(uint seed);
}

public static class RandomizerUtillity
{
    public static float RandomizeFloat(float inputFloat, float variation, uint seed, float intensity = 2f)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        return inputFloat + prng.NextFloat(-variation * intensity, variation * intensity);
    }

    public static int RandomizeInt(int inputInt, int variation, uint seed, int intensity = 2)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        return inputInt + prng.NextInt(-variation * intensity, variation * intensity + 1);
    }

    public static int RandomInt(int minInclusive, int maxExclusive, uint seed)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        return prng.NextInt(minInclusive, maxExclusive);
    }

    public static float RandomFloat(float min, float max, uint seed)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        return prng.NextFloat(min, max);
    }

    public static float2 GetRandomOffset2D(uint seed, float variation = 10000f)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        float x = prng.NextFloat(-variation, variation);
        float y = prng.NextFloat(-variation, variation);
        return new float2(x, y);
    }

    public static float3 GetRandomOffset3D(uint seed, float variation = 10000f)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        float x = prng.NextFloat(-variation, variation);
        float y = prng.NextFloat(-variation, variation);
        float z = prng.NextFloat(-variation, variation);
        return new float3(x, y, z);
    }

    public static Color RandomColor(uint seed)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        float3 rgb = prng.NextFloat3();
        return new Color(rgb.x, rgb.y, rgb.z, 1f);
    }
}
