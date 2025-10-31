using UnityEngine;
using DG.Tweening;

public class CameraController : MonoBehaviour
{
    static public CameraController Instance;
    public Camera cam;
    
    void Awake()
    {
        Instance = this;
    }
    
    public void Shake(float strength, float duration)
    {
        cam.DOShakePosition(duration, strength);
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
