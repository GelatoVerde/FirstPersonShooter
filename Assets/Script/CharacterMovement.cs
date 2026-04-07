using UnityEngine;
using UnityEngine.UI; 

public class CharacterMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed;
    public float gravity = -9.8f;
    public float jumpHeight = 1.5f;
    
    [Header("Health & UI")]
    public float maxHealth = 100f; 
    public float currentHealth;
    public Image healthBar; 

    private CharacterController cc;
    private Vector3 velocity;
    private bool playerGrounded;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        
      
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

   
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        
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
           
            healthBar.fillAmount = currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("Il giocatore è morto!");
        
    }
   
private void OnTriggerEnter(Collider other)
{
    
    if (other.CompareTag("KillBox"))
    {
        Debug.Log("Il giocatore è caduto nella KillBox!");
        
       
        TakeDamage(maxHealth); 
    }
}
}