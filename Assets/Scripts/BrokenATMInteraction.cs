
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class BrokenATMInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider atmCollider;
    [SerializeField] private float interactionDistance = 3f;

    [Header("ATM Panel")]
    [SerializeField] private GameObject brokenATMPanel;
    [SerializeField] private TMP_Text atmCodeHintText;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("ATM Code Hint")]
    [Range(1, 4)]
    [SerializeField] private int atmOrder = 1;

    [Range(0, 9)]
    [SerializeField] private int atmDigit = 7;

    private bool panelOpen = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (brokenATMPanel != null)
            brokenATMPanel.SetActive(false);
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

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(6))
        {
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

        if (atmCodeHintText != null)
            atmCodeHintText.text = atmOrder + "/4 — " + atmDigit;

        if (brokenATMPanel != null)
            brokenATMPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;

        if (brokenATMPanel != null)
            brokenATMPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
