using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Riferimenti")]
    public CharacterMovement player;
    public GameObject victoryCanvas;
    public GameObject defeatCanvas;

    // Questa variabile impedisce al GameManager di richiamare Vittoria/Sconfitta all'infinito
    private bool isGameOver = false;

    void Start()
    {
        // Assicuriamoci che i Canvas siano disattivati all'inizio della partita
        if (victoryCanvas != null) victoryCanvas.SetActive(false);
        if (defeatCanvas != null) defeatCanvas.SetActive(false);
        
        // Assicuriamoci che il tempo scorra normalmente
        Time.timeScale = 1f; 

        // All'inizio della partita blocchiamo il cursore al centro e lo nascondiamo
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Se il gioco è già finito (vittoria o sconfitta), ignoriamo il resto del codice
        if (isGameOver) return;

        // --- 1. CONTROLLO SCONFITTA ---
        if (player == null || player.currentHealth <= 0)
        {
            Defeat();
            return; 
        }

        // --- 2. CONTROLLO VITTORIA ---
        enemyController[] enemies = FindObjectsOfType<enemyController>();
        
        if (enemies.Length == 0)
        {
            Victory();
        }
    }

    void Victory()
    {
        isGameOver = true;
        Debug.Log("Hai Vinto!");
        
        if (victoryCanvas != null) 
            victoryCanvas.SetActive(true);

        // Ferma il gioco
        Time.timeScale = 0f; 

        // Sblocca il mouse per interagire con la UI
        UnlockCursor();
    }

    void Defeat()
    {
        isGameOver = true;
        Debug.Log("Hai Perso!");
        
        if (defeatCanvas != null) 
            defeatCanvas.SetActive(true);

        // Ferma il gioco
        Time.timeScale = 0f; 

        // Sblocca il mouse per interagire con la UI
        UnlockCursor();
    }

    // Funzione creata per non dover ripetere lo stesso codice due volte
    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None; // Libera il cursore
        Cursor.visible = true;                  // Rende il cursore visibile
    }
}