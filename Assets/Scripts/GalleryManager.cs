
using UnityEngine;
using UnityEngine.UI;

public class GalleryManager : MonoBehaviour
{
    [SerializeField] private GameObject galleryWindow;
    [SerializeField] private Image galleryPhoto;
    [SerializeField] private Sprite[] photos;

    private int currentPhotoIndex = 0;

    public void OpenGallery()
    {
        currentPhotoIndex = 0;
        ShowPhoto();
        galleryWindow.SetActive(true);
    }

    public void CloseGallery()
    {
        galleryWindow.SetActive(false);
    }

    public void NextPhoto()
    {
        currentPhotoIndex = (currentPhotoIndex + 1) % photos.Length;
        ShowPhoto();
    }

    public void PreviousPhoto()
    {
        currentPhotoIndex =
            (currentPhotoIndex - 1 + photos.Length) % photos.Length;
        ShowPhoto();
    }

    private void ShowPhoto()
    {
        if (photos == null || photos.Length == 0)
            return;

        galleryPhoto.sprite = photos[currentPhotoIndex];
    }
}
