using UnityEngine;
using UnityEngine.SceneManagement;



public enum GameState
    {
        Menu,
        Playing,
        GameOver
    }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState currentState;

    public int scoreCounter;
   
    void Awake()   // Life Cycle
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
       
    }

    void Start()
    {
        currentState = GameState.Menu;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("(2)GameScene");
        currentState = GameState.Playing;
        scoreCounter = 0;
    }

    public void AddScore(int amount)
    {
        scoreCounter += amount;
    }

    public void GameOver()
    {
        currentState = GameState.GameOver;

        PlayerPrefs.SetInt("FinalScore", scoreCounter);
        PlayerPrefs.Save();

        SceneManager.LoadScene("(3)GameOver");
    }
}