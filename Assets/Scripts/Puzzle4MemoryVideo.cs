
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Puzzle4MemoryVideo : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject videoRawImage;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Puzzle 5 Reveal")]
    [SerializeField] private Puzzle5RevealManager puzzle5RevealManager;

    private CanvasGroup canvasGroup;
    private bool hasPlayed = false;

    private void Awake()
    {
        canvasGroup = videoRawImage.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = videoRawImage.AddComponent<CanvasGroup>();

        videoRawImage.SetActive(false);
    }

    public void PlayMemory()
    {
        if (hasPlayed)
            return;

        hasPlayed = true;
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        videoRawImage.SetActive(true);
        canvasGroup.alpha = 0f;

        videoPlayer.Play();

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;

        while (videoPlayer.isPlaying)
            yield return null;

        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }

        videoRawImage.SetActive(false);

        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.CompletePuzzle(4);

        if (puzzle5RevealManager != null)
            puzzle5RevealManager.RevealPuzzle5();

        Debug.Log("4. bulmaca tamamlandı! 5. bulmaca açıldı.");
    }
}
