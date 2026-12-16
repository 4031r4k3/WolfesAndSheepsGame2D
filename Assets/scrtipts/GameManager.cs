using JetBrains.Annotations;
using TMPro;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // поля
    public static GameManager Instance;

    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject playButton;
    [SerializeField] GameObject restartButton;
    [SerializeField] GameObject pauseButton;
    [SerializeField] TMP_Text recordText;

    [SerializeField] public GameObject tutorial;
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text score;
    [SerializeField] TMP_Text finalScore;

    [SerializeField] SurfaceEffector2D surfaceEffector;

    [SerializeField] private float _startSpeed = 4f;
    [SerializeField] private float _growthPerSecond = 3f;
    [SerializeField] private float _maxSpeed = 30f;
    private float _elapsedTime;
    public float CurrentSpeed { get; private set; }
    
    public static int points = 0;
    public int lives = 3;
    public static int Record = 0;

    public bool gameIsOn = true;


    // Unity
    private void Awake()
    {
        Instance = this;

    }
    private void Update()
    {
        _elapsedTime += Time.deltaTime;
        float speed = _startSpeed + _growthPerSecond * _elapsedTime;
        CurrentSpeed = Mathf.Min(speed, _maxSpeed);
        surfaceEffector.speed = CurrentSpeed;
    }



    // кнопки
    public void Pause()
    {
        gameIsOn = false;
        Time.timeScale = 0f;
        playButton.SetActive(true);
        pausePanel.SetActive(true);
        restartButton.SetActive(true);
        pauseButton.SetActive(false);
    }
    public void Play()
    {
        gameIsOn = true;
        Time.timeScale = 1f;
        pauseButton.SetActive(true);
        pausePanel.SetActive(false);
        playButton.SetActive(false);
        restartButton.SetActive(false);
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Play();
        points = 0;
        lives = 3;
        UpdateScore();
    }


    // используются в других классах
    public void UpdateScore()
    {
        score.text = "Очки: " + points.ToString();
        livesText.text = "Осталось жизней: " + lives.ToString();
    }
    public void GameOver()
    {
        gameIsOn = false;
        Time.timeScale = 0f;
        pauseButton.SetActive(false);
        gameOverPanel.SetActive(true);
        finalScore.text = "Твой результат: " + points.ToString() + " очков.";
        int pointGameOver = points;
        Record = Mathf.Max(Record, pointGameOver);
        Debug.Log("Рекорд: " + Record);
        recordText.text = "Твой рекорд: " + Record + " очков."; 
    }
}