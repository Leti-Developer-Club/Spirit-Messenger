using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class HomeMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject homePanel_Initial;
    public GameObject homePanel_Final;
    public GameObject memoryPanel;
    public GameObject regionsPanel;
    public GameObject ranksPanel;
    public GameObject settingsPanel;

    [Header("Stats Text Elements")]
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI totalBeadsText;
    private int completedFirstRun;

    private void Start()
    {
        completedFirstRun = PlayerPrefs.GetInt("CompletedFirstRun", 0);

        if (completedFirstRun == 0)
        {
            ShowInitialHomePanel();
        }
        else
        {
            ShowFinalHomePanel();
        }

        DisplayStats();  // display game stats on home screen
    }

    public void ShowInitialHomePanel()
    {
        homePanel_Final.SetActive(false);
        homePanel_Initial.SetActive(true);
    }

    public void ShowFinalHomePanel()
    {
        ranksPanel.SetActive(false);
        memoryPanel.SetActive(false);
        regionsPanel.SetActive(false);
        homePanel_Initial.SetActive(false);
        homePanel_Final.SetActive(true);
    }

    private void DisplayStats()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0); 
        int totalBeads = PlayerPrefs.GetInt("TotalBeads", 0);

        highScoreText.text = "Best:\n " + highScore;
        totalBeadsText.text = "" + totalBeads;
    }

    public void ShowMemoryPanel()
    {
        homePanel_Final.SetActive(false);
        regionsPanel.SetActive(false);
        ranksPanel.SetActive(false);
        memoryPanel.SetActive(true);
    }

    public void ShowRegionsPanel()
    {
        homePanel_Final.SetActive(false);
        ranksPanel.SetActive(false);
        memoryPanel.SetActive(false);
        regionsPanel.SetActive(true);
    }

    public void ShowRanksPanel()
    {
        homePanel_Final.SetActive(false);
        memoryPanel.SetActive(false);
        regionsPanel.SetActive(false);
        ranksPanel.SetActive(true);
    }

    public void ShowSettingsPanel()
    {
        settingsPanel.SetActive(true);
    }

    public void HideSettingsPanel()
    {
        settingsPanel.SetActive(false);
    }
}