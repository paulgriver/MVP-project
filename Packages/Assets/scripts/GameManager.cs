using UnityEngine; // Core Unity Connection
using UnityEngine.UI; // Manage and edit the UI canvas and other components
using UnityEngine.SceneManagement; // Manage and change the scene being run

public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    #endregion

    #region Variables
    public GameState currentState = GameState.PreGame;
    public float globalspeed = 1.0f;
    public GameObject[] menuPanels = new GameObject[3];

    public int score = 0;
    public Text scoreText;
    #endregion

    void SetMenuPanel()
    {
        for (int i = 0; i < menuPanels.Length; i++)
        {
            menuPanels[i].SetActive(false);
        }
        menuPanels[(int)currentState].SetActive(true);

    }
    public void SetState(GameState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case GameState.PreGame:
                score = 0;
                globalspeed = 0;
                break;
            case GameState.Game:
                globalspeed = 1.0f;
                break;
            case GameState.PostGame:
                globalspeed = 0;
                break;
        }
        SetMenuPanel();
    }

    public void RestartGame()
    {
        SetState(GameState.PreGame);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UpdateScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    private void OnEnable()
    {
        SetState(GameState.PreGame);
    }
   public void ExitToDesktop()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
public enum GameState
{
    PreGame,
    Game,
    PostGame
}