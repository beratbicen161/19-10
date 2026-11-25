
using UnityEngine;
using UnityEngine.InputSystem;

public class ClothingNoteInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public GameObject interactionPrompt;
    public GameObject notePanel;
    public PlayerMovement playerMovement;

    public float interactionDistance = 3f;

    private bool isReading = false;

    void Start()
    {
        interactionPrompt.SetActive(false);
        notePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isReading)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseNote();
            }

            return;
        }

        // Puzzle 1 tamamlanmadan notla etkilesim kurulamaz.
        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleUnlocked(2))
        {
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

        interactionPrompt.SetActive(lookingAtNote);

        if (lookingAtNote && Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenNote();
        }
    }

    void OpenNote()
    {
        isReading = true;

        interactionPrompt.SetActive(false);
        notePanel.SetActive(true);

        playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CloseNote()
    {
        isReading = false;

        notePanel.SetActive(false);

        playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
