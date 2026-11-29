using UnityEngine;

public class Spinner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float xRotationSpeed=0;
    [SerializeField] float yRotationSpeed=100f;
    [SerializeField] float zRotationSpeed=0;

    Rigidbody rigidbody;
    void Start()
    {
        rigidbody=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // transform.Rotate(xRotationSpeed*Time.deltaTime, yRotationSpeed*Time.deltaTime, zRotationSpeed*Time.deltaTime);
        Quaternion new_rotation=Quaternion.Euler(
            xRotationSpeed*Time.fixedDeltaTime, 
            yRotationSpeed*Time.fixedDeltaTime, 
            zRotationSpeed*Time.fixedDeltaTime
        );
        rigidbody.MoveRotation(rigidbody.rotation*new_rotation);
        
    }
}
