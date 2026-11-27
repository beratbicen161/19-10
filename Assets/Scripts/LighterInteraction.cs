
using UnityEngine;
using UnityEngine.InputSystem;

public class LighterInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 3f;

    public static bool HasLighter { get; private set; }

    private void Awake()
    {
        HasLighter = false;
    }

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || HasLighter)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(4))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtLighter = false;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtLighter =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtLighter);

        if (lookingAtLighter &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectLighter();
        }
    }

    private void CollectLighter()
    {
        HasLighter = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        Debug.Log("Çakmak toplandı!");

        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
