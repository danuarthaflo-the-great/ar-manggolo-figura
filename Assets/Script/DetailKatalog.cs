using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class DetailKatalog : MonoBehaviour
{
    public FiguraData dataUji; // hanya untuk tes langsung di scene ini
    public Image imgFoto;
    public TMP_Text txtNama, txtHarga, txtDeskripsi, txtUkuran, txtBahan;

    FiguraData data;

    void Start()
    {
        data = SelectedFigura.Data != null ? SelectedFigura.Data : dataUji;
        if (data == null) return;

        SelectedFigura.Data = data; // dipakai OpenWhatsApp

        if (data.foto != null) imgFoto.sprite = data.foto;
        txtNama.text = data.nama;
        txtHarga.text = data.harga;
        txtDeskripsi.text = data.deskripsi;
        txtUkuran.text = data.ukuran;
        txtBahan.text = data.bahan;
    }

    public void OpenAR()
    {
        if (data == null) return;
        SelectedFigura.PrefabIndex = data.prefabIndex;
        SceneManager.LoadScene("ARMarkerbase");
    }
}