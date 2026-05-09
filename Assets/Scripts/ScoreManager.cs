using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public Transform player;

    private UIManager uIManager;
    public int scoreMultiplier = 10;
    public int score = 0;
    public int beadCount = 0;

    public int GetCurrentScore() => score;
    public int GetCurrentBeads() => beadCount;


    void Awake()
    {
        instance = this;
        uIManager = FindAnyObjectByType<UIManager>();
    }

    void Update()
    {
        ScoreCounter();
    }

    public void AddBead(int amount)
    {
        beadCount += amount;
        uIManager.UpdateBeadText();
    }

    public void ScoreCounter()
    {
        score = (int)player.transform.position.z * scoreMultiplier;
        uIManager.UpdateScoreText();
    }

}