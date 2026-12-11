using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class PlaceFigura : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject[] figuraPrefabs;
    public PhotoPicker photoPicker;
    public float targetWidth = 0.4f;   // ukuran figura (meter)
    public bool flipFoto = false;

    private int selectedIndex = 0;
    private GameObject spawnedFigura;
    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private bool hasPlaced = false;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private static readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    // True kalau titik sentuh mengenai elemen UI (panel, tombol)
    bool TapMengenaiUI(Vector2 posisiLayar)
    {
        if (EventSystem.current == null) return false;
        var data = new PointerEventData(EventSystem.current) { position = posisiLayar };
        uiHits.Clear();
        EventSystem.current.RaycastAll(data, uiHits);
        return uiHits.Count > 0;
    }

    void Update()
    {
        if (Input.touchCount == 0) return;
        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (TapMengenaiUI(touch.position)) return; // tap di UI diabaikan

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            Vector3 n = hitPose.up;
            n.y = 0f;
            if (n.sqrMagnitude < 0.0001f) n = Vector3.forward;
            n.Normalize();

            // pastikan normal menghadap kamera
            if (Vector3.Dot(n, Camera.main.transform.position - hitPose.position) < 0f) n = -n;

            lastPosition = hitPose.position;
            lastRotation = Quaternion.LookRotation(n, Vector3.up);
            hasPlaced = true;

            if (spawnedFigura != null) Destroy(spawnedFigura);
            InstantiateFigura();
        }
    }

    void InstantiateFigura()
    {
        if (figuraPrefabs == null || figuraPrefabs.Length == 0) return;

        spawnedFigura = FiguraFitter.Spawn(figuraPrefabs[selectedIndex], lastPosition,
                                           lastRotation, targetWidth, flipFoto);

        Transform foto = FiguraFitter.FindDeepChild(spawnedFigura.transform, "Mesh_Foto");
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

        if (hasPlaced)
        {
            if (spawnedFigura != null) Destroy(spawnedFigura);
            InstantiateFigura();
        }
    }
}