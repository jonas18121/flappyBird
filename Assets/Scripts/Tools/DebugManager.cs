using UnityEngine;

public class DebugManager : MonoBehaviour
{
    // Pour cliquer sur une touche de clavier pour démarrer le jeu
    public KeyCode StartGameInput; 
    
    // Pour cliquer sur une touche  de clavier  pour reset le jeu
    public KeyCode ResetInput;

// Si on est dans l'éditeur unity ce code va fonctionner
    void Update()
    {
        if(Input.GetKeyDown(StartGameInput)) {
            Debug.Log("In StartGame");
            GameManager.Instance.StartGame();   
        }
        
        if(Input.GetKeyDown(ResetInput)) {
            Debug.Log("In RestartGame");
            GameManager.Instance.RestartGame();
        }
    }

    // https://www.reddit.com/r/Unity3D/comments/ovqae8/how_do_i_fix_you_are_trying_to_read_input_using/
}
