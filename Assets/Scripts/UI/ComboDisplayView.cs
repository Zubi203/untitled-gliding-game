using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

[RequireComponent(typeof(TMP_Text))]
public class ComboDisplayView : MonoBehaviour
{
    public enum comboTiers
    {
        Low,
        Medium,
        High
    }
    [SerializeField] private Dictionary<comboTiers, int> fonts = new Dictionary<comboTiers, int>
    {
        {comboTiers.Low, 54},
        {comboTiers.Medium, 62},
        {comboTiers.High, 72}
    };
    [SerializeField] private Dictionary<comboTiers, Color> colors = new Dictionary<comboTiers, Color>
    {
        {comboTiers.Low, Color.white},
        {comboTiers.Medium, Color.yellow},
        {comboTiers.High, Color.orange}
    };
    [SerializeField] private Dictionary<comboTiers, string> messages = new Dictionary<comboTiers, string>
    {
        {comboTiers.Low, "Nice"},
        {comboTiers.Medium, "Great"},
        {comboTiers.High, "Perfect!"}
    };
    [SerializeField] private float messageDisplayDuration = 1f;
    private RectTransform rectTransform;
    private TMP_Text textDisplay;
    private CanvasGroup canvasGroup;
    private float messageDisplayTimer;
    private bool messageActive = false;
    private Vector2 baseAnchorPos;

    void Start()
    {
        textDisplay = GetComponent<TMP_Text>();
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if(rectTransform != null)
        {
            baseAnchorPos = rectTransform.anchoredPosition;
        }

        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).BoostComboActivated.AddListener(OnComboDetected);
    }

    void OnDestroy()
    {
        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).BoostComboActivated.RemoveListener(OnComboDetected);
    }

    private void OnComboDetected(comboTiers comboTier)
    {
        textDisplay.text = messages[comboTier];
        textDisplay.fontSize = fonts[comboTier];
        textDisplay.color = colors[comboTier];
        messageDisplayTimer = messageDisplayDuration;
        messageActive = true;

        if (rectTransform == null) return;
        rectTransform.DOScaleX(1, 0.2f).From(0).SetEase(Ease.OutBack);
        rectTransform.DOScaleY(1, 0.5f).From(0).SetEase(Ease.OutBack);

        if (canvasGroup == null) return;
        canvasGroup.DOFade(1, 0.2f).From(0);
    }

    private void Update()
    {
        if (messageDisplayTimer > 0f)
        {
            messageDisplayTimer -= Time.deltaTime;
        }
        else
        {
            if (messageActive)
            {
                MessageExpired();
            }
        }
    }

    private void MessageExpired()
    {
        messageActive = false;
        textDisplay.text = "";

        if (rectTransform == null) return;
        rectTransform.anchoredPosition = baseAnchorPos;
        rectTransform.DOAnchorPosY(baseAnchorPos.y - 30, 0.4f).SetEase(Ease.OutCubic);

        if (canvasGroup == null) return;
        canvasGroup.DOFade(1, 0.4f);
    }
}
