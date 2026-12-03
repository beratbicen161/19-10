
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalTimer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject timerCanvas;
    [SerializeField] private TMP_Text timerText;

    [Header("Timer Settings")]
    [SerializeField] private float startTimeInSeconds = 68910f;
    [SerializeField] private float endTimeInSeconds = 69000f;

    [Header("Colors")]
    [SerializeField] private Color normalColor =
        new Color(0.56f, 0.69f, 0.51f, 1f);

    [SerializeField] private Color warningColor =
        new Color(0.97f, 0.44f, 0.44f, 1f);

    [SerializeField] private float warningDuration = 15f;
    [SerializeField] private float blinkSpeed = 4f;

    [Header("Heartbeat Sound")]
    [SerializeField] private AudioSource heartbeatAudio;

    [Header("Bad Ending")]
    [SerializeField] private string badEndingScene = "BadEnding";

    private float currentTime;
    private bool isRunning = false;
    private bool heartbeatStarted = false;

    public bool IsRunning => isRunning;
    public bool HasExpired { get; private set; } = false;

    private void Awake()
    {
        currentTime = startTimeInSeconds;

        if (timerCanvas != null)
            timerCanvas.SetActive(false);

        if (heartbeatAudio != null)
        {
            heartbeatAudio.playOnAwake = false;
            heartbeatAudio.loop = true;
            heartbeatAudio.Stop();
        }
    }

    private void Update()
    {
        if (!isRunning)
            return;

        currentTime += Time.deltaTime;

        if (currentTime >= endTimeInSeconds)
        {
            currentTime = endTimeInSeconds;
            isRunning = false;
            HasExpired = true;

            StopHeartbeat();
            UpdateTimerDisplay();

            Debug.Log("19:10 - Bad Ending!");

            SceneManager.LoadScene(badEndingScene);
            return;
        }

        float remainingTime =
            endTimeInSeconds - currentTime;

        if (remainingTime <= warningDuration &&
            !heartbeatStarted)
        {
            StartHeartbeat();
        }

        UpdateTimerDisplay();
    }

    public void StartTimer()
    {
        if (isRunning || HasExpired)
            return;

        currentTime = startTimeInSeconds;
        isRunning = true;
        heartbeatStarted = false;

        if (timerCanvas != null)
            timerCanvas.SetActive(true);

        UpdateTimerDisplay();

        Debug.Log("Final sayacı başladı!");
    }

    public void StopTimer()
    {
        isRunning = false;
        StopHeartbeat();
    }

    private void StartHeartbeat()
    {
        heartbeatStarted = true;

        if (heartbeatAudio != null)
        {
            heartbeatAudio.loop = true;
            heartbeatAudio.Play();
        }
        else
        {
            Debug.LogWarning(
                "FinalTimer: Heartbeat Audio atanmamış!"
            );
        }

        Debug.Log("Son 15 saniye: Kalp atışı başladı.");
    }

    private void StopHeartbeat()
    {
        if (heartbeatAudio != null &&
            heartbeatAudio.isPlaying)
        {
            heartbeatAudio.Stop();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.FloorToInt(currentTime);

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        timerText.text =
            $"{hours:00}:{minutes:00}:{seconds:00}";

        float remainingTime =
            endTimeInSeconds - currentTime;

        if (remainingTime <= warningDuration &&
            remainingTime > 0f)
        {
            float blink = Mathf.PingPong(
                Time.unscaledTime * blinkSpeed,
                1f
            );

            timerText.color = Color.Lerp(
                warningColor,
                new Color(
                    warningColor.r,
                    warningColor.g,
                    warningColor.b,
                    0.2f
                ),
                blink
            );
        }
        else
        {
            timerText.color = normalColor;
        }
    }
}
