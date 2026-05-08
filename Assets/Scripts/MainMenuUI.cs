using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject settingPopup;

    public GameObject backgroundDim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void openSetting()
    {


        settingPopup.SetActive(true);
        backgroundDim.SetActive(true);

        Time.timeScale = 0f;
    }
    public void CloseSetting()
    {
        settingPopup.SetActive(false);
        backgroundDim.SetActive(false);
        Time.timeScale = 1f;
    }
   public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }
    public void ResumeGame()
    {
        settingPopup.SetActive(false);
        backgroundDim.SetActive(false);

        Time.timeScale = 1f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
