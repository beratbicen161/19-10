
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using TMPro;

public class SecondComputerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject computerCanvas;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float interactionDistance = 3f;

    [SerializeField] private Texture2D cursorTexture;

    [SerializeField] private GameObject passwordPanel;
    [SerializeField] private GameObject desktopPanel;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private GameObject errorText;

    [SerializeField] private SecondComputerAppsManager appsManager;

    [SerializeField] private UnityEvent onPuzzle3Completed;

    private bool computerOpen;
    private bool puzzle3Completed;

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

        // Puzzle 3 acilmadiysa bilgisayar kilitli kalir.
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

        if (appsManager != null)
            appsManager.ResetNotesTracking();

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
        bool shouldCompletePuzzle =
            !puzzle3Completed &&
            desktopPanel.activeSelf &&
            appsManager != null &&
            appsManager.NotesOpenedThisSession;

        computerOpen = false;

        passwordPanel.SetActive(true);
        desktopPanel.SetActive(false);
        passwordInput.text = "";
        errorText.SetActive(false);

        if (appsManager != null)
            appsManager.ResetNotesTracking();

        computerCanvas.SetActive(false);
        playerMovement.canMove = true;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (shouldCompletePuzzle &&
            PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleActive(3))
        {
            puzzle3Completed = true;

            PuzzleManager.Instance.CompletePuzzle(3);

            Debug.Log("PUZZLE 3 TAMAMLANDI!");

            onPuzzle3Completed?.Invoke();
        }
    }
}
