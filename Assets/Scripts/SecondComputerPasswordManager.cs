
using UnityEngine;
using TMPro;

public class SecondComputerPasswordManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private GameObject passwordPanel;
    [SerializeField] private GameObject desktopPanel;
    [SerializeField] private GameObject errorText;

    private const string correctPassword = "6286";

    public void CheckPassword()
    {
        if (passwordInput.text == correctPassword)
        {
            errorText.SetActive(false);
            passwordPanel.SetActive(false);
            desktopPanel.SetActive(true);
        }
        else
        {
            errorText.SetActive(true);
            passwordInput.text = "";
        }
    }
}
