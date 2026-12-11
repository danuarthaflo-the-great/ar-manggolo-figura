using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class TogglePlaneVisualization : MonoBehaviour
{
    public ARPlaneManager planeManager;
    private bool visible = true;

    public void TogglePlanes()
    {
        visible = !visible;

        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(visible);
        }

        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        foreach (var plane in args.added)
        {
            plane.gameObject.SetActive(visible);
        }
    }
}