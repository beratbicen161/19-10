using UnityEngine;

public class RecycleBinManager : MonoBehaviour
{
    [SerializeField] private GameObject recycleBinWindow;

    public void OpenRecycleBin()
    {
        recycleBinWindow.SetActive(true);
    }

    public void CloseRecycleBin()
    {
        recycleBinWindow.SetActive(false);
    }
}