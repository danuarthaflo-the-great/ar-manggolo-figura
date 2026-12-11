using UnityEngine;

public static class FiguraFitter
{
    // wallRot: forward = normal dinding (ke arah user), up = atas
    public static GameObject Spawn(GameObject prefab, Vector3 wallPoint, Quaternion wallRot,
                                   float targetWidth, bool flipFoto)
    {
        GameObject obj = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);

        // Orientasi kanonik: sisi depan Mesh_Foto menghadap +Z
        Transform foto = FindDeepChild(obj.transform, "Mesh_Foto");
        Quaternion fotoRel = foto != null ? foto.rotation : Quaternion.identity;
        Quaternion rc = Quaternion.LookRotation(flipFoto ? Vector3.forward : Vector3.back, Vector3.up)
                        * Quaternion.Inverse(fotoRel);
        obj.transform.rotation = rc;

        // Normalisasi lebar
        Bounds b = GetBounds(obj);
        float panjang = Mathf.Max(b.size.x, b.size.y);
        if (panjang > 0.0001f) obj.transform.localScale *= targetWidth / panjang;
        b = GetBounds(obj);

        // Anchor = tengah bingkai, sisi belakang (menempel tembok)
        Vector3 anchor = new Vector3(b.center.x, b.center.y, b.min.z);

        GameObject pivot = new GameObject("FiguraPivot");
        obj.transform.SetParent(pivot.transform, false);
        obj.transform.localPosition = -anchor;
        obj.transform.localRotation = rc;
        pivot.transform.SetPositionAndRotation(wallPoint, wallRot);
        return pivot;
    }

    static Bounds GetBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    public static Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform r = FindDeepChild(child, name);
            if (r != null) return r;
        }
        return null;
    }
}