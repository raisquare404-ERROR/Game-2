using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score;
    public int highScore = 0;
    public int level;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI levelText;

    public GameObject settingPopup;

    public int totalCollectables;
    public int collected = 0;

    public GameObject portal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
       
        
            instance = this;
        
       // Debug.Log("GameManager instance: " + gameObject.name);
    }


    void Start()
    {
        totalCollectables = FindObjectsByType<Collectables>(FindObjectsSortMode.None).Length;
        portal.SetActive(false);
        //LOad high Score
        highScore = PlayerPrefs.GetInt("highScore", 0);

        UpdateHighScoreUI(); // REQUIRED
        UpdateScoreUI();     // optional but good
        UpdateLevelUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))// esc to exit
        {
            if (settingPopup.activeSelf)
                ResumeGame();
            else
                openSetting();
        }
       

    }
    public void AddScore(int amount)
        {
        score += amount;
        UpdateScoreUI(); //score UI Update
        CheckHighScore(); //check if score is higher than high score
    }
    public void CheckHighScore()
    {
        if(score>highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("highScore", highScore);
            UpdateHighScoreUI();
            PlayerPrefs.Save(); //  ensures saving
        }
       // PlayerPrefs.SetInt("highScore", highScore);
        

    }
    void UpdateScoreUI()
    {
        scoreText.text = "Score:" + score;
    }
    void UpdateHighScoreUI()
    {
        highScoreText.text = "High Score:" + highScore;
    }
    void UpdateLevelUI()
    {
        int levelIndex = SceneManager.GetActiveScene().buildIndex;
        levelText.text = "Level: " + levelIndex;
    }
    public void NextLevel()
    {
        level++;
        UpdateLevelUI();
    }
    public void openSetting()
    {
        settingPopup.SetActive(true);
       // backgroundDim.SetActive(true);

        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        settingPopup.SetActive(false);
        Time.timeScale = 1f;
    }

    public void  AddCollectable()
    {
        collected++;
        if (collected >= totalCollectables)
        {
            // OPEN portal
            portal.SetActive(true);
        }
        else
        {
            // KEEP portal closed
            portal.SetActive(false);
        }
    }
    public bool AllCollected()
    {
        return collected >= totalCollectables;
    }
    public void GameOver()
    {
        settingPopup.SetActive(true);
        Time.timeScale = 0f; // freeze game
    }
}
