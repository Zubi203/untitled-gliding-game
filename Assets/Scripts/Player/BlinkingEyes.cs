using System.Collections;
using DG.Tweening;
using UnityEngine;

public class BlinkingEyes : MonoBehaviour
{
    [SerializeField] private GameObject eyeLid;
    [SerializeField] private float blinkInterval = 3f;
    float blinkTimer;
    private Vector3 baseScale;

    void Start()
    {
        eyeLid.SetActive(false);
        baseScale = transform.localScale;
    }

    void Update()
    {
        if (blinkTimer > 0)
        {
            blinkTimer -= Time.deltaTime;
        }
        else
        {
            blinkTimer = blinkInterval;
            StartCoroutine(Blink());
        }
    }

    private IEnumerator Blink()
    {
        if (eyeLid == null) yield break;

        eyeLid.SetActive(true);
        transform.DOScaleZ(baseScale.z + 0.1f, 0.07f).From(baseScale.z).SetEase(Ease.Linear);
        transform.DOScaleY(baseScale.y - 0.1f, 0.07f).From(baseScale.y).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.1f);

        eyeLid.SetActive(false);
        transform.DOScale(baseScale, 0.2f).SetEase(Ease.OutBack);
    }
}
