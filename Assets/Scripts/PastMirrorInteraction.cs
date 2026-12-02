
using UnityEngine;
using UnityEngine.InputSystem;

public class PastMirrorInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider mirrorCollider;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Mirror Display")]
    [SerializeField] private GameObject pastMirrorDisplay;

    private bool hasBeenInspected = false;

    public bool HasBeenInspected => hasBeenInspected;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (pastMirrorDisplay != null)
            pastMirrorDisplay.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(7))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        if (playerCamera == null || mirrorCollider == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtMirror = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ) && hit.collider == mirrorCollider;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtMirror && !hasBeenInspected);

        if (lookingAtMirror &&
            !hasBeenInspected &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            InspectMirror();
        }
    }

    private void InspectMirror()
    {
        hasBeenInspected = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (pastMirrorDisplay != null)
            pastMirrorDisplay.SetActive(true);

        Debug.Log("Puzzle 7: Geçmiş aynası incelendi.");
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
