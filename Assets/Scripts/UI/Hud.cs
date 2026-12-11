using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [SerializeField] private ScoreKeeper scoreKeeper;
    [SerializeField] private RoundTimer timer;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timeText;

    private void Awake()
    {
        bool ok = Require.Field(this, scoreKeeper, nameof(scoreKeeper))
                & Require.Field(this, timer, nameof(timer))
                & Require.Field(this, scoreText, nameof(scoreText))
                & Require.Field(this, timeText, nameof(timeText));
        if (!ok)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        scoreKeeper.Changed += RefreshScore;
        RefreshScore();
    }

    private void OnDisable()
    {
        scoreKeeper.Changed -= RefreshScore;
    }

    private void Update()
    {
        timeText.text = $"{Mathf.CeilToInt(timer.Remaining)} s";
    }

    private void RefreshScore()
    {
        ScoreSheet sheet = scoreKeeper.Sheet;
        scoreText.text = $"Score : {sheet.Score}\nPrécision : {sheet.Accuracy:0} %";
    }
}
