
using UnityEngine;
using UnityEngine.InputSystem;

public class InGameSettingsController : MonoBehaviour
{
    [Header("Settings UI")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    private bool settingsOpen = false;
    private bool interactionBlockedLastFrame = false;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (settingsOpen)
        {
            CloseSettings();
            return;
        }

        if (playerMovement == null)
            return;

        // Açık etkileşimleri ve bir önceki karedeki
        // hareket kilidini kontrol et.
        if (!playerMovement.enabled ||
            !playerMovement.canMove ||
            interactionBlockedLastFrame)
        {
            return;
        }

        OpenSettings();
    }

    private void LateUpdate()
    {
        if (!settingsOpen && playerMovement != null)
        {
            interactionBlockedLastFrame =
                !playerMovement.enabled ||
                !playerMovement.canMove;
        }
    }

    public void OpenSettings()
    {
        if (settingsOpen || settingsPanel == null ||
            playerMovement == null)
            return;

        settingsOpen = true;

        playerMovement.enabled = false;

        settingsPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void CloseSettings()
    {
        if (!settingsOpen)
            return;

        Time.timeScale = 1f;

        settingsPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        settingsOpen = false;
    }
}
