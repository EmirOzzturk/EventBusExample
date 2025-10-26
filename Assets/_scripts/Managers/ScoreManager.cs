using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    
    private int currentScore;

    private void OnEnable()
    {
        EventBus.Subscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }

    private void OnEnemyDestroyed(EnemyDestroyEvent enemyDestroyEvent)
    {
        IncreaseScore(1);
    }

    private void IncreaseScore(int amount)
    {
        currentScore += amount;
        scoreText.text = "Score: " + currentScore;
    }
}