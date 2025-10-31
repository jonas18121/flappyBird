using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Pour faire des petite animation scripter

public class UIController : MonoBehaviour
{
    static public UIController Instance;
    
    public CanvasGroup MainMenu;
    public CanvasGroup Gameplay;
    public CanvasGroup GameOverMenu;   
    
    public Text ScoreText;  
    
    public GameObject StartGameUI;
    
    public GameObject RestartGame;
    public GameObject GameOverPanel;
    public Text GameOverScoreText; 
    public Text GameOverHighScoreText; 
    
    
    void Awake()
    {
        Instance = this;
        
        GameManager.OnGameStarted += OnGameStarted;
        GameManager.OnGameEnded += OnGameEnded;
    }
    
    void OnDestroy()
    {
        GameManager.OnGameStarted -= OnGameStarted;
        GameManager.OnGameEnded -= OnGameEnded;
    }
    
    public void TriggerStartGame()
    {
        StartGameUI.SetActive(false);
        GameManager.Instance.StartGame();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainMenu.alpha = 1;
        Gameplay.alpha = 1;
        GameOverMenu.alpha = 0;
        
        GameOverMenu.gameObject.SetActive(false);
        Gameplay.gameObject.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        //ScoreText.gameObject.SetActive(true);
    }
    
    public void OnGameStarted()
    {
        // Cache le MainMenu
        MainMenu.DOFade(0, 0.2f).OnComplete(() => MainMenu.gameObject.SetActive(false));
        
        // Active Gameplay quand on joue
        Gameplay.gameObject.SetActive(true);
        // Affiche le score du joueur qui est entrain de jouer
        Gameplay.DOFade(1, 0.2f);
    }
    
    public void OnGameEnded()
    {
        // Cache le score du joueur qui est entrain de jouer
        Gameplay.DOFade(0, 0.2f).OnComplete(() => MainMenu.gameObject.SetActive(false));
        
        // Active le menu de GameOver
        GameOverMenu.gameObject.SetActive(true);
        
        // Modifie le texte du score et highscore (si besoin) pour le GameOver
        GameOverScoreText.text = ScoreManager.Instance.score.ToString();
        GameOverHighScoreText.text = ScoreManager.Instance.highScore.ToString();
        
        // Animation pour afficher le GameOver
        GameOverPanel.transform.localScale = Vector3.zero;
        RestartGame.transform.localScale = Vector3.zero;
        GameOverMenu
            .DOFade(1, 0.4f)
            .SetDelay(0.5f)
            .OnComplete(() => GameOverPanel.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack)
            	.OnComplete(() => RestartGame.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack))
            )
        ;
    }
    
    public void UpdateScore(int score)
    {
        ScoreText.text = score.ToString();
        
        // Effet de punch à la modification du score
        ScoreText.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f);
        
    }
}
