
using UnityEngine;
using UnityEngine.InputSystem;

public class FishPickupInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public GameObject interactionPrompt;
    public float interactionDistance = 3f;

    private bool collected = false;

    public static bool HasFish { get; private set; }

    void Start()
    {
        HasFish = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (collected || Keyboard.current == null)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(5))
        {
            interactionPrompt.SetActive(false);
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        bool lookingAtFish = false;

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            lookingAtFish =
                hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform);
        }

        interactionPrompt.SetActive(lookingAtFish);

        if (lookingAtFish &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectFish();
        }
    }

    void CollectFish()
    {
        collected = true;
        HasFish = true;

        interactionPrompt.SetActive(false);

        Debug.Log("Puzzle 5: Balık alındı.");

        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
