using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public static QuizManager instance;
    public AllFacts factDatabase;
    private UIManager uIManager;
    private GameManager gameManager;
    private int runsSinceLastQuiz;
    private Fact currentFact;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        uIManager = FindAnyObjectByType<UIManager>();
        GetFactForRun();
    }

    public void GetFactForRun()
    {
        currentFact = factDatabase.allFacts[Random.Range(0, factDatabase.allFacts.Count)];

        Time.timeScale = 0f;

        uIManager.ShowFactPanel(currentFact.factText);
    }  

    public void OnRunEnded()
    {
        uIManager = FindAnyObjectByType<UIManager>();

        runsSinceLastQuiz++;

        if (runsSinceLastQuiz >= 1) // adjustable based on outcome we prefer (Random.value >= 0.5f)
        {
            uIManager.ShowQuizPanel(currentFact.questionText, currentFact.answers);
            runsSinceLastQuiz = 0;
        }
        else
        {
            uIManager.ShowGameOverPanel();
        }
    }  

    public void CheckAnswer(int index)
    {   
        bool isCorrect = index == currentFact.correctIndex;

        if (isCorrect)
        {
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddBead(100);
                AudioManager.instance.PlaySFX(AudioManager.instance.correctQuizSound);
            }
        }
        else
        {
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddBead(-100); 
                AudioManager.instance.PlaySFX(AudioManager.instance.wrongQuizSound);
            }
           
        }
        
        uIManager.HideQuizPanel();
        uIManager.StartCoroutine(uIManager.ShowFeedback(isCorrect));
    }
}