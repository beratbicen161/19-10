
using System.Collections;
using UnityEngine;
using TMPro;

public class OpeningSubtitleManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float sentenceDuration = 4f;

    private string[] sentences =
    {
        "Neredeyim ben?",
        "Ne oluyor?",
        "Nasıl geldim buraya?",
        "Çok soğuk burası... Kimse yok mu?",
        "Buradan hemen çıkmam lazım.",
        "Çıkış kapısı yok mu buranın?"
    };

    private IEnumerator Start()
    {
        if (subtitleText == null || playerMovement == null)
        {
            Debug.LogError("OpeningSubtitleManager: Eksik bağlantı!");
            yield break;
        }

        // Yürümeyi kilitle, kamera kontrolü açık kalsın.
        playerMovement.canMove = false;

        subtitleText.gameObject.SetActive(false);

        yield return new WaitForSeconds(startDelay);

        foreach (string sentence in sentences)
        {
            subtitleText.text = sentence;
            subtitleText.gameObject.SetActive(true);

            yield return new WaitForSeconds(sentenceDuration);

            subtitleText.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }

        // Konuşma bitince yürümeyi aç.
        playerMovement.canMove = true;
    }
}
