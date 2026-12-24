using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
 
// EnemyMovement: walks an enemy along its platform and turns it around where the
// ground ends. Needs a trigger Box Collider 2D, the edge sensor, that reaches
// from the enemy's front edge down into the ground.
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;   // units per second: + right, - left
    [SerializeField] GameObject coinPrefab;   // Gloop ölünce düşecek Coin prefab'ı
    static readonly Dictionary<string, Vector2> defeatedEnemies = new Dictionary<string, Vector2>();
    string enemyKey;
    [SerializeField] AudioClip deathSFX;
    [SerializeField] float deathSfxVolume = 0.5f;
    Rigidbody2D body;   // a Kinematic body: it moves only when we tell it to
 
    void Start()
    {
        enemyKey = $"{SceneManager.GetActiveScene().name}_{gameObject.name}_{transform.position.x:F1}_{transform.position.y:F1}";

        if (defeatedEnemies.TryGetValue(enemyKey, out Vector2 dropPos))
        {
            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, dropPos, Quaternion.identity);
            }
            Destroy(gameObject);
            return;
        }

        body = GetComponent<Rigidbody2D>();   // look it up once and keep it
        FlipFacing();   // face the way we start walking
    }
 
    void Update()
    {
        // The whole movement: sideways at moveSpeed, never up or down.
        body.linearVelocity = new Vector2(moveSpeed, 0f);
    }
    // Unity sends this message when a trigger contact of this GameObject ends.
    // The Enemy layer only meets Ground, Player and Enemy (Part 4.3), so this is
    // nearly always the edge sensor leaving the ground (or Evren leaving the
    // sensor). Either way: turn around.
    void OnTriggerExit2D(Collider2D other)
    {
        moveSpeed = -moveSpeed;   
        FlipFacing();
    }
    void FlipFacing()
    {
        // The sprite faces right at scale x = 1; -1 mirrors it, edge sensor and all.
        transform.localScale = new Vector3(Mathf.Sign(moveSpeed), 1f, 1f);
    }

    public void DropCoin()
    {
        defeatedEnemies[enemyKey] = transform.position;

        if (deathSFX != null)
        {
            AudioSource.PlayClipAtPoint(deathSFX, Camera.main.transform.position, deathSfxVolume);
        }


        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
    }

    public static void ResetMemory()
    {
        defeatedEnemies.Clear();
    }

}
