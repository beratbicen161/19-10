using UnityEngine;

public class NotesWindowManager : MonoBehaviour
{
    [SerializeField] private GameObject notesWindow;

    public void OpenNotes()
    {
        notesWindow.SetActive(true);
    }

    public void CloseNotes()
    {
        notesWindow.SetActive(false);
    }
}