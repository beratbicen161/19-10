
using UnityEngine;
using TMPro;
using System;

public class CashRegisterPassword : MonoBehaviour
{
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private GameObject confirmPasswordButton;
    [SerializeField] private GameObject correctMessage;

    [SerializeField] private GameObject terminalTitle;
    [SerializeField] private GameObject terminalStatus;

    // Kasa etkileşim sistemi
    [SerializeField] private CashRegisterInteraction registerInteraction;

    private bool isSolved = false;

    public void CheckPassword()
    {
        if (isSolved || passwordInput == null)
            return;

        string enteredPassword = passwordInput.text.Trim();

        if (string.Equals(
            enteredPassword,
            "BETE",
            StringComparison.OrdinalIgnoreCase))
        {
            isSolved = true;

            // Şifre giriş alanını ve butonu gizle.
            passwordInput.gameObject.SetActive(false);
            confirmPasswordButton.SetActive(false);

            // Terminal yazılarını gizle.
            terminalTitle.SetActive(false);
            terminalStatus.SetActive(false);

            // Başarı mesajını göster.
            correctMessage.SetActive(true);

            // Bulmacanın çözüldüğünü kasa sistemine bildir.
            if (registerInteraction != null)
            {
                registerInteraction.PuzzleSolved();
            }

            Debug.Log("Bulmaca 1 tamamlandı!");
        }
        else
        {
            passwordInput.text = "";

            TMP_Text placeholder =
                passwordInput.placeholder as TMP_Text;

            if (placeholder != null)
            {
                placeholder.text = "Yanlış şifre! Tekrar dene.";
            }
        }
    }
}
