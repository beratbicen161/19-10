
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClothingRegisterInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider registerCollider;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject assemblyPanel;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 3f;

    [Header("Puzzle 2 Events")]
    [SerializeField] private GameObject secretNotePanel;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private Puzzle2Monologue puzzleMonologue;
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private float shakeDuration = 5f;

    private bool isOpen = false;
    private bool eventPlayed = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (assemblyPanel != null)
            assemblyPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseRegister();
            }

            return;
        }

        bool lookingAtRegister = false;

        if (ReceiptManager.Instance != null &&
            ReceiptManager.Instance.HasAllPieces() &&
            playerCamera != null &&
            registerCollider != null)
        {
            Ray ray = new Ray(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );

            lookingAtRegister = Physics.Raycast(
                ray,
                out RaycastHit hit,
                interactionDistance
            ) && hit.collider == registerCollider;
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtRegister);

        if (lookingAtRegister &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenRegister();
        }
    }

    private void OpenRegister()
    {
        if (assemblyPanel == null)
        {
            Debug.LogWarning("Assembly Panel atanmadi!");
            return;
        }

        isOpen = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        assemblyPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseRegister()
    {
        bool noteWasOpened =
            secretNotePanel != null &&
            secretNotePanel.activeInHierarchy;

        isOpen = false;

        if (assemblyPanel != null)
            assemblyPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (noteWasOpened && !eventPlayed)
        {
            if (PuzzleManager.Instance != null &&
                PuzzleManager.Instance.IsPuzzleActive(2))
            {
                eventPlayed = true;

                PuzzleManager.Instance.CompletePuzzle(2);

                StartCoroutine(PlayPuzzleEvent());
            }
        }
    }

    private IEnumerator PlayPuzzleEvent()
    {
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }

        yield return new WaitForSeconds(2f);

        if (exitDoorManager != null)
        {
            exitDoorManager.UnlockPart(1);
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, shakeDuration - 2f)
        );

        if (puzzleMonologue != null)
        {
            puzzleMonologue.StartMonologue();
        }
    }
}
