
using UnityEngine;
using UnityEngine.InputSystem;

public class SafeInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider safeCollider;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Safe UI")]
    [SerializeField] private GameObject safeLockCanvas;
    [SerializeField] private GameObject safeLockPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    private bool panelOpen = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (safeLockCanvas != null)
            safeLockCanvas.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (panelOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                ClosePanel();

            return;
        }

        bool puzzleActive =
            PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleActive(8);

        if (!puzzleActive)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        if (playerCamera == null || safeCollider == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtSafe = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == safeCollider;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtSafe);

        if (lookingAtSafe &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenPanel();
        }
    }

    private void OpenPanel()
    {
        panelOpen = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (safeLockCanvas != null)
            safeLockCanvas.SetActive(true);

        if (safeLockPanel != null)
            safeLockPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        panelOpen = false;

        if (safeLockCanvas != null)
            safeLockCanvas.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (panelOpen)
            ClosePanel();
    }
}
