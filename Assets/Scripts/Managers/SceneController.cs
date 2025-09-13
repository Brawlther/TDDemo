using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour{
    public static SceneController Instance { get; private set; }
    void Awake()
    {
        // Enforce singleton (only one GameManager)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // persist across scenes
    }
    public void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Additive)
    {
        SceneManager.LoadScene(sceneName, mode);
    } 
}
