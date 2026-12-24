using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Camera))]
public class CameraShake : MonoBehaviour
{
    private bool isShaking = false;
    private float magnitude;
    private float persistentShakeMagnitude = 0;
    private Vector3 persistentOffset, shakeOffset, originalPos;

    void Start()
    {
        GlobalEvents globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        globalEvents.ShakeCamera.AddListener(InvokeShake);
        globalEvents.ShakeCameraPersistent.AddListener(InvokePersistentShake);

        originalPos = transform.localPosition;
    }

    private void InvokeShake(float magnitude, float duration)
    {
        if (isShaking) return;

        this.magnitude = magnitude;
        StartCoroutine(Shake(duration)); 
    }

    private void InvokePersistentShake(float magnitude)
    {
        persistentShakeMagnitude = magnitude;
    }

    private IEnumerator Shake(float duration)
    {
        isShaking = true;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            magnitude = Mathf.Lerp(magnitude, 0f, elapsed / duration);

            shakeOffset = GetRandomOffset(magnitude);

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        isShaking = false;
    }

    private void Update()
    {
        persistentOffset = GetRandomOffset(persistentShakeMagnitude);
        Vector3 targetPos = originalPos + persistentOffset + shakeOffset;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * 35f);
    }

    private Vector3 GetRandomOffset(float offsetMagnitude)
    {
        float x = Random.Range(-1f, 1f) * offsetMagnitude;
        float y = Random.Range(-1f, 1f) * offsetMagnitude;
        float z = Random.Range(-1f, 1f) * offsetMagnitude;
        return new Vector3(x, y, z);
    }
}
