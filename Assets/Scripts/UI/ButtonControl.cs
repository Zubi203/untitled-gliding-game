using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public abstract class ButtonControl : MonoBehaviour
{
    private string hiddenSelectorName = "hidden";
    protected UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private VisualElement root;

    private PanelRenderer panelRenderer;
    void OnEnable()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnDisable()
    {
        UnregisterButtons();

        if (panelRenderer == null) return;

        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        this.root = root;
        RegisterButtons();
    }


    protected abstract void RegisterButtons();

    protected abstract void UnregisterButtons();

    protected void ConnectButton(string buttonName, Action onClickAction)
    {
        if (root == null) return;

        Button button = root.Q<Button>(buttonName);
        if (button != null) button.clicked += onClickAction;
    }

    protected void DisconnectButton(string buttonName, Action onClickAction)
    {
        if (root == null) return;
        
        Button button = root.Q<Button>(buttonName);
        if (button != null) button.clicked -= onClickAction;
    }

    protected void HideElement(string elementName)
    {
        if (root == null) return;

        VisualElement element = root.Q<VisualElement>(elementName);

        if(element == null) return;

        element.AddToClassList(hiddenSelectorName);
    }

    protected void ShowElement(string elementName)
    {
        if (root == null) return;

        VisualElement element = root.Q<VisualElement>(elementName);

        if(element == null) return;

        element.RemoveFromClassList(hiddenSelectorName);
    }
}
