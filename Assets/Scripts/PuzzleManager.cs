
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [Header("Puzzle Settings")]
    [SerializeField] private int totalPuzzles = 8;

    [Header("Testing")]
    [SerializeField] private bool enableTestMode = false;

    [Range(1, 8)]
    [SerializeField] private int testStartPuzzle = 7;

    private int currentPuzzle = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (enableTestMode)
        {
            currentPuzzle = Mathf.Clamp(
                testStartPuzzle, 1, totalPuzzles
            );

            Debug.Log(
                "TEST MODE - Aktif bulmaca: " + currentPuzzle
            );
        }
    }

    public bool IsPuzzleActive(int puzzleNumber)
    {
        return currentPuzzle == puzzleNumber;
    }

    public bool IsPuzzleUnlocked(int puzzleNumber)
    {
        return puzzleNumber > 0 &&
               puzzleNumber <= currentPuzzle;
    }

    public bool IsPuzzleCompleted(int puzzleNumber)
    {
        return puzzleNumber > 0 &&
               puzzleNumber < currentPuzzle;
    }

    public void CompletePuzzle(int puzzleNumber)
    {
        if (puzzleNumber != currentPuzzle)
        {
            Debug.LogWarning(
                "Puzzle " + puzzleNumber +
                " tamamlanamaz. Aktif bulmaca: " + currentPuzzle
            );
            return;
        }

        Debug.Log("Puzzle " + puzzleNumber + " tamamlandi!");

        if (currentPuzzle < totalPuzzles)
        {
            currentPuzzle++;

            Debug.Log(
                "Yeni aktif bulmaca: " + currentPuzzle
            );
        }
        else
        {
            currentPuzzle++;
            Debug.Log("Tum bulmacalar tamamlandi!");
        }
    }
}
