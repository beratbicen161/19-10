
using UnityEngine;
using UnityEngine.InputSystem;

public class SecurityComputerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject computerCanvas;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float interactionDistance = 3f;

    [SerializeField] private Texture2D cursorTexture;

    private bool computerOpen;

    void Update()
    {
        if (computerOpen)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseComputer();
            }

            return;
        }

        // Puzzle 3 acilmadiysa bilgisayarla etkilesimi engelle.
        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleUnlocked(3))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        bool lookingAtComputer = false;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtComputer =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtComputer);

        if (lookingAtComputer &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenComputer();
        }
    }

    void OpenComputer()
    {
        computerOpen = true;
        computerCanvas.SetActive(true);
        playerMovement.canMove = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (cursorTexture != null)
        {
            Cursor.SetCursor(
                cursorTexture,
                Vector2.zero,
                CursorMode.Auto
            );
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void CloseComputer()
    {
        computerOpen = false;
        computerCanvas.SetActive(false);
        playerMovement.canMove = true;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
