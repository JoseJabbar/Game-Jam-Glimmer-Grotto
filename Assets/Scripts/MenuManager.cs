using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string firstLevelSceneName = "Level1";   // İlk levelinin sahne adı

    // MainMenu'daki "Play" ve GameOver'daki "Play Again" butonuna bağla
    public void StartGame()
    {
        EnemyMovement.ResetMemory();
        CoinPickup.ResetMemory();
        // ShortcutUnlock.cs kullanıyorsan başındaki // işaretini kaldır:
        // ShortcutUnlock.ResetMemory();

        SceneManager.LoadScene(firstLevelSceneName);
    }

    // Her iki sahnedeki "Exit" butonuna bağla
    public void QuitGame()
    {
        Debug.Log("Oyundan çıkıldı.");   // Unity Editor içinde test ederken görmek için
        Application.Quit();              // Build alınmış oyunda pencereyi kapatır
    }
}
