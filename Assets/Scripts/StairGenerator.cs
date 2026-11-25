
using UnityEngine;

public class StairGenerator : MonoBehaviour
{
    public int stepCount = 15;
    public float stepHeight = 0.3f;
    public float stepDepth = 0.5f;
    public float stepWidth = 3f;

    [ContextMenu("Generate Stairs")]
    public void GenerateStairs()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < stepCount; i++)
        {
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);

            step.name = "Stair_" + (i + 1).ToString("00");
            step.transform.SetParent(transform);

            float height = (i + 1) * stepHeight;

            step.transform.localPosition = new Vector3(
                0,
                height / 2f,
                i * stepDepth
            );

            step.transform.localScale = new Vector3(
                stepWidth,
                height,
                stepDepth
            );
        }
    }
}
