
using UnityEngine;

public class ReceiptAssemblyChecker : MonoBehaviour
{
    [Header("Receipt Pieces")]
    public RectTransform piece19;
    public RectTransform piece10;
    public RectTransform piece00;

    [Header("Secret Note")]
    public GameObject secretNotePanel;

    [Header("Settings")]
    public float distanceTolerance = 120f;
    public float verticalTolerance = 80f;

    private bool completed = false;

    void Start()
    {
        if (secretNotePanel != null)
            secretNotePanel.SetActive(false);
    }

    void Update()
    {
        if (completed)
            return;

        if (piece19 == null || piece10 == null || piece00 == null)
            return;

        float spacing19 =
            (piece19.rect.width + piece10.rect.width) / 2f;

        float spacing10 =
            (piece10.rect.width + piece00.rect.width) / 2f;

        Vector2 p19 = piece19.anchoredPosition;
        Vector2 p10 = piece10.anchoredPosition;
        Vector2 p00 = piece00.anchoredPosition;

        bool firstMatch =
            Mathf.Abs((p10.x - p19.x) - spacing19)
                <= distanceTolerance &&
            Mathf.Abs(p10.y - p19.y)
                <= verticalTolerance;

        bool secondMatch =
            Mathf.Abs((p00.x - p10.x) - spacing10)
                <= distanceTolerance &&
            Mathf.Abs(p00.y - p10.y)
                <= verticalTolerance;

        if (firstMatch && secondMatch)
        {
            CompleteAssembly();
        }
    }

    void CompleteAssembly()
    {
        completed = true;

        float spacing19 =
            (piece19.rect.width + piece10.rect.width) / 2f;

        float spacing10 =
            (piece10.rect.width + piece00.rect.width) / 2f;

        Vector2 firstPosition = piece19.anchoredPosition;

        piece10.anchoredPosition =
            firstPosition + Vector2.right * spacing19;

        piece00.anchoredPosition =
            piece10.anchoredPosition + Vector2.right * spacing10;

        ReceiptFreeDrag[] dragScripts =
            GetComponentsInChildren<ReceiptFreeDrag>();

        foreach (ReceiptFreeDrag drag in dragScripts)
        {
            drag.enabled = false;
        }

        Debug.Log("Fis tamamlandi! 19:10:00");

        if (secretNotePanel != null)
        {
            secretNotePanel.transform.SetAsLastSibling();
            secretNotePanel.SetActive(true);
        }
    }
}
