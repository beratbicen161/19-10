
using UnityEngine;
using UnityEngine.InputSystem;

public class PhoneInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider phoneCollider;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Phone UI")]
    [SerializeField] private GameObject phoneInspectionPanel;
    [SerializeField] private PlayerMovement playerMovement;

    private bool phoneIsOpen = false;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (phoneInspectionPanel != null)
            phoneInspectionPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (phoneIsOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                ClosePhone();

            return;
        }

        if (playerCamera == null || phoneCollider == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtPhone = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == phoneCollider;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtPhone);

        if (lookingAtPhone &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenPhone();
        }
    }

    private void OpenPhone()
    {
        phoneIsOpen = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (phoneInspectionPanel != null)
            phoneInspectionPanel.SetActive(true);

        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePhone()
    {
        phoneIsOpen = false;

        if (phoneInspectionPanel != null)
            phoneInspectionPanel.SetActive(false);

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
