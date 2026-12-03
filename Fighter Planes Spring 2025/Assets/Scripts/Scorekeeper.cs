using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scorekeeper : MonoBehaviour
{
    public int highScore;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void UpdateHighScore(int score)
    {
        if(score > highScore)
        {
            highScore = score;
        }
    }
}
