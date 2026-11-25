
using UnityEngine;
using UnityEngine.InputSystem;

public class ReceiptInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public GameObject interactionPrompt;
    public float interactionDistance = 3f;

    [Header("Fiş Parçası")]
    [Range(0, 2)]
    public int pieceIndex;

    private bool collected = false;

    void Start()
    {
        interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (collected || Keyboard.current == null)
            return;

        // Puzzle 2 kilitliyse fis toplanamaz.
        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(2))
        {
            interactionPrompt.SetActive(false);
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtReceipt = false;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtReceipt =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        interactionPrompt.SetActive(lookingAtReceipt);

        if (lookingAtReceipt &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectReceipt();
        }
    }

    void CollectReceipt()
    {
        if (ReceiptManager.Instance == null)
        {
            Debug.LogError("ReceiptManager bulunamadı!");
            return;
        }

        ReceiptManager.Instance.CollectPiece(pieceIndex);

        collected = true;
        interactionPrompt.SetActive(false);

        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
