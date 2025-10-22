using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public int playerID = 1; // 1 = WASD, 2 = Arrows
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private float originalMoveSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalMoveSpeed = moveSpeed;
    }

    void Update()
    {
        float moveInput = 0f;

        if (playerID == 1)
        {
            // ✅ Player 1 用 WASD
            if (Input.GetKey(KeyCode.A))
                moveInput = -1;
            if (Input.GetKey(KeyCode.D))
                moveInput = 1;

            if (Input.GetKeyDown(KeyCode.W) && isGrounded)
                Jump();
        }
        else if (playerID == 2)
        {
            // ✅ Player 2 用 方向键
            if (Input.GetKey(KeyCode.LeftArrow))
                moveInput = -1;
            if (Input.GetKey(KeyCode.RightArrow))
                moveInput = 1;

            if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
                Jump();
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        isGrounded = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 检查是否是脚着地
        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    public void ChangeSpeed(float newSpeed, float duration)
    {
        StartCoroutine(SpeedChangeCoroutine(newSpeed, duration));
    }

    private IEnumerator SpeedChangeCoroutine(float newSpeed, float duration)
    {
        Debug.Log(name + " speed changed to " + newSpeed + " for " + duration + " seconds.");
        moveSpeed = newSpeed;
        yield return new WaitForSeconds(duration);
        moveSpeed = originalMoveSpeed;
        Debug.Log(name + " speed restored to " + originalMoveSpeed);
    }
}