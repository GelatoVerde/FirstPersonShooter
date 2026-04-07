using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Riferimenti")]
    public CharacterMovement player;
    public GameObject victoryCanvas;
    public GameObject defeatCanvas;

    private bool isGameOver = false;

    void Start()
    {
        if (victoryCanvas != null) victoryCanvas.SetActive(false);
        if (defeatCanvas != null) defeatCanvas.SetActive(false);
        
        Time.timeScale = 1f; 

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (isGameOver) return;

        if (player == null || player.currentHealth <= 0)
        {
            Defeat();
            return; 
        }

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

        Time.timeScale = 0f; 

        UnlockCursor();
    }

    void Defeat()
    {
        isGameOver = true;
        Debug.Log("Hai Perso!");
        
        if (defeatCanvas != null) 
            defeatCanvas.SetActive(true);

        Time.timeScale = 0f; 

        UnlockCursor();
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;                  
    }
}