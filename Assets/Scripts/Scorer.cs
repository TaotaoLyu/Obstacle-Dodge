using UnityEngine;

public class Scorer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    int hits=0;
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"You've bumped into things in these times: {++hits}");
    }
}
