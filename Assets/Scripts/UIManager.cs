using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject factPanel;
    public GameObject quizPanel;
    public GameObject feedbackPanel;
    public GameObject pausePanel;


    [Header("Text Elements")]
    public TextMeshProUGUI beadCountText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI factText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI feedbackText;
    
    [Header("Buttons")]
    public Button[] answerButtons;

    [Header("Icons")]
    public Image checkmarkIcon;
    public Sprite correctIcon;
    public Sprite wrongIcon;


    public void UpdateBeadText()
    {
        beadCountText.text = "" + ScoreManager.instance.beadCount.ToString();
    }

    public void UpdateScoreText()
    {
        scoreText.text = "" + ScoreManager.instance.score.ToString();
    }

    public void ShowFactPanel(string content)
    {
        factText.text = content;
        factPanel.SetActive(true);
    }

    public void ShowQuizPanel(string question, string[] options)
    {
        quizPanel.SetActive(true);
        questionText.text = question;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i < options.Length)
            {
                answerButtons[i].gameObject.SetActive(true);
                answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = options[i];
            }
            else
            {
                answerButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void HideQuizPanel()
    {
        quizPanel.SetActive(false);
    }

    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null) 
        {
            gameOverPanel.SetActive(true);
        }
        else 
        {
            Debug.LogError("GameOverPanel is not assigned in the Inspector!");
        }
    }

    public void StartGameplayAfterFact()
    {
        factPanel.SetActive(false); 
        Time.timeScale = 1f;        
    }

    public void OnAnswerButtonClicked(int index)
    {
        if (QuizManager.instance != null)
        {
            QuizManager.instance.CheckAnswer(index);
        }
    }

    public IEnumerator ShowFeedback(bool isCorrect)
    {
        feedbackPanel.SetActive(true);

        if (isCorrect)
        {
            feedbackText.text = "CORRECT!\n+100 BEADS";
            feedbackText.color = Color.green;
            checkmarkIcon.sprite = correctIcon;
        }
        else
        {
            feedbackText.text = "WRONG!\n-100 BEADS";
            feedbackText.color = Color.red;
            checkmarkIcon.sprite = wrongIcon;
        }

        yield return new WaitForSecondsRealtime(3f);

        feedbackPanel.SetActive(false);
        ShowGameOverPanel();
    }

    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);
    }

    public void HidePausePanel()
    {
        pausePanel.SetActive(false);
    }
}