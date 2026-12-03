using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private Scorekeeper Scorekeeper;
    public GameObject enemyOnePrefab;
    public GameObject enemyTwoPrefab;
    public GameObject coinPrefab;
    public int score;
    private AudioSource audioSource;
    [SerializeField] private TMP_Text scoreText;
    
    public GameObject playerPrefab;
    public GameObject cloudPrefab;

    public TextMeshProUGUI livesText;

    public GameObject[] powerupPrefabs;
    public TextMeshProUGUI powerupText;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    // Start is called before the first frame update
    //making changes
    void Start()
    {
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        CreateSky();
        audioSource = GetComponent<AudioSource>();
        InvokeRepeating("CreateEnemyOne", 1, 2);
        InvokeRepeating("CreateEnemyTwo", 1, 7);
        InvokeRepeating("CreateCoin", 1, 5);
        StartCoroutine(SpawnPowerup());
        powerupText.text = "No powerups yet!";
        Scorekeeper = GameObject.Find("ScoreKeeper").GetComponent<Scorekeeper>();
    }

   // Update is called once per frame
// Updates the UI to display the player's current score
void Update()
{
   scoreText.text = "Score: " + score;
}
    void CreateEnemyOne()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }
    void CreateEnemyTwo()
    {
        Instantiate(enemyTwoPrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }
    void CreateCoin()
    {
        Instantiate(coinPrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }

    public void PlaySound(AudioClip sound, float vol)
    {
        audioSource.PlayOneShot(sound, vol);
    }

    void CreateSky()
    {
        for (int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }
        
    }

    public void ChangeLivesText (int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }

    public void AddScore(int earnedScore)
    {
        score = score + earnedScore;
    }

    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(10, 15);
        yield return new WaitForSeconds(spawnTime);
        int num = Random.Range(0, 2);
        CreatePowerup(num);
        StartCoroutine(SpawnPowerup());
    }

    void CreatePowerup(int num)
    {
        Instantiate(powerupPrefabs[num], new Vector3(Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f), verticalScreenSize, 0), Quaternion.identity);
    }


    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;
            case 4:
                powerupText.text = "Shield!";
                break;
            case 5:
                powerupText.text = "Triple Shot";
                break;
            default:
                powerupText.text = "No powerups yet!";
                break;
        }
    }
    public void BackToMenu()
    {
        Scorekeeper.UpdateHighScore(score);
        Invoke("SwitchScenes", 4f);
    }
    public void SwitchScenes()
    {
        SceneManager.LoadScene("Menu");
    }

}

