
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FishDropInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public Camera playerCamera;
    public GameObject interactionPrompt;
    public GameObject aquariumFish;
    public float interactionDistance = 3f;

    [Header("Puzzle 5 Completion")]
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private CameraShake cameraShake;

    [Header("Phone Reveal")]
    [SerializeField] private GameObject phone;
    [SerializeField] private float phoneRevealDelay = 0.6f;

    private bool fishPlaced = false;

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (aquariumFish != null)
            aquariumFish.SetActive(false);

        if (phone != null)
            phone.SetActive(false);
    }

    void Update()
    {
        if (fishPlaced || Keyboard.current == null)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(5) ||
            !FishPickupInteraction.HasFish)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtAquarium = false;

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            lookingAtAquarium =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtAquarium);

        if (lookingAtAquarium &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            PlaceFish();
        }
    }

    void PlaceFish()
    {
        fishPlaced = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (aquariumFish != null)
            aquariumFish.SetActive(true);

        if (cameraShake != null)
            cameraShake.Shake();

        if (exitDoorManager != null)
            exitDoorManager.UnlockPart(4);

        StartCoroutine(RevealPhone());

        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.CompletePuzzle(5);

        Debug.Log(
            "Puzzle 5 tamamlandı! " +
            "6. bulmaca aktif edildi."
        );
    }

    private IEnumerator RevealPhone()
    {
        yield return new WaitForSeconds(phoneRevealDelay);

        if (phone != null)
        {
            phone.SetActive(true);
            Debug.Log("Puzzle 5: Telefon ortaya çıktı.");
        }
    }

    void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
