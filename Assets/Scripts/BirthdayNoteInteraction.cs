
using UnityEngine;
using UnityEngine.InputSystem;

public class BirthdayNoteInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject notePanel;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 3f;

    private bool isReading = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (notePanel != null)
            notePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isReading)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseNote();

            return;
        }

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleUnlocked(4))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtNote = false;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtNote =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtNote);

        if (lookingAtNote && Keyboard.current.eKey.wasPressedThisFrame)
            OpenNote();
    }

    private void OpenNote()
    {
        isReading = true;

        interactionPrompt.SetActive(false);
        notePanel.SetActive(true);

        playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseNote()
    {
        isReading = false;

        notePanel.SetActive(false);
        playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
