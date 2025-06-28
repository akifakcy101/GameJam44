using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime;

    void OnEnable()
    {
        Invoke("DisableBullet", lifeTime);
    }

    void DisableBullet()
    {
        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        CancelInvoke(); // mermi yeniden kullanýlýrsa zamanlayýcý karýþmasýn
    }
}
