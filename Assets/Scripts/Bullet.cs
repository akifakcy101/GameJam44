using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime;
    private Vector3 spawnPosition;

    public enum BulletType
    {
        Pistol,
        Rifle,
        Shotgun
    }

    void OnEnable()
    {
        Invoke("DisableBullet", lifeTime);
        spawnPosition = transform.position;
    }

    void DisableBullet()
    {
        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        CancelInvoke(); // mermi yeniden kullanýlýrsa zamanlayýcý karýþmamalý
    }



    public BulletType bulletType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            int damage = GetDamageByType();
            other.gameObject.GetComponent<EnemyHealth>().EnemyDamage(damage);
            DisableBullet();
        }
    }

    int GetDamageByType()
    {
        switch (bulletType)
        {
            case BulletType.Pistol: return 80;
            case BulletType.Rifle: return 40;
            case BulletType.Shotgun: return CalculateShotgunDamage();
            default: return 0;
        }
    }

    int CalculateShotgunDamage()
    {
        float baseDamage = 20f; //ana hasar
        float maxRange = 30f;
        float minDamagePercent = 0.2f;

        float distance = Vector3.Distance(spawnPosition, transform.position);
        float distanceFactor = Mathf.Clamp01(1f - (distance / maxRange));
        float scaledDamage = baseDamage * Mathf.Lerp(minDamagePercent, 1f, distanceFactor);

        return Mathf.RoundToInt(scaledDamage);
    }
}
