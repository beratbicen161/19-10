using System.Collections;
using UnityEngine;

public class Puzzle4RevealManager : MonoBehaviour
{
    [Header("Reveal Objects")]
    [SerializeField] private GameObject birthdayCake;
    [SerializeField] private GameObject birthdayNote;

    [Header("Audio")]
    [SerializeField] private AudioSource birthdayMusicSource;
    [SerializeField] private float musicDuration = 6f;

    private bool revealed = false;

    private void Start()
    {
        if (birthdayCake != null)
            birthdayCake.SetActive(false);

        if (birthdayNote != null)
            birthdayNote.SetActive(false);
    }

    public void RevealPuzzle4()
    {
        if (revealed)
            return;

        revealed = true;

        if (birthdayCake != null)
            birthdayCake.SetActive(true);

        if (birthdayNote != null)
            birthdayNote.SetActive(true);

        if (birthdayMusicSource != null)
            StartCoroutine(PlayBirthdayMusic());
    }

    private IEnumerator PlayBirthdayMusic()
    {
        birthdayMusicSource.Play();

        yield return new WaitForSeconds(musicDuration);

        birthdayMusicSource.Stop();
    }
}