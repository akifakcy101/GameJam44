using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static Bullet;

public class GunShootSystem : MonoBehaviour
{
    [Header("GunSettings")]
    public GameObject bullet;
    public bool canShoot = true;

    [Header("PistolSettings")]
    public GameObject pistolBulletSpawnPoint;
    public float pistolBulletSpeed;
    public float pistolFireRate;

    [Header("RifleSettings")]
    public GameObject rifleBulletSpawnPoint;
    public float rifleBulletSpeed;
    public float rifleFireRate;

    [Header("ShotgunSettings")]
    public GameObject shotgunBulletSpawnPoint;
    public float shotgunBulletSpeed;
    public float shotgunFireRate;
    public int shotgunBulletCount = 8;
    public float spreadAngle = 10f;

    [Header("ShootedAmmos")]
    public int pistolShootedAmmo;
    public int rifleShootedAmmo;
    public int shotgunShootedAmmo;
    bool canShootHeat;


    void Start()
    {
        int currentGun = GetComponent<GunSwitchSystem>().currentGun;
        canShootHeat = GetComponent<GunHeatSystem>().canShootHeat;

    }
    void Update()
    {
        int currentGun = GetComponent<GunSwitchSystem>().currentGun;
        canShootHeat = GetComponent<GunHeatSystem>().canShootHeat;

        if (currentGun == 1)
        {
            if (Input.GetMouseButtonDown(0) && canShoot == true && canShootHeat == true)
            {
                StartCoroutine(ShootPistol());
            }
        }
        if (currentGun == 2)
        {
            if (Input.GetMouseButton(0) && canShoot == true && canShootHeat == true)
            {
                StartCoroutine(ShootRifle());
            }
        }
        if (currentGun == 3)
        {
            if (Input.GetMouseButtonDown(0) && canShoot == true && canShootHeat == true)
            {
                StartCoroutine(ShootShotgun());
            }
        }

    }
    IEnumerator ShootPistol()
    {
        canShoot = false;

        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)), out hit, 1000f))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = Camera.main.transform.position + Camera.main.transform.forward * 100f;
        }

        GameObject pistolBullets = BulletPool.Instance.GetBullet();
        pistolBullets.transform.position = pistolBulletSpawnPoint.transform.position;

        Vector3 shootDirection = (targetPoint - pistolBulletSpawnPoint.transform.position).normalized;
        pistolBullets.transform.rotation = Quaternion.LookRotation(shootDirection);

        pistolBullets.SetActive(true);
        bullet.GetComponent<Bullet>().bulletType = BulletType.Pistol;

        Rigidbody rb = pistolBullets.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(shootDirection * pistolBulletSpeed, ForceMode.Impulse);

        pistolShootedAmmo += 1;

        yield return new WaitForSeconds(pistolFireRate);
        canShoot = true;
    }

    IEnumerator ShootRifle()
    {
        canShoot = false;

        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)), out hit, 1000f))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = Camera.main.transform.position + Camera.main.transform.forward * 100f;
        }

        GameObject rifleBullet = BulletPool.Instance.GetBullet();
        rifleBullet.transform.position = rifleBulletSpawnPoint.transform.position;

        Vector3 shootDirection = (targetPoint - rifleBulletSpawnPoint.transform.position).normalized;
        rifleBullet.transform.rotation = Quaternion.LookRotation(shootDirection);

        rifleBullet.SetActive(true);
        bullet.GetComponent<Bullet>().bulletType = BulletType.Rifle;

        Rigidbody rb = rifleBullet.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(shootDirection * rifleBulletSpeed, ForceMode.Impulse);

        rifleShootedAmmo += 1;

        yield return new WaitForSeconds(rifleFireRate);
        canShoot = true;
    }

    IEnumerator ShootShotgun()
    {
        canShoot = false;

        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)), out hit, 1000f))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = Camera.main.transform.position + Camera.main.transform.forward * 100f;
        }

        for (int i = 0; i < shotgunBulletCount; i++)
        {
            GameObject shotgunBullet = BulletPool.Instance.GetBullet();
            shotgunBullet.GetComponent<Bullet>().bulletType = BulletType.Shotgun;

            shotgunBullet.transform.position = shotgunBulletSpawnPoint.transform.position;

            float randomYaw = Random.Range(-spreadAngle, spreadAngle);
            float randomPitch = Random.Range(-spreadAngle, spreadAngle);

            Quaternion spreadRotation = Quaternion.Euler(randomPitch, randomYaw, 0) * shotgunBulletSpawnPoint.transform.rotation;
            shotgunBullet.transform.rotation = spreadRotation;

            Vector3 shootDirection = (targetPoint - rifleBulletSpawnPoint.transform.position).normalized;
            shotgunBullet.transform.rotation = Quaternion.LookRotation(shootDirection);

            shotgunBullet.SetActive(true);


            Rigidbody rb = shotgunBullet.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(shootDirection * shotgunBulletSpeed, ForceMode.Impulse);


        }
        shotgunShootedAmmo += 8;
        yield return new WaitForSeconds(shotgunFireRate);
        canShoot = true;
    }
}
