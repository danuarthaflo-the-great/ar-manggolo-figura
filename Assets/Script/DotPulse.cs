using UnityEngine;
using UnityEngine.UI;

public class DotPulse : MonoBehaviour
{
    [Tooltip("Makin besar makin cepat. 1.8 = satu tarikan napas sekitar 3,5 detik")]
    public float kecepatan = 1.8f;
    public float skalaMin = 0.85f;
    public float skalaMax = 1.2f;
    public float alphaMin = 0.45f;
    public float alphaMax = 1f;

    Image img;
    Vector3 skalaAwal;

    void Awake()
    {
        img = GetComponent<Image>();
        skalaAwal = transform.localScale;
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.unscaledTime * kecepatan) + 1f) * 0.5f; // 0..1
        transform.localScale = skalaAwal * Mathf.Lerp(skalaMin, skalaMax, t);

        if (img != null)
        {
            Color c = img.color;
            c.a = Mathf.Lerp(alphaMin, alphaMax, t);
            img.color = c;
        }
    }
}