
using UnityEngine;
using UnityEngine.InputSystem;

public class SafeKeyPickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider keyCollider;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Safe Systems")]
    [SerializeField] private SafeCombinationLock safeCombinationLock;
    [SerializeField] private SafeDoorController safeDoorController;

    [Header("Existing Systems")]
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private CameraShake cameraShake;

    [Header("Puzzle 8 Monologue")]
    [SerializeField] private Puzzle8Monologue puzzle8Monologue;

    private bool hasKey = false;

    public bool HasKey => hasKey;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        bool puzzleActive =
            PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleActive(8);

        bool safeUnlocked =
            safeCombinationLock != null &&
            safeCombinationLock.IsUnlocked;

        bool doorOpen =
            safeDoorController != null &&
            safeDoorController.IsOpen;

        if (!puzzleActive ||
            !safeUnlocked ||
            !doorOpen ||
            hasKey)
        {
            HidePrompt();
            return;
        }

        if (playerCamera == null || keyCollider == null)
        {
            HidePrompt();
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            interactionDistance
        );

        bool lookingAtKey = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == keyCollider)
            {
                lookingAtKey = true;
                break;
            }
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtKey);

        if (lookingAtKey &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            PickUpKey();
        }
    }

    private void PickUpKey()
    {
        if (hasKey)
            return;

        hasKey = true;

        HidePrompt();

        Debug.Log("Puzzle 8: Son anahtar alındı!");

        if (exitDoorManager != null)
            exitDoorManager.UnlockPart(7);

        if (cameraShake != null)
            cameraShake.Shake();

        if (puzzle8Monologue != null)
            puzzle8Monologue.PlayMonologue();
        else
            Debug.LogWarning(
                "Puzzle 8: Monolog referansı eksik!"
            );

        gameObject.SetActive(false);
    }

    private void HidePrompt()
    {
        if (interactionPrompt != null &&
            interactionPrompt.activeSelf)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void OnDisable()
    {
        HidePrompt();
    }
}
