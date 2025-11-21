using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    private PlayerInputActions inputActions;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public AudioSource jumpSound;


    private void Awake()
    {
        logic = GameObject.FindGameObjectWithTag("Logic")?.GetComponent<LogicScript>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Gameplay.Enable();
        inputActions.Gameplay.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Jump.performed -= OnJump;
        inputActions.Gameplay.Disable();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (birdIsAlive && myRigidbody != null)
        {
            myRigidbody.linearVelocity = Vector2.up * 10f;
        }
        if (transform.position.y > 17 || transform.position.y < -17)
        {
            logic.gameOver();
        }
        if (birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * 10f;
            jumpSound.Play();  // Play jump sound effect
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (logic != null)
        {
            logic.gameOver();
        }
        birdIsAlive = false;
    }
}
