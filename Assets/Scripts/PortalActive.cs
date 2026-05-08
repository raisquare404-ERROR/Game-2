using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalActive : MonoBehaviour
{

    public string nextLevel;
    public bool playerNear = false;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerNear = true;
            if(GameManager.instance.AllCollected()&& playerNear)
            {
               
                Debug.Log("All items collected");
                LoadNextLevel();
            }
            else
            {
                playerNear=false;
                GameManager.instance.NextLevel();
                Debug.Log("Collect all items to proceed to the next level!");
            }
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
    public void LoadNextLevel()
    {
        SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex + 1);
    }
}
