using UnityEngine;

public class MailWindowManager : MonoBehaviour
{
    [SerializeField] private GameObject mailWindow;

    public void OpenMail()
    {
        mailWindow.SetActive(true);
    }

    public void CloseMail()
    {
        mailWindow.SetActive(false);
    }
}