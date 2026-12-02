
using System.Collections;
using UnityEngine;

public class Puzzle7Manager : MonoBehaviour
{
    [Header("Mirror Interactions")]
    [SerializeField] private PastMirrorInteraction pastMirror;
    [SerializeField] private FutureMirrorInteraction futureMirror;

    [Header("Existing Systems")]
    [SerializeField] private ExitDoorManager exitDoorManager;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private Puzzle7Monologue puzzle7Monologue;

    [Header("Puzzle 8 Reveal")]
    [SerializeField] private GameObject puzzle8Safe;

    [Header("Timing")]
    [SerializeField] private float delayAfterMirrors = 3f;

    private bool sequenceStarted = false;
    private bool puzzleCompleted = false;

    private void Start()
    {
        if (puzzle8Safe != null)
            puzzle8Safe.SetActive(false);
    }

    private void Update()
    {
        if (sequenceStarted || puzzleCompleted)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(7))
            return;

        if (pastMirror == null || futureMirror == null)
            return;

        // İki aynanın da incelenmesi zorunlu.
        if (pastMirror.HasBeenInspected &&
            futureMirror.HasBeenInspected)
        {
            sequenceStarted = true;
            StartCoroutine(CompletePuzzleSequence());
        }
    }

    private IEnumerator CompletePuzzleSequence()
    {
        Debug.Log("Puzzle 7: İki ayna da incelendi.");

        // İkinci aynadan sonra 3 saniye bekle.
        yield return new WaitForSeconds(delayAfterMirrors);

        // Çıkış kapısının 7. parçasını oluştur.
        if (exitDoorManager != null)
            exitDoorManager.UnlockPart(6);

        // Kamera sarsıntısını ve sesini başlat.
        if (cameraShake != null)
            cameraShake.Shake();

        Debug.Log("Puzzle 7: Kapı parçası ve kamera sarsıntısı.");

        // İç monoloğu başlat.
        if (puzzle7Monologue == null)
        {
            Debug.LogError(
                "Puzzle 7: Monologue referansı eksik!"
            );
            yield break;
        }

        puzzle7Monologue.PlayMonologue();

        // Üç cümlelik monoloğun bitmesini bekle.
        yield return new WaitUntil(
            () => puzzle7Monologue.HasFinished
        );

        // 8. bulmacanın kasasını görünür yap.
        if (puzzle8Safe != null)
        {
            puzzle8Safe.SetActive(true);
            Debug.Log("Puzzle 8: Kasa ortaya çıktı.");
        }

        // 7. bulmacayı tamamla ve 8'i aktif et.
        if (PuzzleManager.Instance != null)
        {
            PuzzleManager.Instance.CompletePuzzle(7);
        }

        puzzleCompleted = true;

        Debug.Log("Puzzle 7 tamamlandı. Puzzle 8 açıldı.");
    }
}
