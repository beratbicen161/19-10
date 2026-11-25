
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;

    private AudioSource footstepAudio;

    void Start()
    {
        footstepAudio = GetComponent<AudioSource>();

        footstepAudio.playOnAwake = false;
        footstepAudio.loop = true;
    }

    void Update()
    {
        if (playerMovement == null || Keyboard.current == null)
        {
            StopFootsteps();
            return;
        }

        bool isMoving =
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.dKey.isPressed;

        bool canWalk =
            playerMovement.enabled &&
            playerMovement.canMove;

        if (isMoving && canWalk)
        {
            if (!footstepAudio.isPlaying)
            {
                footstepAudio.UnPause();

                if (!footstepAudio.isPlaying)
                    footstepAudio.Play();
            }
        }
        else
        {
            StopFootsteps();
        }
    }

    private void StopFootsteps()
    {
        if (footstepAudio != null && footstepAudio.isPlaying)
        {
            footstepAudio.Pause();
        }
    }
}
