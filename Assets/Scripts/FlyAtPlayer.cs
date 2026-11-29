using System;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float flyTime=0f;

    [SerializeField] float minLinearSpeed = 0.6f;
    [SerializeField] float minAngularSpeed = 1.5f;
    [SerializeField] float destroyDelay = 0.5f;
    [SerializeField] float maxDelay=1f;
    private float stoppedTime = 0f;
    MeshRenderer meshRenderer;
    Rigidbody rigidbody;
    SphereCollider sphereCollider;
    bool isBeenLanuch=false;
    void Awake() 
    {
        meshRenderer=GetComponent<MeshRenderer>();
        rigidbody=GetComponent<Rigidbody>();
        sphereCollider=GetComponent<SphereCollider>();
        meshRenderer.enabled=false;
        rigidbody.useGravity=false;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Lanuch();
        StartCoroutine(DelayedLanuch());

    }

    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator DelayedLanuch()
    {
        yield return new WaitForSeconds(UnityEngine.Random.Range(0f, maxDelay));
        Lanuch();
    }
    void FixedUpdate()
    {
        // float linearSpeed = rigidbody.linearVelocity.magnitude;
        // float angularSpeed = rigidbody.angularVelocity.magnitude;

        // Debug.Log($"linearSpeed: {linearSpeed:F4} m/s, angularSpeed: {angularSpeed:F4} rad/s");
        if(rigidbody.position.y<-10)
        {
            Destroy(gameObject);
            return;
        }
        if (rigidbody.linearVelocity.sqrMagnitude < minLinearSpeed * minLinearSpeed &&
            rigidbody.angularVelocity.sqrMagnitude < minAngularSpeed * minAngularSpeed&&
            isBeenLanuch)
        {
            stoppedTime += Time.fixedDeltaTime;

            if (stoppedTime >= destroyDelay)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            stoppedTime = 0f;
        }
    }

    private void OnCollisionEnter(Collision other) {
        stoppedTime=0;
    }

    void Lanuch()
    {
        isBeenLanuch=true;
        float g=-Physics.gravity.y;
        Vector3 scale=transform.lossyScale;

        float radius=sphereCollider.radius*Mathf.Max(
            Mathf.Abs(scale.x),
            Mathf.Abs(scale.y),
            Mathf.Abs(scale.z)
        );

        Vector3 pos=rigidbody.position;
        float targetY=radius;
        float t=flyTime;

        if(t<0)
        {
            Debug.LogError("negative flytime");
            return;
        }
        else if(t==0)
        {
            Debug.Log("Since the flytime is zero, we calculate the flytime using current hight");
            float h=pos.y-targetY;
            if(h<0)
            {
                Debug.LogError("The hight of ball is too low");
                return;
            }
            t=Mathf.Sqrt(2f*h/g);
        }
        else
        {
            float h=0.5f*g*t*t;
            pos.y=targetY+h;
            rigidbody.position=pos;
        }
        meshRenderer.enabled=true;
        rigidbody.useGravity=true;
        Vector3 displacement=playerTransform.position-pos;
        displacement.y=0;

        rigidbody.linearVelocity=displacement/t;
        
    }
}
