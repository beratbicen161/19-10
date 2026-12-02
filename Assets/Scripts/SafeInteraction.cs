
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

    private SafeCombinationLock safeCombinationLock;
    private bool panelOpen = false;

    private void Awake()
    {
        safeCombinationLock = GetComponent<SafeCombinationLock>();
    }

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

        // Kasa açıldıysa artık kasa etkileşimini kapat.
        if (safeCombinationLock != null &&
            safeCombinationLock.IsUnlocked)
        {
            HidePrompt();
            return;
        }

        bool puzzleActive =
            PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleActive(8);

        if (!puzzleActive)
        {
            HidePrompt();
            return;
        }

        if (playerCamera == null || safeCollider == null)
        {
            HidePrompt();
            return;
        }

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
        // Kilidi açılmış kasa tekrar incelenemez.
        if (safeCombinationLock != null &&
            safeCombinationLock.IsUnlocked)
            return;

        panelOpen = true;

        HidePrompt();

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

        if (panelOpen)
            ClosePanel();
    }
}
