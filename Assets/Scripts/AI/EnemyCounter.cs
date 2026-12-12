using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    public EnemySpawner spawner;
    
    private void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.EnemyDestroyed();
        }
    }
}
