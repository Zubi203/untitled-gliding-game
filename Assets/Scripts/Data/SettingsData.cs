using SaveAndLoadSystem;
using UnityEngine;

[CreateAssetMenu(fileName = "SettingsData", menuName = "Scriptable Objects/SettingsData")]
public class SettingsData : ScriptableObject, ISaveable<SettingsData>
{
    public void Save(ref SettingsData data)
    {
        
    }

    public void Load(SettingsData data)
    {
        
    }
}

[System.Serializable]
public struct Settings
{
    public AudioSettings Audio;
    public VideoSettings Video;
    public GameplaySettings Gameplay;
}

[System.Serializable]
public struct AudioSettings
{
    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;
    public float menuVolume;
}

[System.Serializable]
public struct VideoSettings
{
    public enum Resolution
    {
        R_640_x_480,
        R_800_x_600,
        R_1024_x_768,
        R_1128_x_634,
        R_1280_x_720,
        R_1280_x_1024,
        R_1366_x_768,
        R_1600_x_900,
        R_1680_x_1050,
        R_1760_x_990,
        R_1920_x_1080
    }

    public enum AntiAliasing
    {
        Off,
        AAx2,
        AAx4,
        AAx8
    }

    public enum ShadowQuality
    {
        Low,
        Medium,
        High,
        VeryHigh
    }
    public bool fullscreen;
    public Resolution resolution;
    public AntiAliasing antiAliasing;
    public ShadowQuality shadowQuality;
    public float shadowDistance;
    public float shadowBrightness;
    public bool motionBlur;
    public bool postProcessing;
    public bool screenShake;
}

[System.Serializable]
public struct GameplaySettings
{
    public float horizontalSensitivity;
    public float verticalSensitivity;
    public bool invertX;
    public bool invertY;
    public bool removeHud;
}
