using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class Menu : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;
    private Scorekeeper scorekeeper;
    public void Start()
    {  
        scorekeeper = GameObject.Find("ScoreKeeper").GetComponent<Scorekeeper>();
        highScoreText.text = "High Score: " + scorekeeper.highScore;
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Game");          
    }   
    public void QuitGame()
    {
        Application.Quit();
    }
}
