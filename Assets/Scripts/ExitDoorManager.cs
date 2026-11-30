
using UnityEngine;

public class ExitDoorManager : MonoBehaviour
{
    [SerializeField] private GameObject[] doorParts;

    private AudioSource doorAppearSound;
    private bool[] unlockedParts;

    public bool IsDoorSoundPlaying =>
        doorAppearSound != null && doorAppearSound.isPlaying;

    private void Awake()
    {
        // ExitDoor üzerindeki Audio Source'u otomatik bul.
        doorAppearSound = GetComponent<AudioSource>();

        unlockedParts = new bool[doorParts.Length];

        // Oyun başladığında bütün kapı parçalarını gizle.
        foreach (GameObject part in doorParts)
        {
            if (part != null)
            {
                part.SetActive(false);
            }
        }
    }

    public void UnlockPart(int partIndex)
    {
        if (partIndex < 0 || partIndex >= doorParts.Length)
            return;

        if (unlockedParts[partIndex])
            return;

        GameObject part = doorParts[partIndex];

        if (part == null)
            return;

        unlockedParts[partIndex] = true;

        // Kapı parçasını görünür yap.
        part.SetActive(true);

        // Kapı oluşma sesini çal.
        if (doorAppearSound != null &&
            doorAppearSound.clip != null)
        {
            doorAppearSound.PlayOneShot(doorAppearSound.clip);
        }

        Debug.Log("Kapı parçası oluştu: " + (partIndex + 1));
    }
}
