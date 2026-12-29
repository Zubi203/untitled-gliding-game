using UnityEngine;

public class ColorGenerator : MonoBehaviour
{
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

    [SerializeField] private Material terrainMaterial;
    [SerializeField] private bool applyColorToTerrain = true;
    [SerializeField] private Material skyMaterial;
    [SerializeField] private Material portalMaterial;

    public void SetMapColors(uint seed, int generatorIdx)
    {
        if (terrainMaterial == null || skyMaterial == null || portalMaterial == null) return;

        uint colorSeed = seed + (uint)(generatorIdx * 7919);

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
        float secondaryHueOffset = RandomizerUtillity.RandomFloat(0.075f, 0.235f, colorSeed + 6u) * multiplier;
        float secondaryHue = Mathf.Repeat(primaryHue + secondaryHueOffset, 1f);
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

        //Set Fog and Sky Color
        float blueHue = 0.65f;
        float skyHue = blueHue;
        if ((primaryHue > blueHue && secondaryHue < blueHue) || (primaryHue < blueHue && secondaryHue > blueHue))
        {
            skyHue = Mathf.Repeat(secondaryHue + secondaryHueOffset, 1f);
        }
        else
        {
            if (secondaryHue < blueHue)
            {
                if (secondaryHueOffset > 0)
                {
                    skyHue = Mathf.Repeat(secondaryHue + (blueHue - secondaryHue) / 2f, 1f);
                }
                else
                {
                    float offset = ((1f - blueHue) + secondaryHue) / 2;
                    skyHue = Mathf.Repeat(secondaryHue - offset, 1f);
                }
            }
            else if (secondaryHue > blueHue)
            {
                if (secondaryHueOffset > 0)
                {
                    float offset = ((1f - secondaryHue) + blueHue) / 2f;
                    skyHue = Mathf.Repeat(secondaryHue + offset, 1f);
                }
                else
                {
                    skyHue = Mathf.Repeat(secondaryHue - (secondaryHue -  blueHue) / 2f, 1f);
                }
            }
        }

        Color primary = Color.HSVToRGB(primaryHue, primarySaturation, primaryValue);
        Color secondary = Color.HSVToRGB(secondaryHue, secondarySaturation, secondaryValue);
        Color fogColor = Color.HSVToRGB(skyHue, 0.2f, 1f);
        Color skyColor = Color.HSVToRGB(skyHue, 0.2f, 1f);

        if (applyColorToTerrain)
        {
            terrainMaterial.SetColor("_KeyColor1", primary);
            terrainMaterial.SetColor("_KeyColor2", secondary);
            terrainMaterial.SetColor("_KeyColor3", secondary);
            terrainMaterial.SetColor("_KeyColor4", secondary);
        }
        skyMaterial.SetColor("_SkyColor", skyColor);
        portalMaterial.SetColor("_PortalColor", primary);

        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0005f;
    }
}
