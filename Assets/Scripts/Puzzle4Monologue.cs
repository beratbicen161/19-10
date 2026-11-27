
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle4Monologue : MonoBehaviour
{
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private float lineDuration = 3f;
    [SerializeField] private float pauseBetweenLines = 0.5f;

    [Header("Camera Shake and Door")]
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private ExitDoorManager exitDoorManager;

    [Header("Timing")]
    [SerializeField] private float delayBeforeMonologue = 2f;

    [Header("Memory Video")]
    [SerializeField] private Puzzle4MemoryVideo memoryVideo;

    private readonly string[] lines =
    {
        "Bu melodi... Neden bu kadar tanıdık geliyor?",
        "Bir doğum günü... Sanki çok önemli bir şeyi unuttum.",
        "Ne kadar uğraşsam da hatırlayamıyorum... Burada neler oluyor?"
    };

    private bool hasPlayed = false;

    public void PlayMonologue()
    {
        if (hasPlayed)
            return;

        if (subtitleText == null)
        {
            Debug.LogError("Puzzle 4 Monologue Text atanmamış!");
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
            exitDoorManager.UnlockPart(3);

        yield return new WaitForSeconds(delayBeforeMonologue);

        foreach (string line in lines)
        {
            subtitleText.text = line;
            subtitleText.gameObject.SetActive(true);

            yield return new WaitForSeconds(lineDuration);

            subtitleText.gameObject.SetActive(false);

            yield return new WaitForSeconds(pauseBetweenLines);
        }

        if (memoryVideo != null)
            memoryVideo.PlayMemory();
        else
            Debug.LogWarning("Puzzle4MemoryVideo atanmamış!");
    }
}
