
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle8Monologue : MonoBehaviour
{
    [Header("Subtitles")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private float lineDuration = 3f;
    [SerializeField] private float pauseBetweenLines = 0.5f;

    [Header("Existing Systems")]
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private ExitDoorManager exitDoorManager;

    [Header("Timing")]
    [SerializeField] private float minimumShakeWait = 0.6f;

    private readonly string[] lines =
    {
        "İşte bu... Buradan çıkmamı sağlayacak anahtar.",
        "Artık her şeyi hatırlıyorum... O gece, o kaza...",
        "Ne olursa olsun, bu kapının ardında ne olduğunu öğrenmeliyim."
    };

    private bool hasPlayed = false;

    public bool HasFinished { get; private set; } = false;

    public void PlayMonologue()
    {
        if (hasPlayed)
            return;

        if (subtitleText == null)
        {
            Debug.LogError(
                "Puzzle 8: Subtitle Text atanmamış!"
            );
            return;
        }

        hasPlayed = true;
        HasFinished = false;

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(minimumShakeWait);

        AudioSource doorSound = null;
        AudioSource shakeSound = null;

        if (exitDoorManager != null)
            doorSound = exitDoorManager.GetComponent<AudioSource>();

        if (cameraShake != null)
            shakeSound = cameraShake.GetComponent<AudioSource>();

        while ((doorSound != null && doorSound.isPlaying) ||
               (shakeSound != null && shakeSound.isPlaying))
        {
            yield return null;
        }

        foreach (string line in lines)
        {
            subtitleText.text = line;
            subtitleText.gameObject.SetActive(true);

            yield return new WaitForSeconds(lineDuration);

            subtitleText.gameObject.SetActive(false);

            yield return new WaitForSeconds(pauseBetweenLines);
        }

        subtitleText.text = "";
        HasFinished = true;

        Debug.Log("Puzzle 8: Son iç monolog tamamlandı.");
    }
}
