using UnityEngine;

public class PipeTeleport : MonoBehaviour
{
    public Pipe pipe;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("PipeTeleport")) {
            pipe.UpdatePosition();
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
