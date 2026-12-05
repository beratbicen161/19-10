
using System.Collections;
using UnityEngine;
using TMPro;

public class Puzzle2MemoryMonologue : MonoBehaviour
{
    [SerializeField] private TMP_Text monologueText;
    [SerializeField] private float sentenceDuration = 3f;
    [SerializeField] private float delayBetweenSentences = 0.5f;

    private bool hasPlayed = false;

    private readonly string[] sentences =
    {
        "Rüyada mıyım acaba?",
        "Anlam veremiyorum..."
    };

    public void StartMonologue()
    {
        if (hasPlayed || monologueText == null) return;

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
    }
}
