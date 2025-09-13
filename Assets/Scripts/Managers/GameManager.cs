using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }
    private SceneController sceneController;

    // Game states
    public enum GameState { MainMenu, Playing, Paused }
    public GameState State { get; private set; }

    private void Awake()
    {
        // Enforce singleton (only one GameManager)
        if (Instance != null && Instance != this)
        {
            Debug.Log("Instance != null");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // persist across scenes
    }

    private void Start()
    {
        InitializeComponents();

        SetState(GameState.MainMenu);

        StartGame();
    }

    // Change game state
    public void SetState(GameState newState)
    {
        State = newState;
        Debug.Log("Game State changed to: " + newState);

        switch (newState)
        {
            case GameState.MainMenu:
                // Setup menu UI
                break;

            case GameState.Playing:
                // Initialize gameplay
                break;

            case GameState.Paused:
                // Freeze time
                Time.timeScale = 0f;
                break;
        }
    }

    public void InitializeComponents()
    {
        sceneController = SimpleFactoryBusiness.Instance.TryGetComponent<SceneController>(transform);
    }


    public void StartGame()
    {
        sceneController.LoadScene(SceneTable.SCENE_MENU, LoadSceneMode.Single);
    }
}
