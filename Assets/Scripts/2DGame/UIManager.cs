using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("スコア")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("パネル")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("フラッシュ")]
    [SerializeField] private float flashDuration = 0.5f;

    // --API-- //
    public void UpdateScore(int score, int hiScore)
    {
        if (scoreText) scoreText.text = score.ToString("D5");
        if (highScoreText) highScoreText.text = "HI " + hiScore.ToString("D5");
    }

    public void FlashScore()
    {
        if (scoreText) StartCoroutine(FlashCoroutine());
    }

    public void OnStateChanged(GameManager.PlayerState state)
    {
        switch (state)
        {
            case GameManager.PlayerState.Idle:
                startPanel?.SetActive(true);
                gameOverPanel?.SetActive(false);
                break;

            case GameManager.PlayerState.Playeing:
                startPanel?.SetActive(false);
                gameOverPanel?.SetActive(false);
                break;

            case GameManager.PlayerState.Dead:
                startPanel?.SetActive(false);
                gameOverPanel?.SetActive(true);
                break;
        }
    }
    
    private IEnumerator FlashCoroutine()
    {
        float elapsed = 0f;
        bool visible = true;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            visible = Mathf.FloorToInt(elapsed / 0.08f) % 2 == 0; // 0.08秒ごとに点滅
            if (scoreText) scoreText.enabled = visible;
            yield return null;
        }
        if (scoreText) scoreText.enabled = true;
    }
}
