
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CashRegisterInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider registerCollider;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject cashRegisterPanel;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Puzzle 1 Events")]
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private PuzzleMonologue puzzleMonologue;
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private float shakeDuration = 5f;

    private bool isOpen = false;
    private bool puzzleSolved = false;
    private bool eventPlayed = false;

    private void Start()
    {
        interactionPrompt.SetActive(false);
        cashRegisterPanel.SetActive(false);
    }

    private void Update()
    {
        if (isOpen)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseRegister();
            }

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtRegister = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == registerCollider;

        interactionPrompt.SetActive(lookingAtRegister);

        if (lookingAtRegister &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenRegister();
        }
    }

    private void OpenRegister()
    {
        isOpen = true;

        interactionPrompt.SetActive(false);
        cashRegisterPanel.SetActive(true);

        playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseRegister()
    {
        isOpen = false;

        cashRegisterPanel.SetActive(false);
        playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Bulmaca çözüldüyse olayı yalnızca bir kez başlat.
        if (puzzleSolved && !eventPlayed)
        {
            if (PuzzleManager.Instance != null &&
                PuzzleManager.Instance.IsPuzzleActive(1))
            {
                eventPlayed = true;

                PuzzleManager.Instance.CompletePuzzle(1);

                StartCoroutine(PlayPuzzleEvent());
            }
        }
    }

    // Doğru şifre girildiğinde çağrılır.
    public void PuzzleSolved()
    {
        puzzleSolved = true;
    }

    private IEnumerator PlayPuzzleEvent()
    {
        // Sarsıntı ve sesi başlat.
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }

        // 2 saniye bekle.
        yield return new WaitForSeconds(2f);

        // Kapının ilk parçasını oluştur.
        if (exitDoorManager != null)
        {
            exitDoorManager.UnlockPart(0);
        }

        // Sarsıntının kalan süresini bekle.
        yield return new WaitForSeconds(
            Mathf.Max(0f, shakeDuration - 2f)
        );

        // Sarsıntı bitince iç monoloğu başlat.
        if (puzzleMonologue != null)
        {
            puzzleMonologue.StartMonologue();
        }
    }
}
