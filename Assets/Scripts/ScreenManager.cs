using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    private static ScreenManager _instance;

    [SerializeField] GameObject UICanvas;
    [SerializeField] GameObject MapCanvas;
    [SerializeField] GameObject GalleryCanvas;
    [SerializeField] GameObject ShopCanvas;

    public void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void OpenMap()
    {
        MapCanvas.SetActive(true);
        GalleryCanvas.SetActive(false);
        ShopCanvas.SetActive(false);
    }

    public void OpenGallery()
    {
        GalleryCanvas.SetActive(true);
        MapCanvas.SetActive(false);
        ShopCanvas.SetActive(false);
    }

    public void OpenShop()
    {
        ShopCanvas.SetActive(true);
        MapCanvas.SetActive(false);
        GalleryCanvas.SetActive(false);
    }
}