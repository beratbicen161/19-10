
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle3Monologue : MonoBehaviour
{
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private float lineDuration = 3f;
    [SerializeField] private float pauseBetweenLines = 0.5f;

    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private ExitDoorManager exitDoorManager;

    private readonly string[] lines =
    {
        "Süt, yumurta, un, mumlar...",
        "Kafayı yemek üzereyim."
    };

    private bool hasPlayed = false;

    public void PlayMonologue()
    {
        if (hasPlayed) return;

        if (subtitleText == null)
        {
            Debug.LogError("Puzzle 3 Monologue Text atanmamış!");
            return;
        }

        hasPlayed = true;
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        if (cameraShake != null)
            cameraShake.Shake();

        if (exitDoorManager != null)
            exitDoorManager.UnlockPart(2);

        yield return new WaitForSeconds(0.8f);

        foreach (string line in lines)
        {
            subtitleText.text = line;
            subtitleText.gameObject.SetActive(true);

            yield return new WaitForSeconds(lineDuration);

            subtitleText.gameObject.SetActive(false);

            yield return new WaitForSeconds(pauseBetweenLines);
        }
    }
}
