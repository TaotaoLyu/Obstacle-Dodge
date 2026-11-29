using UnityEngine;

public class Scorer : MonoBehaviour
{
    int hits=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hits=0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // void OnCollisionEnter(Collision collision)
    // {
    //     if(collision.gameObject.tag != "Hit")
    //         Debug.Log($"You've bumped into things in these times: {++hits}");
    // }

    public void RegisterHit()
    {
        Debug.Log($"You've bumped into things in these times: {++hits}");
    }
}
