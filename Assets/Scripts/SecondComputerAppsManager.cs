
using UnityEngine;

public class SecondComputerAppsManager : MonoBehaviour
{
    [SerializeField] private GameObject notesWindow;
    [SerializeField] private GameObject mailWindow;
    [SerializeField] private GameObject internetWindow;

    [SerializeField] private GameObject notesIcon;
    [SerializeField] private GameObject mailIcon;
    [SerializeField] private GameObject internetIcon;

    public bool NotesOpenedThisSession { get; private set; }

    public void OpenNotes()
    {
        CloseAll();
        notesWindow.SetActive(true);
        SetIconsVisible(false);

        NotesOpenedThisSession = true;
    }

    public void OpenMail()
    {
        CloseAll();
        mailWindow.SetActive(true);
        SetIconsVisible(false);
    }

    public void OpenInternet()
    {
        CloseAll();
        internetWindow.SetActive(true);
        SetIconsVisible(false);
    }

    public void CloseAll()
    {
        notesWindow.SetActive(false);
        mailWindow.SetActive(false);
        internetWindow.SetActive(false);

        SetIconsVisible(true);
    }

    public void ResetNotesTracking()
    {
        NotesOpenedThisSession = false;
        CloseAll();
    }

    private void SetIconsVisible(bool visible)
    {
        notesIcon.SetActive(visible);
        mailIcon.SetActive(visible);
        internetIcon.SetActive(visible);
    }
}
