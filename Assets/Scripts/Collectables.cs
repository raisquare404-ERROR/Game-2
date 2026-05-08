using Unity.Jobs;
using UnityEngine;

public class Collectables : MonoBehaviour
{
    public GameObject portal;
    [SerializeField] private Animator animator;


    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // Debug.Log("Collectable created");
    }

    // Update is called once per frame
    void Update()
    {
        //Collect();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(10);
            
                GameManager.instance.AddCollectable();
               AudioManager.instance.sfxSource.PlayOneShot(AudioManager.instance.collectSound);
            //  Debug.Log("Something entered: ");
            Destroy(gameObject);

            
            // Collect();
        }
    }
    private void Collect()
    {
       

    }
}
