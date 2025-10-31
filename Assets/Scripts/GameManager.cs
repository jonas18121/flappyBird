using UnityEngine;
using UnityEngine.SceneManagement; // pour utiliser SceneManager
using System; // pour utiliser les events

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    static public event Action OnGameStarted;
    static public event Action OnGameEnded;
    
    public enum GameState {
    	MainMenu,
    	InGame,
    	GameOver
    }
    
    public float speedPipes;
    public float distanceBetweenPipes;
    public float numberPipes;
    
    public Pipe pipePrefab;
    
    public GameState CurrentState;
    
    public Transform pipeSpawnPoint;
    
    void Awake()
    {
        Instance = this;
        
        // Pour dire que le jeu doit être a 60 FPS
        Application.targetFrameRate = 60;
    }
    
    void Start()
    {
        CurrentState = GameState.MainMenu;
        
        for(int i = 0; i < numberPipes; i++)
        {
            Pipe pipe = Instantiate(pipePrefab, pipeSpawnPoint.position + new Vector3(i * distanceBetweenPipes, 0, 0), Quaternion.identity);
        }
    }

    public void StartGame()
    {
        CurrentState = GameState.InGame;
        OnGameStarted?.Invoke(); // Le ? , c'est pour vérifier s'il y a des éléments qui sont abonnées à cette évènement
    }

    public void GameOver()
    {
        CurrentState = GameState.GameOver;
        CameraController.Instance.Shake(0.3f, 0.25f);
        OnGameEnded?.Invoke(); // Pareil pour le ?
    }
    
    public void RestartGame()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(0);
        
        Debug.Log(asyncLoad.isDone);
    }
}
