
using UnityEngine;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;

    [Header("Mouse Settings")]
    [SerializeField] private Slider mouseSensitivitySlider;

    [Header("Display Settings")]
    [SerializeField] private Toggle fullscreenToggle;

    private const string MusicVolumeKey = "MusicVolume";
    private const string MouseSensitivityKey = "MouseSensitivity";
    private const string FullscreenKey = "Fullscreen";

    private void Start()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.SetValueWithoutNotify(AudioListener.volume);
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicVolumeSlider != null)
        {
            float savedMusicVolume =
                PlayerPrefs.GetFloat(MusicVolumeKey, 1f);

            musicVolumeSlider.SetValueWithoutNotify(savedMusicVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (mouseSensitivitySlider != null)
        {
            float savedSensitivity =
                PlayerPrefs.GetFloat(MouseSensitivityKey, 0.15f);

            mouseSensitivitySlider.SetValueWithoutNotify(savedSensitivity);
            mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
        }

        if (fullscreenToggle != null)
        {
            bool isFullscreen = PlayerPrefs.GetInt(
                FullscreenKey,
                Screen.fullScreen ? 1 : 0
            ) == 1;

            fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

            Screen.fullScreen = isFullscreen;
        }
    }

    private void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
        Debug.Log("ANA SES DEĞİŞTİ: " + value);
    }

    private void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();
    }

    private void SetMouseSensitivity(float value)
    {
        PlayerPrefs.SetFloat(MouseSensitivityKey, value);
        PlayerPrefs.Save();
    }

    private void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }
}
