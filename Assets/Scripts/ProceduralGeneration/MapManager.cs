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
    [SerializeField] private bool applyColorToTerrain = true;
    [SerializeField] private Material skyMaterial;
    [SerializeField] private Material portalMaterial;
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

        SetMapColors(seed, randomIndex);
    }

    private void SetMapColors(uint seed, int generatorIdx)
    {
        if (terrainMaterial == null || skyMaterial == null || portalMaterial == null) return;

        uint colorSeed = seed + (uint)(generatorIdx * 7919);

        float primaryHue = RandomizerUtillity.RandomFloat(0, 1, colorSeed + 1u);
        float offset = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 2u) < 1) ? 0.083f : -0.083f;
        float analogous1Hue = Mathf.Repeat(primaryHue + offset, 1f);
        float analogous2Hue = Mathf.Repeat(primaryHue - offset, 1f);
        float complementaryHue = (primaryHue + 0.5f) % 1.0f;

        float primarySaturation = RandomizerUtillity.RandomFloat(0.3f, 0.6f, colorSeed + 3u);
        float analogousSaturation = RandomizerUtillity.RandomFloat(0.2f, 0.4f, colorSeed + 4u);
        float skySaturation = RandomizerUtillity.RandomFloat(0.1f, 0.2f, colorSeed + 4u);
        float complementarySaturation = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 5u);
        float complementaryTerrainTopSaturation = RandomizerUtillity.RandomFloat(0.5f, 0.7f, colorSeed + 5u);
        float fogSaturation = analogousSaturation - 0.05f;

        float value = 1.0f;

        Color primary = Color.HSVToRGB(primaryHue, primarySaturation, value);
        Color analogous1 = Color.HSVToRGB(analogous1Hue, analogousSaturation, value);
        Color analogous2 = Color.HSVToRGB(analogous2Hue, analogousSaturation, value);
        Color complementary = Color.HSVToRGB(complementaryHue, complementarySaturation, value);
        Color complementaryTop = Color.HSVToRGB(complementaryHue, complementaryTerrainTopSaturation, value);
        Color fogColor = Color.HSVToRGB(analogous1Hue, fogSaturation, value);
        Color skyColor = Color.HSVToRGB(analogous1Hue, skySaturation, value);

        if (applyColorToTerrain)
        {
            terrainMaterial.SetColor("_KeyColor1", complementaryTop);
            terrainMaterial.SetColor("_KeyColor2", primary);
            terrainMaterial.SetColor("_KeyColor3", analogous1);
            terrainMaterial.SetColor("_KeyColor4", analogous2);
        }
        skyMaterial.SetColor("_SkyColor", skyColor);
        portalMaterial.SetColor("_PortalColor", complementary);

        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0005f;
    }
}

public abstract class MapGenerator: MonoBehaviour
{
    public abstract void GenerateMap(uint seed);
}

public static class RandomizerUtillity
{
    public static float RandomizeFloat(float inputFloat, float variation, uint seed, float intensity = 3f)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        return inputFloat + prng.NextFloat(-variation * intensity, variation * intensity);
    }

    public static int RandomizeInt(int inputInt, int variation, uint seed, int intensity = 3)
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

    public static float2 GetRandomOffset2D(uint seed, float variation = 100000f)
    {
        if (seed == 0) seed = 1u;
        Unity.Mathematics.Random prng = new Unity.Mathematics.Random(seed);
        float x = prng.NextFloat(-variation, variation);
        float y = prng.NextFloat(-variation, variation);
        return new float2(x, y);
    }

    public static float3 GetRandomOffset3D(uint seed, float variation = 100000f)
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
