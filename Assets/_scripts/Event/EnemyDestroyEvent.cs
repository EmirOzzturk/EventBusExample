using UnityEngine;

public class EnemyDestroyEvent : IGameEvent
{
    public Enemy Enemy { get;}

    public EnemyDestroyEvent(Enemy enemy)
    {
        Enemy = enemy;
    }
}
