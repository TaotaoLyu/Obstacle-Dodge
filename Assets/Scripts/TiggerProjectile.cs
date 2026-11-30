using UnityEngine;

public class TiggerProjectile : MonoBehaviour
{
    [SerializeField] GameObject projectiles;

    void Awake() 
    {
        projectiles.SetActive(false);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other) {
        if(other.tag=="Player")
        {
            projectiles.SetActive(true);
            Destroy(gameObject);
        }


    }
}
