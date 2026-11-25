
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle2Monologue : MonoBehaviour
{
    [SerializeField] private TMP_Text monologueText;
    [SerializeField] private float sentenceDuration = 3f;
    [SerializeField] private float delayBetweenSentences = 0.5f;

    [Header("Memory Video")]
    [SerializeField] private Puzzle2MemoryVideoController memoryVideoController;

    private bool hasPlayed = false;

    private readonly string[] sentences =
    {
        "Yine aynı sarsıntı...",
        "Bu sefer ne değişti?",
        "Az önceki ses... yine kapıdan mı geldi?",
        "İlk notta her bir bulmaca beni çıkışa biraz daha yaklaştıracak diyordu.",
        "Ama bu saat... 19:10...",
        "Neden sürekli karşıma çıkıyor?"
    };

    public void StartMonologue()
    {
        if (hasPlayed) return;

        if (monologueText == null)
        {
            Debug.LogError("Puzzle 2 Monologue Text atanmamış!");
            return;
        }

        hasPlayed = true;
        StartCoroutine(PlayMonologue());
    }

    private IEnumerator PlayMonologue()
    {
        foreach (string sentence in sentences)
        {
            monologueText.text = sentence;
            monologueText.gameObject.SetActive(true);

            yield return new WaitForSeconds(sentenceDuration);

            monologueText.gameObject.SetActive(false);

            yield return new WaitForSeconds(delayBetweenSentences);
        }

        if (memoryVideoController != null)
        {
            memoryVideoController.PlayMemoryVideo();
        }
        else
        {
            Debug.LogWarning("Memory Video Controller atanmamış!");
        }
    }
}
