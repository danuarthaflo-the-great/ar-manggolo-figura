using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class PlaceOnMarker : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject[] figuraPrefabs;
    public PhotoPicker photoPicker;
    public float targetWidth = 0.2f;   // lebar figura (meter)
    public bool flipFoto = false;

    private int selectedIndex = 0;
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();
    private Dictionary<string, Pose> lastPoses = new Dictionary<string, Pose>();

    void Start()
    {
        selectedIndex = Mathf.Clamp(SelectedFigura.PrefabIndex, 0,
                                    figuraPrefabs.Length - 1);
    }

    void OnEnable() { trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged; }
    void OnDisable() { trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged; }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs e)
    {
        foreach (var t in e.added) SpawnOrUpdate(t);
        foreach (var t in e.updated) SpawnOrUpdate(t);
    }

    void SpawnOrUpdate(ARTrackedImage img)
    {
        if (img.trackingState != TrackingState.Tracking) return;

        string name = img.referenceImage.name;
        // normal marker = up gambar, "atas" gambar = forward
        Quaternion q = Quaternion.LookRotation(img.transform.up, img.transform.forward);
        Pose pose = new Pose(img.transform.position, q);
        lastPoses[name] = pose;

        if (!spawnedObjects.ContainsKey(name)) InstantiateFiguraFor(name);
        else spawnedObjects[name].transform.SetPositionAndRotation(pose.position, pose.rotation);
    }

    void InstantiateFiguraFor(string name)
    {
        if (figuraPrefabs == null || figuraPrefabs.Length == 0) return;
        if (!lastPoses.ContainsKey(name)) return;

        Pose p = lastPoses[name];
        GameObject obj = FiguraFitter.Spawn(figuraPrefabs[selectedIndex], p.position,
                                            p.rotation, targetWidth, flipFoto);
        spawnedObjects[name] = obj;

        Transform foto = FiguraFitter.FindDeepChild(obj.transform, "Mesh_Foto");
        if (foto != null && photoPicker != null)
        {
            photoPicker.figuraFotoRenderer = foto.GetComponent<Renderer>();
            photoPicker.OnFiguraSpawned();
        }
    }

    public void SelectFigura(int index)
    {
        if (figuraPrefabs == null || index < 0 || index >= figuraPrefabs.Length) return;
        selectedIndex = index;

        foreach (var key in new List<string>(spawnedObjects.Keys))
        {
            Destroy(spawnedObjects[key]);
            spawnedObjects.Remove(key);
            InstantiateFiguraFor(key);
        }
    }
}