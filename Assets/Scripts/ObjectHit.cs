using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    [SerializeField] Scorer scorer;
    [SerializeField] MeshRenderer meshRenderer;

    bool hasBeenHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hasBeenHit=false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player"&& hasBeenHit==false)
        {
            hasBeenHit=true;
            meshRenderer.material.color=Color.black;
            gameObject.tag="Hit";
            scorer.RegisterHit();
        }
        // Debug.Log("Something hit me!");
    }
}
