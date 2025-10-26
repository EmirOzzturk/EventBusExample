using TMPro;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private TMP_Text questText;
    
    private int currentCount = 0;
    private int targetCount = 6;

    void OnEnable()
    {
        EventBus.Subscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }
    void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }
    
    private void OnEnemyDestroyed(EnemyDestroyEvent enemyDestroyEvent)
    {
        IncreaseQuestProgress();
    }
    
    private void IncreaseQuestProgress()
    {
        currentCount++;
        if (currentCount >= targetCount)
        {
            questText.text = "Quest completed!";
        }
        else
        {
            questText.text = currentCount + "/" + targetCount;
        }
    }
}