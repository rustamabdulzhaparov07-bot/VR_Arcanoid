using UnityEditor.Rendering;
using UnityEngine;

public class Brick : MonoBehaviour
{
    public int Health_Points = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter (Collision collision)
    {
        Health_Points--;
        if (Health_Points == 0) GameObject.Destroy(gameObject);
    }
}
