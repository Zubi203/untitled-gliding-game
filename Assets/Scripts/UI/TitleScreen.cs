using PooledAudioSystem;
using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private AudioClip buttonSound;
    public void PlayButtonPressed()
    {
        SceneLoader sceneLoader = ServiceLocator.Instance.GetService<SceneLoader>();
        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TestLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TestLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TitleScreen)
            .Perform();
    }

    public void ButtonPress()
    {
        AudioManager audioManager = ServiceLocator.Instance.GetService<AudioManager>();

        audioManager.CreateSound(buttonSound)
            .WithRandomPitch(0.1f)
            .Play();
    }
}
