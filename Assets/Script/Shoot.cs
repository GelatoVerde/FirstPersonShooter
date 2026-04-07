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
            
            Vector3 spawnPos = hit.point + (hit.normal * 0.01f);
            Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);
            
            GameObject impact = Instantiate(impactPrefab, spawnPos, spawnRotation);
            
            impact.AddComponent<StickToTarget>().AttachTo(hit.transform);
            
            Destroy(impact, 5f);


            enemyController enemy = hit.transform.GetComponent<enemyController>();
            
            if (enemy != null)
            {
                enemy.TakeDamage(25);
            }
        }
    }
}