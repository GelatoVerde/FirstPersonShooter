using UnityEngine;
using UnityEngine.SceneManagement; // Fondamentale per gestire il caricamento dei livelli

public class UIManager : MonoBehaviour
{
    // Questa funzione verrà chiamata dal bottone "Retry"
    public void RetryGame()
    {
        // 1. Ripristiniamo il tempo normale, altrimenti il gioco ricaricato rimarrà bloccato in pausa!
        Time.timeScale = 1f;
        
        // 2. Ricarica la scena attualmente attiva (indipendentemente da come si chiama)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Questa funzione verrà chiamata dal bottone "Quit"
    public void QuitGame()
    {
        Debug.Log("Sto uscendo dal gioco...");
        
        // Chiude l'applicazione
        Application.Quit();
    }
}