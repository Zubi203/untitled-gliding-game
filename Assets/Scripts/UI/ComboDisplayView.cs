using TMPro;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(TMP_Text))]
public class ComboDisplayView : MonoBehaviour
{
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

    private void OnComboDetected(string comboMessage)
    {
        textDisplay.text = comboMessage;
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
