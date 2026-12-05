
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float mouseSensitivity = 0.15f;
    public float gravity = -9.81f;

    public Transform playerCamera;

    public bool canMove = true;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraRotation;

    private float lastSavedSensitivity = -1f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        UpdateMouseSensitivity();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        UpdateMouseSensitivity();
        Move();
        Look();
    }

    void UpdateMouseSensitivity()
    {
        float savedSensitivity =
            PlayerPrefs.GetFloat("MouseSensitivity", 0.15f);

        if (Mathf.Approximately(savedSensitivity, lastSavedSensitivity))
            return;

        lastSavedSensitivity = savedSensitivity;
        mouseSensitivity = savedSensitivity;
    }

    void Move()
    {
        Vector2 input = Vector2.zero;

        if (canMove && Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
        }

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        direction = direction.normalized;

        controller.Move(direction * walkSpeed * Time.deltaTime);

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    void Look()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraRotation -= mouseY;
        cameraRotation = Mathf.Clamp(cameraRotation, -80f, 80f);

        playerCamera.localRotation =
            Quaternion.Euler(cameraRotation, 0f, 0f);
    }
}
