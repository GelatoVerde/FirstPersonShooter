using UnityEngine;
using UnityEngine.UI; // Fondamentale per usare la UI!

public class CharacterMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed;
    public float gravity = -9.8f;
    public float jumpHeight = 1.5f;
    
    [Header("Health & UI")]
    public float maxHealth = 100f; // Usiamo float per calcolare la percentuale della barra
    public float currentHealth;
    public Image healthBar; // L'immagine UI che si riempirà/svuoterà

    private CharacterController cc;
    private Vector3 velocity;
    private bool playerGrounded;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        
        // Inizializza la vita al massimo all'avvio
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void Update()
    {
        playerGrounded = cc.isGrounded;
        if (playerGrounded && velocity.y < 0)
            velocity.y = -2f;
            
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        
        if (Input.GetButtonDown("Jump") && playerGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
        
        velocity.y += gravity * Time.deltaTime;
        cc.Move((move * speed + velocity) * Time.deltaTime);
    }

    // Funzione chiamata dai nemici quando toccano il player
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        // Impedisce alla vita di andare sotto lo zero
        if (currentHealth < 0) currentHealth = 0; 
        
        UpdateHealthUI();
        Debug.Log("Giocatore colpito! Vita attuale: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            // Il fillAmount richiede un valore tra 0 e 1. (es. 50/100 = 0.5)
            healthBar.fillAmount = currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("Il giocatore è morto!");
        // Qui puoi inserire la logica di Game Over (es. ricaricare la scena)
        // UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    // Aggiungi questo codice dentro lo script CharacterMovement
private void OnTriggerEnter(Collider other)
{
    // Controlla se l'oggetto toccato ha il tag "KillBox"
    if (other.CompareTag("KillBox"))
    {
        Debug.Log("Il giocatore è caduto nella KillBox!");
        
        // Applichiamo un danno pari alla vita massima per ucciderlo istantaneamente
        TakeDamage(maxHealth); 
    }
}
}