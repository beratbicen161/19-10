
using UnityEngine;

public class SafeCombinationLock : MonoBehaviour
{
    [Header("Symbol Wheels")]
    [SerializeField] private SafeSymbolWheel wheel1;
    [SerializeField] private SafeSymbolWheel wheel2;
    [SerializeField] private SafeSymbolWheel wheel3;

    [Header("Safe Systems")]
    [SerializeField] private SafeDoorController safeDoorController;
    [SerializeField] private SafeInteraction safeInteraction;
    [SerializeField] private GameObject safeLockPanel;

    [Header("Correct Combination")]
    [SerializeField] private int correctSymbol1 = 0;
    [SerializeField] private int correctSymbol2 = 1;
    [SerializeField] private int correctSymbol3 = 2;

    private bool isUnlocked = false;

    public bool IsUnlocked => isUnlocked;

    private void Update()
    {
        if (isUnlocked)
            return;

        if (PuzzleManager.Instance == null ||
            !PuzzleManager.Instance.IsPuzzleActive(8))
            return;

        if (safeLockPanel == null ||
            !safeLockPanel.activeInHierarchy)
            return;

        if (wheel1 == null || wheel2 == null || wheel3 == null)
            return;

        CheckCombination();
    }

    private void CheckCombination()
    {
        bool firstCorrect =
            wheel1.CurrentIndex == correctSymbol1;

        bool secondCorrect =
            wheel2.CurrentIndex == correctSymbol2;

        bool thirdCorrect =
            wheel3.CurrentIndex == correctSymbol3;

        if (firstCorrect && secondCorrect && thirdCorrect)
        {
            UnlockSafe();
        }
    }

    private void UnlockSafe()
    {
        if (isUnlocked)
            return;

        isUnlocked = true;

        Debug.Log("Puzzle 8: Kasa şifresi doğru!");

        if (safeInteraction != null)
            safeInteraction.ClosePanel();

        if (safeDoorController != null)
            safeDoorController.OpenDoor();

        Debug.Log("Puzzle 8: Kasa kapağı açılıyor.");
    }
}
