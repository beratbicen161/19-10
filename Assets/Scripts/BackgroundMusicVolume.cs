
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicVolume : MonoBehaviour
{
    [SerializeField] private float defaultVolume = 0.05f;

    private AudioSource audioSource;
    private float lastMusicVolume = -1f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateMusicVolume();
    }

    private void Update()
    {
        UpdateMusicVolume();
    }

    private void UpdateMusicVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);

        if (Mathf.Approximately(musicVolume, lastMusicVolume))
            return;

        lastMusicVolume = musicVolume;

        audioSource.volume = defaultVolume * musicVolume;
    }
}
