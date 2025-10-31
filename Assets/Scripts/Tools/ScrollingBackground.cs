using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float backgroundSpeed = 0.1f;
    float spriteSize;

    public SpriteRenderer backgroundSprite;

    Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    	// Récupère la première position du background
    	startPosition = transform.position;
    	
    	// Récupère la taille du sprite du branckground sur l'axe x
    	// En prend en compte l'échelle du gameObject pour le mutiplier par sa taille en x
    	spriteSize =  backgroundSprite.sprite.bounds.size.x * backgroundSprite.transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
         // La condition du if permet de stopper le scroll horizontale du background et du sol si le user Die()
    	if(GameManager.Instance.CurrentState != GameManager.GameState.GameOver) {
            // Calculer une novelle position pour le défilement du background (arrière plan)
            // Def Mathf.Repeat https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Mathf.Repeat.html
            float newPosition = Mathf.Repeat(Time.time * backgroundSpeed, spriteSize);
            // Le temps écoulé depuis le début du jeu (Time.time) multiplier par la backgroundSpeed et lorsque le résultat dépasse spriteSize le background revient au début créant une illusion de défilement continue
        
            // Maintenant on applique la nouvelle position du background
            transform.position = startPosition + Vector3.left * newPosition;
        }
    }
}
