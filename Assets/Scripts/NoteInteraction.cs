
using UnityEngine;
using UnityEngine.InputSystem;

public class NoteInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider noteCollider;
    [SerializeField] private GameObject notePanel;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float interactionDistance = 3f;

    private bool noteIsOpen = false;

    private void Start()
    {
        interactionPrompt.SetActive(false);
        notePanel.SetActive(false);
    }

    private void Update()
    {
        if (noteIsOpen)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseNote();
            }

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtNote = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == noteCollider;
        

        interactionPrompt.SetActive(lookingAtNote);

        if (lookingAtNote &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenNote();
        }
    }

    private void OpenNote()
    {
        noteIsOpen = true;

        interactionPrompt.SetActive(false);
        notePanel.SetActive(true);

        playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseNote()
    {
        noteIsOpen = false;

        notePanel.SetActive(false);
        playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
