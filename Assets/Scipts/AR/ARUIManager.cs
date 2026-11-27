using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class ARUIManager : MonoBehaviour
{
    public ARPlaneManager planeManager;   // XR Origin
    public PlaceOnPlane placeOnPlane;     // XR Origin
    public TextMeshProUGUI hintText;
    public bool autoHidePlanes = true;

    private bool planesVisible = true;
    private bool hiddenAutomatically = false;

    void Update()
    {
        if (placeOnPlane.HasPlacedObject)
        {
            hintText.text = "Tap an object for its definition. Pinch to resize, twist to rotate.";

            if (autoHidePlanes && planesVisible && !hiddenAutomatically)
            {
                SetPlanes(false);
                hiddenAutomatically = true;
            }
        }
        else
        {
            if (hiddenAutomatically)
            {
                SetPlanes(true);
                hiddenAutomatically = false;
            }

            if (planeManager.trackables.count == 0)
                hintText.text = "Move your phone slowly to scan the floor or a table...";
            else
                hintText.text = "Surface found! Tap it to place the Testing Lab.";
        }
    }

    public void TogglePlanes()
    {
        SetPlanes(!planesVisible);
    }

    void SetPlanes(bool visible)
    {
        planesVisible = visible;
        planeManager.enabled = visible;

        foreach (ARPlane plane in planeManager.trackables)
            plane.gameObject.SetActive(visible);
    }

    public void ResetScene()
    {
        placeOnPlane.RemovePlacedObject();
    }
}