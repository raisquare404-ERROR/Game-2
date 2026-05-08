using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;
using JetBrains.Annotations;
public class PlayerController : MonoBehaviour
{
    public GameObject mobileUI;
    bool isMobile;
    public bool moveLeft;
    public bool moveRight;

    [SerializeField] private float speed = 3.0f;

    private Rigidbody2D playerRB;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private float jumpForce = 5f;

    [SerializeField] private Animator animator;

    [SerializeField] private bool isGrounded;

    private float xPosLastFrame;

    public float horizontalInput;


    private Vector2 movement;

    private bool isDied = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
    {
        Debug.Log("Script is on: " + gameObject.name);

        playerRB = GetComponent<Rigidbody2D>();

        if (playerRB == null)
        {
            Debug.LogError("RB NOT FOUND on: " + gameObject.name);
        }
    }


    void Start()
    {
      

        SetupButtons();
        mobileUI = GameObject.Find("MobileCanvasUI");
         isMobile = Application.isMobilePlatform;
      mobileUI.SetActive(isMobile);

        if (mobileUI != null)
        {
            mobileUI.SetActive(Application.isMobilePlatform);
        }
        else
        {
            Debug.LogWarning("Mobile UI not found in scene!");
        }

    }

    // Update is called once per frame
    void Update()
    {
        
      //  HandleMovement(); // keyboard
        if (isMobile)
        {
            MobileInput();
        }
        else
        {
            HandleMovement();
        }
        FlipCharacterX();


        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
      
      
    }
    private void FlipCharacterX()
    {
        if (transform.position.x > xPosLastFrame)
        {
            //we are moving to right 
            spriteRenderer.flipX = false;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            //we are moving to left
            spriteRenderer.flipX = true;
        }

        xPosLastFrame = transform.position.x;
    }
    public void HandleMovement()
    {
        //input will store a value between -1 and  +1
        //GetAxisRaw() takes exaclty -1 or +1
        //Getaxis() takes a value between and u to -1 to +1(useful for acceleration)
        // getting axis is mapped to a/d left/right arrow and Joystick left/right


        // Keyboard fallback (for PC/Web)
        float horizontalInput = Input.GetAxis("Horizontal");

        movement.x = horizontalInput * speed * Time.deltaTime;
        transform.Translate(movement);

        //Animation
        if (horizontalInput != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);

        }
    }

    public void Jump()
    {
        if (playerRB == null || !isGrounded) return;

        playerRB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Trap"))
        {
            Die();

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
           // animator.SetBool("isGrounded", true);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
           // animator.SetBool("isGrounded", false);
        }
    
}

    public void Die()
    {
        if (isDied) return;

        isDied = true;

        //Stop movement
        speed = 0f;
        playerRB.linearVelocity = Vector2.zero;


        //play hit animation 
        animator.SetBool("isHit", true);


        // delay music stop (your previous logic)
        AudioManager.instance.StopMusic(3); // stop background music
        AudioManager.instance.PlaySFX(AudioManager.instance.deathSound);
        AudioManager.instance.StopMusicImmediate();

        //after delay --play die animation
        Invoke(nameof(PlayDeathAnimation), 0.5f);

        //save high score
        GameManager.instance.CheckHighScore();

        // open settings popup + freeze game
        GameManager.instance.GameOver();

        animator.SetBool("isDied", true);
    }

    void PlayDeathAnimation()
    {
        animator.SetBool("isDied", true);

        // destroy after death animation
        Destroy(gameObject, 5f);
        // Invoke(nameof(FreezeGame), 0.05f);
    }
    public void FreezeGame()
    {
        Time.timeScale = 0f;
    }

    void MobileInput()
    {
        movement.x = 0f;

        if (moveLeft)
        {
            movement.x = -speed * Time.deltaTime;

        }
        else if (moveRight)
        {
            movement.x = speed * Time.deltaTime;

        }
        transform.Translate(movement);

        animator.SetBool("isRunning", movement.x != 0);
    }
        //button Functions
    public void OnLeftDown() => moveLeft = true;
    public void OnLeftUp() => moveLeft = false;
    public void OnRightDown() => moveRight = true;
    public void OnRightUp() => moveRight = false;

    void SetupButtons()
    {
        GameObject leftBtn = GameObject.Find("Left-button");
        GameObject rightBtn = GameObject.Find("right-button");
        GameObject jumpBtn = GameObject.Find("Jump-button");

        if (leftBtn != null)
        {
            var trigger = leftBtn.GetComponent<UnityEngine.EventSystems.EventTrigger>();
            trigger.triggers.Clear();

            AddEvent(trigger, UnityEngine.EventSystems.EventTriggerType.PointerDown, () => OnLeftDown());
            AddEvent(trigger, UnityEngine.EventSystems.EventTriggerType.PointerUp, () => OnLeftUp());
        }

        if (rightBtn != null)
        {
            var trigger = rightBtn.GetComponent<UnityEngine.EventSystems.EventTrigger>();
            trigger.triggers.Clear();

            AddEvent(trigger, UnityEngine.EventSystems.EventTriggerType.PointerDown, () => OnRightDown());
            AddEvent(trigger, UnityEngine.EventSystems.EventTriggerType.PointerUp, () => OnRightUp());
        }

        if (jumpBtn != null)
        {
            var btn = jumpBtn.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(Jump);
        }
    }
    void AddEvent(UnityEngine.EventSystems.EventTrigger trigger,
              UnityEngine.EventSystems.EventTriggerType type,
              UnityEngine.Events.UnityAction action)
    {
        var entry = new UnityEngine.EventSystems.EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener((data) => action());
        trigger.triggers.Add(entry);
    }





}


