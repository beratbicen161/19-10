
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExitDoorInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider doorCollider;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Existing Systems")]
    [SerializeField] private SafeKeyPickup safeKeyPickup;
    [SerializeField] private FinalTimer finalTimer;

    [Header("Ending")]
    [SerializeField] private string goodEndingScene = "GoodEnding";

    private bool endingTriggered = false;

    private void Start()
    {
        HidePrompt();
    }

    private void Update()
    {
        if (endingTriggered || Keyboard.current == null)
            return;

        bool hasKey =
            safeKeyPickup != null &&
            safeKeyPickup.HasKey;

        bool timerRunning =
            finalTimer != null &&
            finalTimer.IsRunning;

        bool timeExpired =
            finalTimer == null ||
            finalTimer.HasExpired;

        if (!hasKey || !timerRunning || timeExpired)
        {
            HidePrompt();
            return;
        }

        if (playerCamera == null || doorCollider == null)
        {
            HidePrompt();
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            interactionDistance
        );

        bool lookingAtDoor = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == doorCollider)
            {
                lookingAtDoor = true;
                break;
            }
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(lookingAtDoor);

        if (lookingAtDoor &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenExitDoor();
        }
    }

    private void OpenExitDoor()
    {
        if (endingTriggered || finalTimer == null)
            return;

        if (!finalTimer.IsRunning || finalTimer.HasExpired)
            return;

        endingTriggered = true;

        HidePrompt();
        finalTimer.StopTimer();

        Debug.Log("19:10 - Good Ending!");

        SceneManager.LoadScene(goodEndingScene);
    }

    private void HidePrompt()
    {
        if (interactionPrompt != null &&
            interactionPrompt.activeSelf)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void OnDisable()
    {
        HidePrompt();
    }
}
