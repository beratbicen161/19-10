
using UnityEngine;
using UnityEngine.UI;

public class ATMWithdrawSystem : MonoBehaviour
{
    [Header("ATM Audio")]
    [SerializeField] private AudioSource withdrawAudio;

    [Header("UI")]
    [SerializeField] private Button withdrawButton;

    private bool moneyWithdrawn = false;

    public bool MoneyWithdrawn => moneyWithdrawn;

    public void WithdrawMoney()
    {
        if (moneyWithdrawn)
            return;

        moneyWithdrawn = true;

        if (withdrawAudio != null)
            withdrawAudio.Play();

        if (withdrawButton != null)
            withdrawButton.interactable = false;

        Debug.Log("Puzzle 6: Para çekme işlemi gerçekleştirildi.");
    }
}
