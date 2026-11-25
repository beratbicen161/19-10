
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AquariumVoiceTrigger : MonoBehaviour
{
    private AudioSource audioSource;
    private bool hasPlayed = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed)
            return;

        if (other.GetComponent<PlayerMovement>() == null)
            return;

        audioSource.Play();
        hasPlayed = true;
    }
}
