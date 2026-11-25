using UnityEngine;

public class InternetWindowManager : MonoBehaviour
{
    [SerializeField] private GameObject internetWindow;

    public void OpenInternet()
    {
        internetWindow.SetActive(true);
    }

    public void CloseInternet()
    {
        internetWindow.SetActive(false);
    }
}