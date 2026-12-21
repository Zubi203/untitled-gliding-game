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
    [SerializeField] private Material skyMaterial;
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

        SetMapColors(seed);
    }

    private void SetMapColors(uint seed)
    {
        if (terrainMaterial == null || skyMaterial == null) return;
        float primaryHue = RandomizerUtillity.RandomFloat(0, 1, seed);
        float offset = (RandomizerUtillity.RandomInt(0, 2, seed + 1) < 1) ? 0.083f : -0.083f;
        float analogousHue = Mathf.Repeat(primaryHue + offset, 1f);

        float primarySaturation = RandomizerUtillity.RandomFloat(0.3f, 0.6f, seed + 2);
        float analogousSaturation = RandomizerUtillity.RandomFloat(0.2f, 0.4f, seed + 3);

        float value = 1.0f;

        Color primary = Color.HSVToRGB(primaryHue, primarySaturation, value);
        Color analogous = Color.HSVToRGB(analogousHue, analogousSaturation, value);

        terrainMaterial.SetColor("_KeyColor1", primary);
        skyMaterial.SetColor("_SkyColor", analogous);

        RenderSettings.fog = true;
        RenderSettings.fogColor = analogous;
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
