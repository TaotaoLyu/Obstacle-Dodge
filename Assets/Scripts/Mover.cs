using System;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float maxMoveSpeed=10f;
    [SerializeField] float acceleration=1f;
    [SerializeField] Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PrintInstruction();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float xValue=Input.GetAxis("Horizontal");
        float yValue=0f;
        float zValue=Input.GetAxis("Vertical");
        // transform.Translate(xValue, yValue, zValue);

        Vector3 targetVelocity=new Vector3(xValue, yValue, zValue)*maxMoveSpeed;

        // rb.linearVelocity=new Vector3(
        //     xValue,
        //     rb.linearVelocity.y,
        //     zValue
        // );
        rb.linearVelocity=Vector3.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            acceleration*Time.fixedDeltaTime
        );

    }

    void PrintInstruction()
    {
        Debug.Log("Welcome to the game!");
        Debug.Log("Move using arrows key or wasd");
        Debug.Log("Don't bump into objects!");
    }
}
