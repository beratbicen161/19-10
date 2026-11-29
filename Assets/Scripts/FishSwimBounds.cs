
using UnityEngine;
using FishAlive;

public class FishSwimBounds : MonoBehaviour
{
    [SerializeField] private FishMotion aquariumFish;
    [SerializeField] private BoxCollider swimArea;

    void Start()
    {
        if (aquariumFish == null || swimArea == null)
        {
            Debug.LogError("FishSwimBounds: Referanslar eksik!");
            return;
        }

        Bounds bounds = swimArea.bounds;

        aquariumFish.EnableHardLimits(
            bounds.min,
            bounds.max
        );
    }
}
