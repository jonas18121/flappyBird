using UnityEngine;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 200;
    public float rotationSpeed = 3;
    
    public Rigidbody2D rigidbody;
    public Animator animator;
    
    bool isReady, isDead;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // S'abonner à la création de l'objet 
        GameManager.OnGameStarted += OnGameStarted;
        
        // Kinematic pour que l'oiseaux soit flottant, avant d'être soumis à la gravity configurer dans unity
        rigidbody.bodyType = RigidbodyType2D.Kinematic;
    }
    
    // Se désabonner de l'objet à sa destruction
    void OnDestroy()
    {
        GameManager.OnGameStarted -= OnGameStarted;
    }

    void OnGameStarted()
    {
        rigidbody.bodyType = RigidbodyType2D.Dynamic;
        isReady = true;
        rigidbody.linearVelocity = Vector2.zero;
        
        rigidbody.AddForce(Vector2.up * jumpForce);
    }
    
    void Update()
    {
        if(isReady && !isDead) {
        
            float angle;
            float rotSpeed = rotationSpeed;
            
            // Lorsque l'oiseau monte ou tombe, il va se pencher
            if(rigidbody.linearVelocity.y < -2) {
                angle = Mathf.Lerp(-90, 90, rigidbody.linearVelocity.y);
            }
            else {
                angle = 20;
                rotSpeed += 3;
            }
            
            // Stocker les info sur les rotations dans Unity pour qu'il s'en sert
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            
            // Permet d'animer le movement de rotation
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * rotSpeed);
            
            if(Input.GetMouseButtonDown(0)) {
                rigidbody.linearVelocity = Vector2.zero;
                rigidbody.AddForce(Vector2.up * jumpForce);
            }
            
            // Si l'oiseau dépasse la hauteur du plafont, on appèle la fonction Die()
            // 6 = Hauteur du plafont
            if(transform.position.y > 6) {
                Die();
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D other)
    {
        Die();
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Pipe")) {
            ScoreManager.Instance.AddScore();
        }
    }
    
    void Die()
    {
        if(isDead) {
           return;
        }
        else {
            isDead = true;
            animator.speed = 0;
            transform.DORotate(new Vector3(0, 0, -90), 0.5f);
            GameManager.Instance.GameOver();
        }
    }
}
