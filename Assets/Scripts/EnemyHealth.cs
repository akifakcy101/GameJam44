using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int enemyHealth = 200;
    
    public void EnemyDamage(int damage)
    {
        enemyHealth -= damage;
        if (enemyHealth < 0)
        {
            //Eline dondurmasýný alýcak ve arenadan çýkýcak
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        //print(enemyHealth);
    }
}
