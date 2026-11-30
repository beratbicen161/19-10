
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle6Monologue : MonoBehaviour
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
        "Bu ses... Sanki daha önce de duymuştum.",
        "Neden para çekmek zorunda olduğumu hatırlayamıyorum?",
        "Her şey birbirine bağlanıyor... Ama hâlâ eksik bir şey var."
    };

    private bool hasPlayed = false;

    public void PlayMonologue()
    {
        if (hasPlayed)
            return;

        if (subtitleText == null)
        {
            Debug.LogError("Puzzle 6 Subtitle Text atanmamış!");
            return;
        }

        hasPlayed = true;
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // Kamera sarsıntısının bitmesini bekle.
        yield return new WaitForSeconds(minimumShakeWait);

        AudioSource doorSound = null;
        AudioSource shakeSound = null;

        if (exitDoorManager != null)
            doorSound = exitDoorManager.GetComponent<AudioSource>();

        if (cameraShake != null)
            shakeSound = cameraShake.GetComponent<AudioSource>();

        // Kapı ve sarsıntı seslerinin bitmesini bekle.
        while ((doorSound != null && doorSound.isPlaying) ||
               (shakeSound != null && shakeSound.isPlaying))
        {
            yield return null;
        }

        // İç monolog başlar.
        foreach (string line in lines)
        {
            subtitleText.text = line;
            subtitleText.gameObject.SetActive(true);

            yield return new WaitForSeconds(lineDuration);

            subtitleText.gameObject.SetActive(false);

            yield return new WaitForSeconds(pauseBetweenLines);
        }

        subtitleText.text = "";

        // 6. bulmacayı tamamla.
        if (PuzzleManager.Instance != null)
        {
            PuzzleManager.Instance.CompletePuzzle(6);
            Debug.Log("Puzzle 6 tamamlandı. Puzzle 7 açıldı.");
        }
        else
        {
            Debug.LogWarning("PuzzleManager bulunamadı!");
        }
    }
}
