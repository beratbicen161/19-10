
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
        "Neredeyim ben...? Ne... ne oluyor burada?",
        "Burası bir alışveriş merkezi mi? Benim burada ne işim var?",
        "Bu sessizlik de ne böyle...? Kimse yok mu?!",
        "Bir saniye... Buraya nasıl geldiğimi hatırlamıyorum. Bu nasıl mümkün olabilir?",
        "Biri benimle oyun mu oynuyor...? Burada bir şeyler ters gidiyor.",
        "Tamam... Sakin ol. Önce etrafa bakmalıyım. Belki bir çıkış bulabilirim.",
        "Dur bir dakika... Önümde bir kâğıt var."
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
