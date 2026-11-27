
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirthdayCakeInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;

    [Header("Candle Effects")]
    [SerializeField] private GameObject[] candleFlames;
    [SerializeField] private GameObject candleLight;

    [Header("Lighter Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lighterSound;
    [SerializeField] private float lightingDelay = 0.4f;

    [Header("Birthday Music")]
    [SerializeField] private AudioSource birthdayMusicSource;
    [SerializeField] private AudioClip birthdayMusic;

    [Header("Puzzle 4 Finale")]
    [SerializeField] private Puzzle4Monologue puzzle4Monologue;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 3f;

    private bool candlesLit = false;
    private bool isLighting = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        foreach (GameObject flame in candleFlames)
        {
            if (flame != null)
                flame.SetActive(false);
        }

        if (candleLight != null)
            candleLight.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || candlesLit || isLighting)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(4))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        if (!LighterInteraction.HasLighter)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtCake = false;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtCake =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtCake);

        if (lookingAtCake &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(LightCandlesSequence());
        }
    }

    private IEnumerator LightCandlesSequence()
    {
        isLighting = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (audioSource != null && lighterSound != null)
            audioSource.PlayOneShot(lighterSound);

        yield return new WaitForSeconds(lightingDelay);

        foreach (GameObject flame in candleFlames)
        {
            if (flame != null)
                flame.SetActive(true);
        }

        if (candleLight != null)
            candleLight.SetActive(true);

        candlesLit = true;

        Debug.Log("Pastanın 7 mumu yakıldı!");

        if (birthdayMusicSource != null && birthdayMusic != null)
        {
            birthdayMusicSource.clip = birthdayMusic;
            birthdayMusicSource.loop = false;
            birthdayMusicSource.Play();

            yield return new WaitWhile(
                () => birthdayMusicSource.isPlaying
            );

            Debug.Log("Doğum günü melodisi tamamlandı!");
        }

        if (puzzle4Monologue != null)
        {
            puzzle4Monologue.PlayMonologue();
        }
        else
        {
            Debug.LogWarning("Puzzle4Monologue atanmamış!");
        }

        isLighting = false;
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
