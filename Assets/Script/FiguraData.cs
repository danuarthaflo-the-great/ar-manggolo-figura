using UnityEngine;

[CreateAssetMenu(menuName = "Manggolo/Figura Data")]
public class FiguraData : ScriptableObject
{
    public int prefabIndex;      // index di array figuraPrefabs (0-4)
    public string nama;
    public string harga = "Rp175.000";
    public string ukuran = "30 x 40 cm";
    public string bahan = "Kayu";
    [TextArea] public string deskripsi;
    public Sprite foto;
}