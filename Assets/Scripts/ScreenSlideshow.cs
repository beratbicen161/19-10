
using UnityEngine;

public class ScreenSlideshow : MonoBehaviour
{
    public Renderer screenRenderer;
    public Texture2D[] images;
    public float changeInterval = 3f;

    private Material screenMaterial;
    private int currentIndex = 0;
    private float timer = 0f;

    void Start()
    {
        screenMaterial = screenRenderer.material;

        if (images.Length > 0)
        {
            screenMaterial.SetTexture("_BaseMap", images[0]);
        }
    }

    void Update()
    {
        if (images.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= changeInterval)
        {
            timer = 0f;
            currentIndex = (currentIndex + 1) % images.Length;

            screenMaterial.SetTexture("_BaseMap", images[currentIndex]);
        }
    }
}
