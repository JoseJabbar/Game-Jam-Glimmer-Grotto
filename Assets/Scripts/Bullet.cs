using UnityEngine;
 
// Bullet: a star that Evren fires. It flies straight ahead, the way Evren faced
// when he fired, at a steady speed.
public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;   // units per second
 
    Rigidbody2D body;   // moves the star; no gravity acts on it
    float xSpeed;       // the star's velocity along x: + right, - left
 
    void Start()
    {
        body = GetComponent<Rigidbody2D>();   // look it up once and keep it
 
        // The scene holds one PlayerMovement, Evren's. Searching the scene is
        // slow, so the star does it once, as it appears, and never in Update.
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
 
        // Evren's scale x is 1 while he faces right and -1 while he faces left.
        xSpeed = player.transform.localScale.x * bulletSpeed;
    }
 
    void Update()
    {
        // Straight ahead at a steady speed, never up or down.
        body.linearVelocity = new Vector2(xSpeed, 0f);
    }

    // Unity sends this message when this collider starts touching another one.
    // The Bullet layer meets only Ground and Enemy: this is a wall or an enemy.
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyMovement enemy = collision.gameObject.GetComponent<EnemyMovement>();
            if (enemy != null)
            {
                enemy.DropCoin();
            }
         
            Destroy(collision.gameObject);   // the enemy is gone,
            Destroy(gameObject);             // and so is the star
            return;
        }
 
        Destroy(gameObject, 0.4f);   // a wall: stick in it for a second, then go
    }
}
