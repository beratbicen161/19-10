
using System.Collections;
using UnityEngine;
using TMPro;

public class PuzzleMonologue : MonoBehaviour
{
    [SerializeField] private TMP_Text monologueText;

    [SerializeField] private float sentenceDuration = 3f;
    [SerializeField] private float delayBetweenSentences = 0.5f;

    private bool hasPlayed = false;

    private string[] sentences =
    {
        "Ne... ne oluyor?!",
        "Sanki bir şey yerinden oynadı...",
        "Buradan çıkmak istiyorum."
    };

    public void StartMonologue()
    {
        if (hasPlayed)
            return;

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
