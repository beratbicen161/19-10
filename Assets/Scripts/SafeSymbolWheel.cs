
using UnityEngine;
using UnityEngine.UI;

public class SafeSymbolWheel : MonoBehaviour
{
    [Header("Symbol Display")]
    [SerializeField] private Image symbolImage;

    [Header("Available Symbols")]
    [SerializeField] private Sprite[] symbols;

    [Header("Wheel Settings")]
    [SerializeField] private int startingIndex = 0;

    private int currentIndex;

    public int CurrentIndex => currentIndex;

    private void Start()
    {
        if (symbolImage == null ||
            symbols == null ||
            symbols.Length == 0)
        {
            Debug.LogError(
                "SafeSymbolWheel: Görsel referansları eksik!"
            );
            return;
        }

        currentIndex = Mathf.Clamp(
            startingIndex, 0, symbols.Length - 1
        );

        UpdateSymbol();
    }

    public void NextSymbol()
    {
        if (symbols == null || symbols.Length == 0)
            return;

        currentIndex = (currentIndex + 1) % symbols.Length;

        UpdateSymbol();
    }

    public void PreviousSymbol()
    {
        if (symbols == null || symbols.Length == 0)
            return;

        currentIndex =
            (currentIndex - 1 + symbols.Length) % symbols.Length;

        UpdateSymbol();
    }

    private void UpdateSymbol()
    {
        if (symbolImage == null)
            return;

        symbolImage.sprite = symbols[currentIndex];
        symbolImage.preserveAspect = true;
    }
}
