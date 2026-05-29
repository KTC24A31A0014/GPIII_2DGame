using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("スコア設定")]
    [SerializeField] private float scoreMaltiplier = 10f;

    [Header("スピード設定")]
    [SerializeField] private float initialSpeed = 5f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float speedIncreaseRate = 0.002f;

    [Header("参照")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private ObstacleSpawner obstacleSpawner;
    [SerializeField] private GroundScroller groundscroller;

    public enum PlayerState { Idle, Playeing, Dead }
    public PlayerState State { get; private set; } = PlayerState.Idle;

    public float CurrentSpeed { get; private set; }
    public int Score { get; private set; }
    public int HiScore { get; private set; }

    private float _score;
    private const string HiScoreKey = "HiScore";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        HiScore = PlayerPrefs.GetInt(HiScoreKey, 0);
        CurrentSpeed = initialSpeed;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetState(PlayerState.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        if (State == PlayerState.Idle)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetMouseButton(0))
            {
                StartGame();
                return;
            }
        }
        
        if (State == PlayerState.Dead)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetMouseButton(0))
            {
                RestartGame();
                return;
            }
        }

        // --Playing --
        // スコア更新
        _score += Time.deltaTime * scoreMaltiplier;
        Score = Mathf.FloorToInt(_score);

        CurrentSpeed = Mathf.Min(maxSpeed, CurrentSpeed + speedIncreaseRate);

        if (Score % 100 == 0 && Score > 0 && _score - Time.deltaTime * scoreMaltiplier < Score)
        {
            uiManager?.FlashScore();
        }

        uiManager?.UpdateScore(Score, HiScore);
        groundscroller?.SetSpeed(CurrentSpeed);
    }

    private void StartGame()
    {
        Score = 0;
        _score = 0f;
        CurrentSpeed = initialSpeed;

        playerController?.Reset();
        obstacleSpawner?.StartSpawning();
        groundscroller?.SetSpeed(CurrentSpeed);

        SetState(PlayerState.Playing);
    }

    public void Died()
    {
        if (Score > HiScore)
        {
            HiScore = Score;
            PlayerPrefs.SetInt(HiScoreKey, HiScore);
            PlayerPrefs.Save();
        }

        obstacleSpawner?.StopSpawning();
        groundscroller?.SetSpeed(0f);

        SetState(PlayerState.Dead);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetState(AndroidGameState newState)
    {
        State = newState;
        uiManager?.OnStateChanged(newState);
    }
}
