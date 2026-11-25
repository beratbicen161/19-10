
using UnityEngine;

public class NotePageManager : MonoBehaviour
{
    [SerializeField] private GameObject page1;
    [SerializeField] private GameObject page2;
    [SerializeField] private GameObject page3;
    [SerializeField] private GameObject nextPageButton;

    private int currentPage = 0;

    private void OnEnable()
    {
        currentPage = 0;
        ShowPage();
    }

    public void NextPage()
    {
        if (currentPage < 2)
        {
            currentPage++;
            ShowPage();
        }
    }

    private void ShowPage()
    {
        page1.SetActive(currentPage == 0);
        page2.SetActive(currentPage == 1);
        page3.SetActive(currentPage == 2);

        nextPageButton.SetActive(currentPage < 2);
    }
}
