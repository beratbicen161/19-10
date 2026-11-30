
using UnityEngine;
using UnityEngine.InputSystem;

public class WorkingATMInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider atmCollider;
    [SerializeField] private float interactionDistance = 3f;

    [Header("ATM Panels")]
    [SerializeField] private GameObject workingATMPanel;
    [SerializeField] private GameObject atmWithdrawPanel;
    [SerializeField] private ATMWithdrawSystem withdrawSystem;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Puzzle 6 Completion")]
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private Puzzle6Monologue puzzle6Monologue;

    private bool panelOpen = false;
    private bool transactionFinished = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (workingATMPanel != null)
            workingATMPanel.SetActive(false);

        if (atmWithdrawPanel != null)
            atmWithdrawPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (panelOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                bool withdrawScreenOpen =
                    atmWithdrawPanel != null &&
                    atmWithdrawPanel.activeSelf;

                if (withdrawScreenOpen)
                {
                    if (withdrawSystem != null &&
                        withdrawSystem.MoneyWithdrawn)
                    {
                        ClosePanel();
                        CompleteATMTransaction();
                    }
                }
                else
                {
                    ClosePanel();
                }
            }

            return;
        }

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(6) ||
            transactionFinished)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        if (playerCamera == null || atmCollider == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtATM = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == atmCollider;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtATM);

        if (lookingAtATM &&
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

        if (workingATMPanel != null)
            workingATMPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;

        if (workingATMPanel != null)
            workingATMPanel.SetActive(false);

        if (atmWithdrawPanel != null)
            atmWithdrawPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void CompleteATMTransaction()
    {
        if (transactionFinished)
            return;

        transactionFinished = true;

        // Kapının 6. parçasını oluştur.
        if (exitDoorManager != null)
            exitDoorManager.UnlockPart(5);

        // Kamera sarsıntısını ve sesini başlat.
        if (cameraShake != null)
            cameraShake.Shake();

        // Monolog sistemi, kapı ve sarsıntı
        // seslerinin bitmesini bekleyecek.
        if (puzzle6Monologue != null)
            puzzle6Monologue.PlayMonologue();

        Debug.Log(
            "Puzzle 6: Para çekildi. Kapı, sarsıntı ve monolog tetiklendi."
        );
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
