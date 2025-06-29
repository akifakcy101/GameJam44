using UnityEngine;

public class AlphaEnemy : MonoBehaviour
{
    private void OnDestroy()
    {
        WaveManager.instance.baseEnemyCount--;
    }
}
