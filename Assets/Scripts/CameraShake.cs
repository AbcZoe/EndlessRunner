using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Tooltip("請設定搖晃持續時間")]
    public float shakeDuration = 1f; 
    [Tooltip("請設定搖晃曲線")]
    public AnimationCurve shakeCurve;

    public bool start = false;

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            start = false;
            StartCoroutine(Shaking());
        }
    }

    IEnumerator Shaking()
    {
        Vector3 originalPosition = transform.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime;
            float strength = shakeCurve.Evaluate(elapsedTime / shakeDuration);
            transform.position = originalPosition + Random.insideUnitSphere * strength; // Shake intensity
            yield return null;
        }

        transform.localPosition = originalPosition; // Reset to original position
    }

}
