using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARGuide : MonoBehaviour
{
    public enum Mode { Markerless, Markerbase }

    public Mode mode;
    public ARPlaneManager planeManager;               // isi di Markerless
    public ARTrackedImageManager trackedImageManager; // isi di Markerbase
    public PhotoPicker photoPicker;

    [Header("UI")]
    public CanvasGroup panel;
    public TMP_Text txtPanduan;

    [Header("Pesan")]
    [TextArea] public string pesanCari = "Arahkan kamera ke dinding";
    [TextArea] public string pesanTerdeteksi = "Dinding terdeteksi! Silakan pilih foto";
    [TextArea] public string pesanSukses = "Sukses! Silahkan sesuaikan preferensi figura anda.";
    public float durasiSukses = 4f;

    enum Tahap { Cari, Pilih, Sukses, Selesai }
    Tahap tahap = (Tahap)(-1);
    bool terdeteksi;
    Coroutine fadeRoutine;

    void Start()
    {
        panel.alpha = 0f;
        SetTahap(Tahap.Cari);
    }

    void Update()
    {
        if (tahap == Tahap.Selesai) return;

        if (!terdeteksi) terdeteksi = CekTerdeteksi();

        Tahap target = Tahap.Cari;
        if (terdeteksi)
            target = (photoPicker != null && photoPicker.SudahPilihFoto) ? Tahap.Sukses : Tahap.Pilih;

        if (target != tahap) SetTahap(target);
    }

    bool CekTerdeteksi()
    {
        if (mode == Mode.Markerless)
            return planeManager != null && planeManager.trackables.count > 0;

        if (trackedImageManager == null) return false;
        foreach (var t in trackedImageManager.trackables)
            if (t.trackingState == TrackingState.Tracking) return true;
        return false;
    }

    void SetTahap(Tahap baru)
    {
        tahap = baru;
        switch (baru)
        {
            case Tahap.Cari: Tampilkan(pesanCari); break;
            case Tahap.Pilih: Tampilkan(pesanTerdeteksi); break;
            case Tahap.Sukses:
                Tampilkan(pesanSukses);
                StartCoroutine(SembunyikanSetelah(durasiSukses));
                break;
        }
    }

    void Tampilkan(string pesan)
    {
        txtPanduan.text = pesan;
        Fade(1f);
    }

    void Fade(float target)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(target));
    }

    IEnumerator FadeTo(float target)
    {
        float awal = panel.alpha;
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            panel.alpha = Mathf.Lerp(awal, target, t / 0.25f);
            yield return null;
        }
        panel.alpha = target;
    }

    IEnumerator SembunyikanSetelah(float detik)
    {
        yield return new WaitForSecondsRealtime(detik);
        tahap = Tahap.Selesai;
        Fade(0f);
    }
}