
using UnityEngine;
using UnityEngine.UI;

public class VHSGlitchEffect : MonoBehaviour
{
    [SerializeField] private RawImage vhsImage;
    [SerializeField] private float scrollSpeed = 0.02f;
    [SerializeField] private float glitchStrength = 0.025f;

    private float nextGlitchTime;
    private float glitchEndTime;
    private float horizontalOffset;

    private void Start()
    {
        if (vhsImage == null)
            vhsImage = GetComponent<RawImage>();

        ScheduleNextGlitch();
    }

    private void Update()
    {
        if (vhsImage == null)
            return;

        if (Time.time >= nextGlitchTime)
        {
            horizontalOffset = Random.Range(
                -glitchStrength, glitchStrength
            );

            glitchEndTime = Time.time + 0.08f;
            ScheduleNextGlitch();
        }

        if (Time.time >= glitchEndTime)
            horizontalOffset = 0f;

        float verticalOffset =
            Mathf.Repeat(Time.time * scrollSpeed, 1f);

        vhsImage.uvRect = new Rect(
            horizontalOffset,
            verticalOffset,
            1f,
            1f
        );
    }

    private void ScheduleNextGlitch()
    {
        nextGlitchTime =
            Time.time + Random.Range(3f, 7f);
    }
}
