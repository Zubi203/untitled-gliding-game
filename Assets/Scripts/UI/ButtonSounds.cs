using System.Text.Encodings.Web;
using PooledAudioSystem;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class ButtonSounds : MonoBehaviour
{
    const float buttonSoundCooldown = 0.05f;
    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData;
    private VisualElement root;
    private VisualElement lastHighlightedElement;
    private float lastHighlightedTime;
    private float lastSliderTickTime;
    private PanelRenderer panelRenderer;

    private void OnEnable()
    {
        soundData = Resources.Load<SoundData>(nameof(SoundData));
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        UnregisterCallbacks();

        if (panelRenderer == null) return;

        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void UnregisterCallbacks()
    {
        if (root == null) return;
        root.UnregisterCallback<PointerEnterEvent>(ButtonEnter, TrickleDown.TrickleDown);
        root.UnregisterCallback<PointerDownEvent>(ButtonPress, TrickleDown.TrickleDown);
        root.UnregisterCallback<FocusInEvent>(ButtonFocus, TrickleDown.TrickleDown);
        root.UnregisterCallback<NavigationSubmitEvent>(ButtonNavigationSubmit, TrickleDown.TrickleDown);

        root.UnregisterCallback<ChangeEvent<bool>>(OnTogglePressed);
        root.UnregisterCallback<ChangeEvent<int>>(OnSliderIntChanged);
        root.UnregisterCallback<ChangeEvent<float>>(OnSliderChanged);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        this.root = root;
        root.RegisterCallback<PointerEnterEvent>(ButtonEnter, TrickleDown.TrickleDown);
        root.RegisterCallback<PointerDownEvent>(ButtonPress, TrickleDown.TrickleDown);
        root.RegisterCallback<FocusInEvent>(ButtonFocus, TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationSubmitEvent>(ButtonNavigationSubmit, TrickleDown.TrickleDown);

        root.RegisterCallback<ChangeEvent<bool>>(OnTogglePressed);
        root.RegisterCallback<ChangeEvent<int>>(OnSliderIntChanged);
        root.RegisterCallback<ChangeEvent<float>>(OnSliderChanged);
    }

    private bool IsTargetValid(VisualElement target, out VisualElement control)
    {
        control = null;

        if (!target.enabledSelf) return false;

        for (var current = target; current != null; current = current.parent)
        {
            if (current is Button or Toggle or SliderInt or Slider)
            {
                control = current;
                return true;
            }
        }
        
        return false;
    }

    private void OnTogglePressed(ChangeEvent<bool> evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        PlaySound(soundData.ButtonPress);
    }

    private void OnSliderChanged(ChangeEvent<float> evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if(Time.unscaledTime - lastSliderTickTime < buttonSoundCooldown) return;
        lastSliderTickTime = Time.unscaledTime;

        PlaySound(soundData.SliderChange);
    }

    private void OnSliderIntChanged(ChangeEvent<int> evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if(Time.unscaledTime - lastSliderTickTime < buttonSoundCooldown) return;
        lastSliderTickTime = Time.unscaledTime;

        PlaySound(soundData.SliderChange);
    }

    private void ButtonEnter(PointerEnterEvent evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if (!CanPlaySound(control)) return;

        PlaySound(soundData.ButtonHover);
    }

    private void ButtonPress(PointerDownEvent evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if (!CanPlaySound(control)) return;

        PlaySound(soundData.ButtonPress);
    }

    private void ButtonFocus(FocusInEvent evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if (!CanPlaySound(control)) return;

        PlaySound(soundData.ButtonHover);
    }

    private void ButtonNavigationSubmit(NavigationSubmitEvent evt)
    {
        if (!IsTargetValid(evt.target as VisualElement, out VisualElement control)) return;

        if (!CanPlaySound(control)) return;

        PlaySound(soundData.ButtonPress);
    }

    private bool CanPlaySound(VisualElement targetElement)
    {
        if (!targetElement.enabledInHierarchy) return false;

        if (lastHighlightedElement == targetElement || (Time.unscaledTime - lastHighlightedTime) < buttonSoundCooldown) return false;

        lastHighlightedElement = targetElement;
        lastHighlightedTime = Time.unscaledTime; 
        return true;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioManager == null || clip == null) return;

        audioManager
                .CreateSound(clip)
                .SetMixerGroup(soundData.UIMixer)
                .Play();
    }
}
