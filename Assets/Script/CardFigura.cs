using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CardFigura : MonoBehaviour
{
    public FiguraData data;
    public Image imgFoto;
    public TMP_Text txtNama, txtHarga;
    public Button btnFoto, btnPratinjau;

    void Start()
    {
        imgFoto.sprite = data.foto;
        txtNama.text = data.nama;
        txtHarga.text = data.harga;

        btnFoto.onClick.AddListener(() =>
        {
            SelectedFigura.Data = data;
            SceneManager.LoadScene("DetailKatalog");
        });

        btnPratinjau.onClick.AddListener(() =>
        {
            SelectedFigura.PrefabIndex = data.prefabIndex;
            SceneManager.LoadScene("ARMarkerbase");
        });
    }
}