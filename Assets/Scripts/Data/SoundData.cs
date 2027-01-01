using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "SoundData", menuName = "Scriptable Objects/SoundData")]
public class SoundData : ScriptableObject
{
    [Header("Mixer Groups")]
    public AudioMixerGroup SoundEffectsMixer;
    public AudioMixerGroup ScoreSoundsMixer;
    public AudioMixerGroup UIMixer;

    [Header("Player")]
    public AudioClip Flap;
    public AudioClip BoostBoom;
    public AudioClip BoostGain;
    public AudioClip BoostReady;
    public AudioClip Crash;

    [Header("Environment")]
    public AudioClip AirWoosh;

    [Header("UI")]
    public AudioClip ButtonHover;
    public AudioClip ButtonPress;
    public AudioClip SliderChange;
    public AudioClip ComboLow;
    public AudioClip ComboMedium;
    public AudioClip ComboHigh;

}
