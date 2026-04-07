using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject impactPrefab;
    public GameObject enemyPref;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            Shoot();
    }

    void Shoot()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 100f))
        {
            Debug.Log("Hai colpito: " + hit.transform.name);
            
            // --- 1. GESTIONE DELL'IMPATTO (Decal/Particelle) ---
            Vector3 spawnPos = hit.point + (hit.normal * 0.01f);
            Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);
            
            // Crea l'impatto
            GameObject impact = Instantiate(impactPrefab, spawnPos, spawnRotation);
            
            // Incolla l'impatto al bersaglio mantenendo le proporzioni corrette
            impact.AddComponent<StickToTarget>().AttachTo(hit.transform);
            
            // Distrugge l'impatto dopo 5 secondi
            Destroy(impact, 5f);


            // --- 2. GESTIONE DEL DANNO AL NEMICO ---
            // Cerca lo script 'enemyController' sull'oggetto che abbiamo colpito
            enemyController enemy = hit.transform.GetComponent<enemyController>();
            
            // Se l'oggetto colpito ha quello script, significa che è un nemico: gli togliamo 25 di vita
            if (enemy != null)
            {
                enemy.TakeDamage(25);
            }
        }
    }
}