
using UnityEngine;
using TMPro;

public class ATMPinSystem : MonoBehaviour
{
    [Header("PIN Settings")]
    [SerializeField] private string correctPin = "3112";

    [Header("UI")]
    [SerializeField] private TMP_InputField pinInput;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameObject workingATMPanel;
    [SerializeField] private GameObject atmWithdrawPanel;

    private bool pinSolved = false;

    private void Start()
    {
        if (resultText != null)
            resultText.gameObject.SetActive(false);
    }

    public void CheckPin()
    {
        if (pinSolved || pinInput == null)
            return;

        string enteredPin = pinInput.text.Trim();

        if (enteredPin == correctPin)
        {
            pinSolved = true;

            Debug.Log("Puzzle 6: ATM PIN doğru.");

            if (atmWithdrawPanel != null)
                atmWithdrawPanel.SetActive(true);

            if (workingATMPanel != null)
                workingATMPanel.SetActive(false);
        }
        else
        {
            ShowResult("Hatalı PIN. Tekrar deneyin.", Color.red);
            pinInput.text = "";
        }
    }

    private void ShowResult(string message, Color color)
    {
        if (resultText == null)
            return;

        resultText.gameObject.SetActive(true);
        resultText.text = message;
        resultText.color = color;
    }
}
