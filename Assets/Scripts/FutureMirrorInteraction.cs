
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FutureMirrorInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private Collider mirrorCollider;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Mirror Display")]
    [SerializeField] private GameObject futureMirrorDisplay;
    [SerializeField] private Renderer futureMirrorRenderer;

    [Header("Future Images")]
    [SerializeField] private Texture happyFutureImage;
    [SerializeField] private Texture sadFutureImage;
    [SerializeField] private float imageChangeInterval = 4f;

    private bool hasBeenInspected = false;
    private Coroutine imageLoop;
    private Material mirrorMaterial;

    public bool HasBeenInspected => hasBeenInspected;

    private void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (futureMirrorDisplay != null)
            futureMirrorDisplay.SetActive(false);

        if (futureMirrorRenderer != null)
            mirrorMaterial = futureMirrorRenderer.material;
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
            interactionPrompt.SetActive(
                lookingAtMirror && !hasBeenInspected
            );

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

        if (futureMirrorDisplay != null)
            futureMirrorDisplay.SetActive(true);

        SetMirrorImage(happyFutureImage);

        imageLoop = StartCoroutine(ChangeFutureImages());

        Debug.Log("Puzzle 7: Gelecek aynası incelendi.");
    }

    private IEnumerator ChangeFutureImages()
    {
        bool showSadFuture = true;

        while (true)
        {
            yield return new WaitForSeconds(imageChangeInterval);

            if (showSadFuture)
            {
                SetMirrorImage(sadFutureImage);
                Debug.Log("Gelecek aynası: Hüzünlü gelecek");
            }
            else
            {
                SetMirrorImage(happyFutureImage);
                Debug.Log("Gelecek aynası: Mutlu gelecek");
            }

            showSadFuture = !showSadFuture;
        }
    }

    private void SetMirrorImage(Texture image)
    {
        if (mirrorMaterial == null || image == null)
            return;

        if (mirrorMaterial.HasProperty("_BaseMap"))
        {
            mirrorMaterial.SetTexture("_BaseMap", image);
        }
        else
        {
            mirrorMaterial.mainTexture = image;
        }
    }

    private void OnDisable()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (imageLoop != null)
        {
            StopCoroutine(imageLoop);
            imageLoop = null;
        }
    }
}
