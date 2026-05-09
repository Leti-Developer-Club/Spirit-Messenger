using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void PlayGame()
    {
        // QuizManager.instance.GetFactForRun();
        SceneManager.LoadScene("GameScene");
    }

    public void RestartGame()
    {
        // QuizManager.instance.GetFactForRun();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoHome()
    {
        SceneManager.LoadScene("HomeScene");
    }
}