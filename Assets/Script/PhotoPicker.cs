using UnityEngine;

public class PhotoPicker : MonoBehaviour
{
    public Renderer figuraFotoRenderer;
    private Texture2D currentTexture;
    public bool SudahPilihFoto => currentTexture != null;

    public void PickImage()
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (path == null) return;

            Texture2D texture = NativeGallery.LoadImageAtPath(path, maxSize: 2048, markTextureNonReadable: false);
            if (texture == null) return;

            currentTexture = texture;

            if (figuraFotoRenderer != null)
            {
                ApplyTexture(currentTexture);
            }
        }, "Pilih Foto untuk Figura", "image/*");
    }

    // Dipanggil setiap kali figura baru di-spawn ATAU model di-switch
    public void OnFiguraSpawned()
    {
        if (currentTexture != null && figuraFotoRenderer != null)
        {
            ApplyTexture(currentTexture);
        }
    }

    void ApplyTexture(Texture2D texture)
    {
        texture.wrapMode = TextureWrapMode.Clamp;

        Material mat = figuraFotoRenderer.material;
        mat.mainTexture = texture;

        float meshAspect = GetMeshAspect(figuraFotoRenderer);
        FitTextureAspect(mat, texture, meshAspect);
    }

    float GetMeshAspect(Renderer r)
    {
        Vector3 scale = r.transform.lossyScale;
        return scale.x / scale.y;
    }

    void FitTextureAspect(Material mat, Texture2D texture, float meshAspect)
    {
        float texAspect = (float)texture.width / texture.height;

        if (texAspect > meshAspect)
        {
            float scale = meshAspect / texAspect;
            mat.mainTextureScale = new Vector2(scale, 1);
            mat.mainTextureOffset = new Vector2((1 - scale) / 2, 0);
        }
        else
        {
            float scale = texAspect / meshAspect;
            mat.mainTextureScale = new Vector2(1, scale);
            mat.mainTextureOffset = new Vector2(0, (1 - scale) / 2);
        }
    }
}