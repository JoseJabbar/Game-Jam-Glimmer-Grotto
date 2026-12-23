using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShortcutUnlock : MonoBehaviour
{
    [SerializeField] GameObject shortcutWall;   // Kırmızıyla işaretli açılacak duvar
    [SerializeField] string shortcutId = "Level5_Shortcut";

    static readonly HashSet<string> unlockedShortcuts = new HashSet<string>();

    string MemoryKey => $"{SceneManager.GetActiveScene().name}_{shortcutId}";

    void Start()
    {
        // Daha önce açıldıysa ölünce / sahne yeniden yüklenince açık kalsın
        if (unlockedShortcuts.Contains(MemoryKey) && shortcutWall != null)
        {
            shortcutWall.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (unlockedShortcuts.Add(MemoryKey) && shortcutWall != null)
        {
            shortcutWall.SetActive(false);
        }
    }

    public static void ResetMemory()
    {
        unlockedShortcuts.Clear();
    }
}
