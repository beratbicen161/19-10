
using UnityEngine;

public class MirrorStaticEffect : MonoBehaviour
{
    [Header("Noise Renderer")]
    [SerializeField] private Renderer noiseRenderer;

    [Header("Noise Settings")]
    [Range(32, 256)]
    [SerializeField] private int textureSize = 128;

    [Range(0f, 1f)]
    [SerializeField] private float noiseOpacity = 0.12f;

    [Range(1f, 30f)]
    [SerializeField] private float updateRate = 12f;

    private Texture2D noiseTexture;
    private Color32[] noisePixels;
    private Material noiseMaterial;
    private float nextUpdateTime;

    private void Awake()
    {
        if (noiseRenderer == null)
            noiseRenderer = GetComponent<Renderer>();

        if (noiseRenderer == null)
        {
            Debug.LogWarning(
                "MirrorStaticEffect: Renderer bulunamadi."
            );
            enabled = false;
            return;
        }

        noiseMaterial = noiseRenderer.material;

        noiseTexture = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        noiseTexture.filterMode = FilterMode.Point;
        noiseTexture.wrapMode = TextureWrapMode.Clamp;

        noisePixels = new Color32[
            textureSize * textureSize
        ];

        if (noiseMaterial.HasProperty("_BaseMap"))
        {
            noiseMaterial.SetTexture(
                "_BaseMap",
                noiseTexture
            );

            noiseMaterial.SetColor(
                "_BaseColor",
                Color.white
            );
        }
        else
        {
            noiseMaterial.mainTexture = noiseTexture;
        }

        GenerateNoise();
    }

    private void Update()
    {
        if (Time.time < nextUpdateTime)
            return;

        GenerateNoise();

        nextUpdateTime =
            Time.time + 1f / updateRate;
    }

    private void GenerateNoise()
    {
        if (noiseTexture == null)
            return;

        for (int i = 0; i < noisePixels.Length; i++)
        {
            byte brightness = (byte)Random.Range(
                80, 256
            );

            byte alpha = (byte)Random.Range(
                0f,
                noiseOpacity * 255f
            );

            noisePixels[i] = new Color32(
                brightness,
                brightness,
                brightness,
                alpha
            );
        }

        noiseTexture.SetPixels32(noisePixels);
        noiseTexture.Apply(false);
    }

    private void OnDestroy()
    {
        if (noiseTexture != null)
            Destroy(noiseTexture);

        if (noiseMaterial != null)
            Destroy(noiseMaterial);
    }
}
