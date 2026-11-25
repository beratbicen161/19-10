
using UnityEngine;

public class ReceiptManager : MonoBehaviour
{
    public static ReceiptManager Instance;

    public bool[] collectedPieces = new bool[3];

    void Awake()
    {
        Instance = this;
    }

    public void CollectPiece(int pieceIndex)
    {
        if (pieceIndex < 0 || pieceIndex >= 3)
            return;

        collectedPieces[pieceIndex] = true;

        Debug.Log("Toplanan fiş sayısı: " + GetCollectedCount() + "/3");

        if (GetCollectedCount() == 3)
        {
            Debug.Log("Tüm fiş parçaları toplandı! Kasaya dönebilirsin.");
        }
    }

    public int GetCollectedCount()
    {
        int count = 0;

        foreach (bool collected in collectedPieces)
        {
            if (collected)
                count++;
        }

        return count;
    }

    public bool HasAllPieces()
    {
        return GetCollectedCount() == 3;
    }
}
