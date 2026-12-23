using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
 
// CoinPickup: a coin that Evren collects by touching it. It plays a sound and
// disappears. Needs a Collider 2D with Is Trigger on the same GameObject, which
// sits on the Interactables layer: it meets only the Player layer.
public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;   // SFX: sound effect
    [SerializeField] float sfxVolume = 0.5f;    // 0 is silent, 1 is full volume
 
    bool wasCollected;   // true once Evren has the coin: it counts only once
    static readonly HashSet<string> collectedCoins = new HashSet<string>();
    string coinKey;

    void Start()
    {
        coinKey = $"{SceneManager.GetActiveScene().name}_{gameObject.name}_{transform.position.x:F1}_{transform.position.y:F1}";

        // Bu coin daha önce toplandıysa sahne yeniden yüklendiğinde tekrar çıkmasın
        if (collectedCoins.Contains(coinKey))
        {
            Destroy(gameObject);
        }
    }
 
    // Unity sends this message when another collider enters this trigger.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // only Evren collects coins
     
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null || !player.IsAlive) return;
     
        if (wasCollected) return;   // his second collider: the coin is taken already
 
        wasCollected = true;
        collectedCoins.Add(coinKey);

        GameSession session = FindAnyObjectByType<GameSession>();
        if (session != null) session.AddCoin(1);
 
        // A sound that outlives the coin. It is played where the camera is, so
        // that it is equally loud wherever the coin was.
        AudioSource.PlayClipAtPoint(coinPickupSFX, Camera.main.transform.position,
                                    sfxVolume);
 
        Destroy(gameObject);   // the coin goes, not Evren
    }

    public static void ResetMemory()
    {
        collectedCoins.Clear();
    }
}
