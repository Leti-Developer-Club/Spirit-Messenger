using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Fact 
{
    public string factText;
    public string questionText;
    public string[] answers;
    public int correctIndex;
}

[CreateAssetMenu(fileName = "AllFacts", menuName = "Facts/Fact Library")]
public class AllFacts : ScriptableObject
{
    public List<Fact> allFacts = new List<Fact>();
}