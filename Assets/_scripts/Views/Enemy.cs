using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnMouseDown()
    {
        EventBus.Publish(new EnemyDestroyEvent(this));
        Destroy(gameObject);
    }
}
