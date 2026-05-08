using UnityEngine;

public class TrapBehave : MonoBehaviour
{
    private Rigidbody2D playerRB;


    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
  

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Get Player script
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                player.Die(); //  This will handle animation + death
            }
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
          animator.SetBool("isHit", true);
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                player.Die();
            }
        }
        

    }
}
