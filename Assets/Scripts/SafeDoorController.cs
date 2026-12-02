
using System.Collections;
using UnityEngine;

public class SafeDoorController : MonoBehaviour
{
    [Header("Door Hinge")]
    [SerializeField] private Transform doorHinge;

    [Header("Door Rotation")]
    [SerializeField] private float closedYRotation = 100f;
    [SerializeField] private float openYRotation = 0f;
    [SerializeField] private float animationDuration = 1.5f;

    private bool isOpen = false;
    private Coroutine doorAnimation;

    public bool IsOpen => isOpen;

    private void Start()
    {
        if (doorHinge == null)
        {
            Debug.LogError("SafeDoorController: Door Hinge atanmamış!");
            return;
        }

        SetDoorRotation(closedYRotation);
    }

    public void OpenDoor()
    {
        if (doorHinge == null || isOpen)
            return;

        isOpen = true;
        AnimateDoor(openYRotation);
    }

    public void CloseDoor()
    {
        if (doorHinge == null || !isOpen)
            return;

        isOpen = false;
        AnimateDoor(closedYRotation);
    }

    public void ToggleDoor()
    {
        if (isOpen)
            CloseDoor();
        else
            OpenDoor();
    }

    private void AnimateDoor(float targetYRotation)
    {
        if (doorAnimation != null)
            StopCoroutine(doorAnimation);

        doorAnimation = StartCoroutine(
            RotateDoor(targetYRotation)
        );
    }

    private IEnumerator RotateDoor(float targetYRotation)
    {
        Quaternion startRotation = doorHinge.localRotation;

        Vector3 angles = doorHinge.localEulerAngles;

        Quaternion targetRotation = Quaternion.Euler(
            angles.x,
            targetYRotation,
            angles.z
        );

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(animationDuration, 0.01f)
            );

            t = t * t * (3f - 2f * t);

            doorHinge.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        doorHinge.localRotation = targetRotation;
        doorAnimation = null;
    }

    private void SetDoorRotation(float yRotation)
    {
        Vector3 angles = doorHinge.localEulerAngles;

        doorHinge.localRotation = Quaternion.Euler(
            angles.x,
            yRotation,
            angles.z
        );
    }

    [ContextMenu("Test/Open Door")]
    private void TestOpenDoor()
    {
        if (Application.isPlaying)
            OpenDoor();
    }

    [ContextMenu("Test/Close Door")]
    private void TestCloseDoor()
    {
        if (Application.isPlaying)
            CloseDoor();
    }
}
