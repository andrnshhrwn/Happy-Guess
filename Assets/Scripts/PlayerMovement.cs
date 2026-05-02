using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    public string playerName = "Chriss";
    [SerializeField] private float speed = 5f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        playerName = "Chris the Vilain";
        Debug.Log(playerName + " - Start the game!");
    }

    private void Update()
    {
        float moveInput = 0;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) 
                moveInput = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) 
                moveInput = 1f;
        }

        body.linearVelocity = new Vector2(moveInput * speed, body.linearVelocity.y);
    }
}