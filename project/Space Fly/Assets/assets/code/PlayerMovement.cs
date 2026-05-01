using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    private float speed = 5f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public float getSpeed()
    {
        return speed;
    }

    public void setSpeed(float speed) 
    {
        this.speed = speed;
    }

    private void FixedUpdate()
    {
        float move = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
    }
}
