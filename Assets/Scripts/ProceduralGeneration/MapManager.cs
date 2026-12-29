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

    enum ColorRange
    {
        Low,
        High
    }

    enum SaturationRange
    {
        Small,
        Medium,
        Large
    }
    enum ColorType
    {
        Complementary,
        AnalogousNear,
        AnalogousFar
    }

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

        /*
        //Generate primary color (ground, portal)
        float primaryHue = RandomizerUtillity.RandomFloat(0, 1, colorSeed + 1u);
        ColorRange primarySaturationRange = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 2u) < 1) ? ColorRange.High : ColorRange.Low;
        float primarySaturation = 0f;
        if (primarySaturationRange == ColorRange.Low)
        {
            primarySaturation = RandomizerUtillity.RandomFloat(0f, 0.25f, colorSeed + 3u);
        }
        else
        {
            primarySaturation = RandomizerUtillity.RandomFloat(0.7f, 0.9f, colorSeed + 3u);
        }
        ColorRange primaryValueRange = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 2u) < 1) ? ColorRange.High : ColorRange.Low;
        float primaryValue = 0f;
        if (primaryValueRange == ColorRange.Low)
        {
            primaryValue = RandomizerUtillity.RandomFloat(0.1f, 0.3f, colorSeed + 3u);
        }
        else
        {
            primaryValue = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 3u);
        }

        //Generate Secondary Color (dominant color of walls)
        ColorType secondaryHueType = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 4u) < 1) ? ColorType.Complementary : ColorType.AnalogousNear;
        float secondaryHue = 0f;
        if (secondaryHueType == ColorType.Complementary)
        {
            secondaryHue = (primaryHue + RandomizerUtillity.RandomFloat(0.4f, 0.6f, colorSeed + 5u)) % 1.0f;
        }
        else if (secondaryHueType == ColorType.AnalogousNear)
        {
            float multiplier = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 5u) < 1) ? 1f : -1f;
            secondaryHue = Mathf.Repeat(primaryHue + (RandomizerUtillity.RandomFloat(0.2f, 0.4f, colorSeed + 6u) * multiplier), 1f);
        }
        ColorRange secondarySaturationRange = (primarySaturationRange == ColorRange.Low) ? ColorRange.High : ColorRange.Low;
        float secondarySaturation = 0f;
        if (secondarySaturationRange == ColorRange.Low)
        {
            secondarySaturation = RandomizerUtillity.RandomFloat(0f, 0.25f, colorSeed + 7u);
        }
        else
        {
            secondarySaturation = RandomizerUtillity.RandomFloat(0.7f, 0.9f, colorSeed + 7u);
        }
        ColorRange secondaryValueRange = (primaryValueRange == ColorRange.Low) ? ColorRange.High : ColorRange.Low;
        float secondaryValue = 0f;
        if (secondaryValueRange == ColorRange.Low)
        {
            secondaryValue = RandomizerUtillity.RandomFloat(0.1f, 0.3f, colorSeed + 8u);
        }
        else
        {
            secondaryValue = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 8u);
        }

        //Set Fog Color
        float fogSaturation = RandomizerUtillity.RandomFloat(0f, 0.25f, colorSeed + 9u);
        float fogValue = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 10u);
        */

        //Generate primary color (ground, portal)
        float primaryHue = RandomizerUtillity.RandomFloat(0, 1, colorSeed + 1u);
        ColorRange primarySaturationValueRange = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 2u) < 1) ? ColorRange.High : ColorRange.Low;
        SaturationRange primarySaturationSizeRange = SaturationRange.Large;
        if (primaryHue >= 0.11 && primaryHue <= 0.18) primarySaturationSizeRange = SaturationRange.Medium;
        else if (primaryHue > 0.18 && primaryHue <= 0.22) primarySaturationSizeRange = SaturationRange.Small;
        else if (primaryHue > 0.22 && primaryHue <= 0.42) primarySaturationSizeRange = SaturationRange.Medium;
        else if (primaryHue > 0.61 && primaryHue <= 0.66) primarySaturationSizeRange = SaturationRange.Medium;
        else if (primaryHue > 0.66 && primaryHue <= 0.91) primarySaturationSizeRange = SaturationRange.Small;
        else if (primaryHue > 0.91 && primaryHue <= 0.94) primarySaturationSizeRange = SaturationRange.Medium;
        float primarySaturation = 1f;
        if (primarySaturationSizeRange == SaturationRange.Small)
        {
            if (primarySaturationValueRange == ColorRange.Low)
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0.08f, 0.25f, colorSeed + 2u);
            }
            else
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0.45f, 0.6f, colorSeed + 2u);
            }
        }
        else if (primarySaturationSizeRange == SaturationRange.Medium)
        {
            if (primarySaturationValueRange == ColorRange.Low)
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0.08f, 0.25f, colorSeed + 2u);
            }
            else
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0.6f, 0.75f, colorSeed + 2u);
            }
        }
        else if (primarySaturationSizeRange == SaturationRange.Large)
        {
            if (primarySaturationValueRange == ColorRange.Low)
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0f, 0.25f, colorSeed + 2u);
            }
            else
            {
                primarySaturation = RandomizerUtillity.RandomFloat(0.7f, 0.9f, colorSeed + 2u);
            }
        }
        float primaryValue = primaryValue = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 3u);

        //Generate Secondary Color (dominant color of walls)
        float multiplier = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 5u) < 1) ? 1f : -1f;
        float secondaryHue = Mathf.Repeat(primaryHue + (RandomizerUtillity.RandomFloat(0.1f, 0.285f, colorSeed + 6u) * multiplier), 1f);
        ColorRange secondarySaturationRange = (primarySaturationValueRange == ColorRange.Low) ? ColorRange.High : ColorRange.Low;
        float secondarySaturation = 0f;
        if (secondarySaturationRange == ColorRange.Low)
        {
            secondarySaturation = RandomizerUtillity.RandomFloat(0.08f, 0.25f, colorSeed + 7u);
        }
        else
        {
            secondarySaturation = RandomizerUtillity.RandomFloat(0.7f, 0.9f, colorSeed + 7u);
        }
        float secondaryValue = RandomizerUtillity.RandomFloat(0.2f, 0.4f, colorSeed + 8u);

        //Set Fog Color
        float fogSaturation = RandomizerUtillity.RandomFloat(0f, 0.25f, colorSeed + 9u);
        float fogValue = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 10u);

        float offset = (RandomizerUtillity.RandomInt(0, 2, colorSeed + 2u) < 1) ? 0.083f : -0.083f;
        float analogous1Hue = Mathf.Repeat(primaryHue + offset, 1f);
        float analogous2Hue = Mathf.Repeat(primaryHue - offset, 1f);
        float complementaryHue = (primaryHue + 0.5f) % 1.0f;

        float analogousSaturation = RandomizerUtillity.RandomFloat(0.2f, 0.4f, colorSeed + 4u);
        float skySaturation = RandomizerUtillity.RandomFloat(0.1f, 0.2f, colorSeed + 4u);
        float complementarySaturation = RandomizerUtillity.RandomFloat(0.8f, 1.0f, colorSeed + 5u);
        float complementaryTerrainTopSaturation = RandomizerUtillity.RandomFloat(0.5f, 0.7f, colorSeed + 5u);
        
        

        float value = 1.0f;

        Color primary = Color.HSVToRGB(primaryHue, primarySaturation, primaryValue);
        Color secondary = Color.HSVToRGB(secondaryHue, secondarySaturation, secondaryValue);

        Color analogous1 = Color.HSVToRGB(analogous1Hue, analogousSaturation, value);
        Color analogous2 = Color.HSVToRGB(analogous2Hue, analogousSaturation, value);
        Color complementary = Color.HSVToRGB(complementaryHue, complementarySaturation, value);
        Color complementaryTop = Color.HSVToRGB(complementaryHue, complementaryTerrainTopSaturation, value);
        Color fogColor = Color.HSVToRGB(primaryHue, fogSaturation, fogValue);
        Color skyColor = Color.HSVToRGB(primaryHue, fogSaturation, value);

        if (applyColorToTerrain)
        {
            terrainMaterial.SetColor("_KeyColor1", primary);
            terrainMaterial.SetColor("_KeyColor2", secondary);
            terrainMaterial.SetColor("_KeyColor3", secondary);
            terrainMaterial.SetColor("_KeyColor4", secondary);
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
