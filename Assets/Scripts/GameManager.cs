using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UIManager uIManager;
    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        uIManager = FindAnyObjectByType<UIManager>();
    }
    

    public void GameOver()
    {
        int finalScore = ScoreManager.instance.GetCurrentScore();    // get session score
        int finalBeads = ScoreManager.instance.GetCurrentBeads();    // get session beads collected
        SaveGameStats(finalScore, finalBeads);     // do saving

        if (isGameOver) return;
        isGameOver = true;

        Time.timeScale = 0f;

        FindAnyObjectByType<QuizManager>().OnRunEnded();

        PlayerPrefs.SetInt("CompletedFirstRun", 1);
        PlayerPrefs.Save();
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        uIManager.ShowPausePanel();
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        uIManager.HidePausePanel();
    }

    public void QuitGame()
    {
        GameOver();
        uIManager.HidePausePanel();
    }

    public void SaveGameStats(int score, int beads)
    {
        // save sesssion score to high score if highest ever

        if (score > PlayerPrefs.GetInt("HighScore",0))   
        {
            PlayerPrefs.SetInt("HighScore", score);
        }

        // add session beads to overall total and save it

        int total = PlayerPrefs.GetInt("TotalBeads", 0);  
        PlayerPrefs.SetInt("TotalBeads", total + beads);

    }
}