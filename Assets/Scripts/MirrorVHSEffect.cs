
using UnityEngine;

public class MirrorVHSEffect : MonoBehaviour
{
    [Header("Mirror Renderer")]
    [SerializeField] private Renderer mirrorRenderer;

    [Header("VHS Settings")]
    [SerializeField] private float scrollSpeed = 0.02f;
    [SerializeField] private float glitchStrength = 0.015f;
    [SerializeField] private float glitchDuration = 0.08f;
    [SerializeField] private Vector2 glitchInterval = new Vector2(3f, 7f);

    private Material mirrorMaterial;
    private float nextGlitchTime;
    private float glitchEndTime;
    private float horizontalOffset;

    private static readonly int BaseMap =
        Shader.PropertyToID("_BaseMap");

    private void Awake()
    {
        if (mirrorRenderer == null)
            mirrorRenderer = GetComponent<Renderer>();

        if (mirrorRenderer != null)
            mirrorMaterial = mirrorRenderer.material;
    }

    private void OnEnable()
    {
        horizontalOffset = 0f;
        glitchEndTime = 0f;
        ScheduleNextGlitch();
    }

    private void Update()
    {
        if (mirrorMaterial == null ||
            !mirrorMaterial.HasProperty(BaseMap))
            return;

        if (Time.time >= nextGlitchTime)
        {
            horizontalOffset = Random.Range(
                -glitchStrength,
                glitchStrength
            );

            glitchEndTime = Time.time + glitchDuration;
            ScheduleNextGlitch();
        }

        if (Time.time >= glitchEndTime)
            horizontalOffset = 0f;

        float verticalOffset =
            Mathf.Repeat(Time.time * scrollSpeed, 1f);

        mirrorMaterial.SetTextureOffset(
            BaseMap,
            new Vector2(horizontalOffset, verticalOffset)
        );
    }

    private void ScheduleNextGlitch()
    {
        nextGlitchTime = Time.time +
            Random.Range(glitchInterval.x, glitchInterval.y);
    }

    private void OnDisable()
    {
        if (mirrorMaterial != null)
        {
            mirrorMaterial.SetTextureOffset(
                BaseMap,
                Vector2.zero
            );
        }
    }
}
