using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GlobalEvents", menuName = "Scriptable Objects/GlobalEvents")]
public class GlobalEvents : ScriptableObject
{
    public UnityEvent PlayerCrashed;
    public UnityEvent PauseGame;
    public UnityEvent<float, float> ShakeCamera;
    public UnityEvent<float> ShakeCameraPersistent;
    public UnityEvent<ComboDisplayView.comboTiers> BoostComboActivated;
    public UnityEvent LoadFinished;
    public UnityEvent PlayButtonPressed;
}
