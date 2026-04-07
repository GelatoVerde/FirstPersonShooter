using UnityEngine;
using UnityEngine.AI;

public class enemyController : MonoBehaviour
{
    [Header("Movimento e Bersaglio")]
    public Transform Player;
    public float Speed = 5f;
    public float fleeDistance = 10f;
    
    [Header("Attacco Corpo a Corpo")]
    public float attackRange = 2.5f;  // Se il giocatore è più vicino di 2.5, prende danno!
    public float attackCooldown = 1f; // Tempo tra un colpo e l'altro
    private float nextAttackTime = 0f;
    
    [Header("Salute e Rigenerazione")]
    public int maxHealth = 100;
    private int currentHealth;
    public int regenAmount = 2;       
    public float regenInterval = 1f;  
    private float regenTimer = 0f;


    private NavMeshAgent agent;
    private CharacterMovement playerScript; // Salviamo il riferimento al giocatore qui

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = Speed;
        currentHealth = maxHealth; 
        
        // Cerchiamo lo script del giocatore subito all'avvio per comodità
        if (Player != null)
        {
            playerScript = Player.GetComponent<CharacterMovement>();
        }
    }

    void Update()
    {
        if (Player == null) return;

        // Calcoliamo la distanza esatta tra il nemico e il giocatore
        float distanceToPlayer = Vector3.Distance(transform.position, Player.position);

        // --- 1. ATTACCO INFALLIBILE BASATO SULLA DISTANZA ---
        if (distanceToPlayer <= attackRange)
        {
            // Controlliamo che sia passato 1 secondo dall'ultimo attacco
            if (Time.time >= nextAttackTime)
            {
                if (playerScript != null)
                {
                    playerScript.TakeDamage(25f);
                    nextAttackTime = Time.time + attackCooldown; 
                }
            }
        }

        // --- 2. RIGENERAZIONE DELLA VITA ---
        if (currentHealth < maxHealth && currentHealth > 0)
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= regenInterval)
            {
                currentHealth += regenAmount; 
                if (currentHealth > maxHealth) currentHealth = maxHealth;
                regenTimer = 0f; 
            }
        }

        // --- 3. COMPORTAMENTO ---
        if (currentHealth > 50)
        {
            Approach();
        }
        else
        {
            Flee();
        }
    }

    void Approach()
    {
        agent.SetDestination(Player.position);
    }

    void Flee()
    {
        Vector3 dirToPlayer = transform.position - Player.position;
        Vector3 newPos = transform.position + dirToPlayer.normalized * fleeDistance;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(newPos, out hit, 5f, NavMesh.AllAreas)) 
        {
            agent.SetDestination(hit.position);
        }
    }

    // --- 4. SUBIRE DANNO DAI PROIETTILI ---
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(gameObject.name + " colpito! Vita rimasta: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " è morto!");
        Destroy(gameObject); 
    }
}