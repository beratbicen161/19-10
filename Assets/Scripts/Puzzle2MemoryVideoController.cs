
using UnityEngine;
using UnityEngine.Video;

public class Puzzle2MemoryVideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject memoryVideoRawImage;

    [Header("Memory Monologue")]
    [SerializeField] private Puzzle2MemoryMonologue memoryMonologue;

    private void Start()
    {
        if (memoryVideoRawImage != null)
            memoryVideoRawImage.SetActive(false);

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;

        videoPlayer.loopPointReached += OnVideoFinished;
    }

    public void PlayMemoryVideo()
    {
        if (videoPlayer == null || memoryVideoRawImage == null)
        {
            Debug.LogWarning("Memory Video bağlantıları eksik!");
            return;
        }

        memoryVideoRawImage.SetActive(true);
        videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        memoryVideoRawImage.SetActive(false);

        if (memoryMonologue != null)
        {
            memoryMonologue.StartMonologue();
        }
        else
        {
            Debug.LogWarning("Memory Monologue atanmamış!");
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}
