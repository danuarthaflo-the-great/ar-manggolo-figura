using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    // Nama scene (satu tempat, mudah diubah)
    const string SceneMainMenu = "MainMenu";
    const string SceneListKatalog = "ListKatalog";
    const string SceneMarkerless = "ARFiguraScene";
    const string SceneMarkerbase = "ARMarkerbase";

    public ScrollRect scroll;
    [Tooltip("Scene tujuan tombol back HP. Kosong = keluar aplikasi (untuk MainMenu).")]
    public string backScene = "";

    [Header("Konsultasi")]
    [Tooltip("Format internasional tanpa + dan tanpa 0 di depan, contoh: 6281234567890")]
    public string nomorWA = "6285158129774";
    [TextArea] public string pesanDefault = "Halo, saya ingin konsultasi soal figura.";
    public string linkLain = "";

    public void OpenWhatsApp()
    {
        string pesan = pesanDefault;
        var d = SelectedFigura.Data;

        if (d != null)
        {
            string kodeFoto = d.foto != null ? d.foto.name : "-";
            pesan =
                "Halo, saya tertarik dengan produk berikut:\n" +
                $"Nama: {d.nama}\n" +
                $"Harga: {d.harga}\n" +
                $"Ukuran: {d.ukuran}\n" +
                $"Bahan: {d.bahan}\n" +
                $"Kode foto: {kodeFoto}\n\n" +
                "Boleh konsultasi untuk pemesanan?";
        }

        Application.OpenURL($"https://wa.me/{nomorWA}?text={System.Uri.EscapeDataString(pesan)}");
    }

    public void OpenLink()
    {
        if (!string.IsNullOrEmpty(linkLain)) Application.OpenURL(linkLain);
    }

    public void OpenMainMenu() => SceneManager.LoadScene(SceneMainMenu);
    public void OpenListKatalog() => SceneManager.LoadScene(SceneListKatalog);
    public void OpenMarkerless() => SceneManager.LoadScene(SceneMarkerless);
    public void OpenMarkerbase() => SceneManager.LoadScene(SceneMarkerbase);

    public void ScrollToTop()
    {
        if (scroll == null) scroll = FindObjectOfType<ScrollRect>();
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }

    void Update()
    {
        // Tombol back Android
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (!string.IsNullOrEmpty(backScene)) SceneManager.LoadScene(backScene);
        else Application.Quit();
    }



    const string SceneKredit = "Kredit";

    [Header("Unduh Marker")]
    public Texture2D[] markerTextures;   // marker yang sama dengan MarkerLibrary
    public string linkMarkerPdf = "";    // opsional: link PDF
    public GameObject toast;
    public TMP_Text txtStatus;
    public TMP_Text txtVersi;            // dipakai di halaman Kredit

    Coroutine toastRoutine;

    void Start()
    {
        if (txtVersi != null) txtVersi.text = "Versi " + Application.version;
        if (toast != null) toast.SetActive(false);
    }

    public void OpenKredit() => SceneManager.LoadScene(SceneKredit);

    public void UnduhMarker()
    {
        int total = 0;
        foreach (var tex in markerTextures) if (tex != null) total++;

        if (total == 0)
        {
            ShowToast("Marker belum tersedia");
            return;
        }

        int selesai = 0, berhasil = 0;

        foreach (var tex in markerTextures)
        {
            if (tex == null) continue;

            NativeGallery.SaveImageToGallery(tex, "Manggolo AR", "Marker_" + tex.name + ".png",
                (success, path) =>
                {
                    selesai++;
                    if (success) berhasil++;
                    if (selesai < total) return; // tunggu semua marker selesai

                    ShowToast(berhasil > 0
                        ? berhasil + " marker disimpan ke galeri (album Manggolo AR)"
                        : "Gagal menyimpan, cek izin penyimpanan");
                });
        }
    }

    public void UnduhMarkerPdf()
    {
        if (!string.IsNullOrEmpty(linkMarkerPdf)) Application.OpenURL(linkMarkerPdf);
        else ShowToast("Link PDF belum diatur");
    }

    void ShowToast(string pesan)
    {
        if (toast == null || txtStatus == null) return;
        txtStatus.text = pesan;
        toast.SetActive(true);
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(HideToast());
    }

    IEnumerator HideToast()
    {
        yield return new WaitForSeconds(2.5f);
        toast.SetActive(false);
    }
}