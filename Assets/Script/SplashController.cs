using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashController : MonoBehaviour
{
    public float splashDuration = 3f;
    public string nextSceneName = "MainMenu";

    void Start()
    {
        Invoke(nameof(LoadNextScene), splashDuration);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}