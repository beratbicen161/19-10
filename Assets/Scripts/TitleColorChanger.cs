
using System.Collections;
using TMPro;
using UnityEngine;

public class TitleColorChanger : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;

    [SerializeField] private Color normalColor =
        new Color32(125, 124, 128, 255); // #7D7C80

    [SerializeField] private Color burgundyColor =
        new Color32(110, 25, 45, 255); // #6E192D

    [SerializeField] private float normalDuration = 3f;
    [SerializeField] private float burgundyDuration = 0.5f;

    private IEnumerator Start()
    {
        if (titleText == null)
        {
            Debug.LogWarning("Title Text atanmamış!");
            yield break;
        }

        while (true)
        {
            titleText.color = normalColor;
            yield return new WaitForSeconds(normalDuration);

            titleText.color = burgundyColor;
            yield return new WaitForSeconds(burgundyDuration);
        }
    }
}
