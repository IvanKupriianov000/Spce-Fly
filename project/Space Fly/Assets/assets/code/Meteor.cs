using UnityEngine;

public class Meteor : MonoBehaviour
{
    private float speed = 5f;
    private Rigidbody2D rb;
    private LevelManager lm;

    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lm = FindAnyObjectByType<LevelManager>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {  
        if(other.CompareTag("Player"))
        {
            lm.state = LevelState.LOSED;
        }
    }

    private void Update()
    {
        transform.Rotate(0, 0, -300f * Time.deltaTime);
    }
    private void FixedUpdate()
    {
        
        rb.MovePosition(rb.position + new Vector2(0, -1) * Time.fixedDeltaTime * (speed + (lm.getScore() / 4)));
        
        
        
        if(transform.position.y < -6)
        {
            Destroy(gameObject);
            lm.addScore(); 
        }
    }
}
