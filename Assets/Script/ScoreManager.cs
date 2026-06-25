using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int score = 0;
    public TMP_Text scoreText;
    public TMP_Text scoreText1;
    public TMP_Text finalScore;
    public TMP_Text bestScore;
    public TMP_Text bestScore1;
    public int currentBestScore;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
       
    }
    private void Start()
    {
        bestScore.text = "Best Score : " + PlayerPrefs.GetInt("BestScore", 0);
        bestScore1.text = "Best Score : " + PlayerPrefs.GetInt("BestScore", 0);
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            PlayerPrefs.DeleteAll();
        }
    }
    public void BestScore()
    {
        currentBestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (score > currentBestScore)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();

            Debug.Log("Current Score: " + score);
            Debug.Log("Best Score (Saved): " + PlayerPrefs.GetInt("BestScore", 0));

            UpdateScoreUI();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }
    private void UpdateScoreUI()
    {
        scoreText.text = score.ToString();
        scoreText1.text = "Current Score : " + score;
        finalScore.text = "Final Score : " + score;
        bestScore1.text = "Best Score : " + PlayerPrefs.GetInt("BestScore", 0);
        bestScore.text = "Best Score : " + PlayerPrefs.GetInt("BestScore", 0);
    }
}





