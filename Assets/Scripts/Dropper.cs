using UnityEngine;

public class Dropper : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float timeToWait=3f;
    [SerializeField] MeshRenderer meshRenderer;

    [SerializeField] Rigidbody rigidbody;


    void Start()
    {
        // meshRenderer=GetComponent<MeshRenderer>();
        meshRenderer.enabled=false;
        rigidbody.useGravity=false;
    }

    // Update is called once per frame
    void Update()
    {
        if( Time.time > timeToWait )
        {
            meshRenderer.enabled=true;
            rigidbody.useGravity=true;
        }
        // Debug.Log($"Now time {Time.time}");
    }
}
