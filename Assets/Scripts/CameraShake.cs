using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Camera))]
public class CameraShake : MonoBehaviour
{
    private bool isShaking = false;
    private float magnitude;

    void Start()
    {
        GlobalEvents globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        globalEvents.ShakeCamera.AddListener(InvokeShake);
    }

    private void InvokeShake(float magnitude, float duration)
    {
        if (isShaking) return;

        this.magnitude = magnitude;
        StartCoroutine(Shake(duration)); 
    }

    private IEnumerator Shake(float duration)
    {
        isShaking = true;
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            magnitude = Mathf.Lerp(magnitude, 0f, elapsed / duration);
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
        isShaking = false;
    }
}
