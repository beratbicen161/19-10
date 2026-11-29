
using UnityEngine;

public class Puzzle5RevealManager : MonoBehaviour
{
    [Header("Puzzle 5 Objects")]
    [SerializeField] private GameObject aquarium;
    [SerializeField] private GameObject groundFish;

    private bool revealed = false;

    private void Start()
    {
        if (PuzzleManager.Instance != null &&
            PuzzleManager.Instance.IsPuzzleUnlocked(5))
        {
            revealed = true;
            return;
        }

        if (aquarium != null)
            aquarium.SetActive(false);

        if (groundFish != null)
            groundFish.SetActive(false);
    }

    public void RevealPuzzle5()
    {
        if (revealed)
            return;

        revealed = true;

        if (aquarium != null)
            aquarium.SetActive(true);

        if (groundFish != null)
            groundFish.SetActive(true);

        Debug.Log("Puzzle 5: Akvaryum ve balık ortaya çıktı.");
    }
}
