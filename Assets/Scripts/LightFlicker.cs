
using System.Collections;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [Header("Light")]
    [SerializeField] private Light targetLight;

    [Header("Flicker Settings")]
    [SerializeField] private float minWaitTime = 5f;
    [SerializeField] private float maxWaitTime = 12f;
    [SerializeField] private float flickerSpeed = 0.08f;
    [SerializeField] private int minFlickers = 2;
    [SerializeField] private int maxFlickers = 5;

    private float originalIntensity;

    private void Start()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }

        if (targetLight == null)
        {
            Debug.LogWarning("LightFlicker: Light component not found!");
            enabled = false;
            return;
        }

        originalIntensity = targetLight.intensity;
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(waitTime);

            int flickerCount = Random.Range(minFlickers, maxFlickers + 1);

            for (int i = 0; i < flickerCount; i++)
            {
                targetLight.intensity = 0f;
                yield return new WaitForSeconds(flickerSpeed);

                targetLight.intensity = originalIntensity;
                yield return new WaitForSeconds(flickerSpeed);
            }
        }
    }

    private void OnDisable()
    {
        if (targetLight != null)
        {
            targetLight.intensity = originalIntensity;
        }
    }
}
