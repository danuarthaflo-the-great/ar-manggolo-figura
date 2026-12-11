using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneNavigator : MonoBehaviour
{
    public ScrollRect scroll;
    public string backScene = "MainMenu"; // tujuan tombol back HP

    public void Load(string sceneName) => SceneManager.LoadScene(sceneName);

    public void ScrollToTop()
    {
        if (scroll == null) scroll = FindObjectOfType<ScrollRect>();
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }

    void Update()
    {
        // Tombol back Android
        if (Input.GetKeyDown(KeyCode.Escape)) SceneManager.LoadScene(backScene);
    }
}