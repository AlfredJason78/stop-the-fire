using UnityEngine;

// MEMBER B - Player movement (on the Player)
// BASIC VERSION (walking only) so the levels can be tested before Member B adds the water.
// A/D or arrows: walk. Member B replaces this file with the full version (aiming + spraying).
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    float horizontalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // can't move when the game is over, paused, or the shop is open
        if (!GameState.CanPlay())
        {
            horizontalInput = 0;
            return;
        }

        // A/D or arrow keys: walk and face that way
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput < 0) spriteRenderer.flipX = true;
        if (horizontalInput > 0) spriteRenderer.flipX = false;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        // stop the player from walking off the screen
        float screenEdge = Camera.main.orthographicSize * Camera.main.aspect - 0.5f;
        Vector2 position = rb.position;
        position.x = Mathf.Clamp(position.x, -screenEdge, screenEdge);
        rb.position = position;
    }
}
