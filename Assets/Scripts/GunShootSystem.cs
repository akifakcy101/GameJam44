using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class GunShootSystem : MonoBehaviour
{
    [Header("GunSettings")]
    public GameObject bullet;
    public bool canShoot=true;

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


    void Start()
    {
        int currentGun = GetComponent<GunSwitchSystem>().currentGun;
    }

    void Update()
    {
        int currentGun = GetComponent<GunSwitchSystem>().currentGun;
        if (currentGun == 1) {
            if (Input.GetMouseButtonDown(0) && canShoot == true)
            {
                StartCoroutine(ShootPistol());
            }
        }
        if (currentGun == 2)
        {
            if (Input.GetMouseButton(0) && canShoot == true)
            {
                StartCoroutine(ShootRifle());
            }
        }
        if (currentGun == 3)
        {
            if (Input.GetMouseButtonDown(0) && canShoot == true)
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
        Rigidbody rb = pistolBullets.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(shootDirection * pistolBulletSpeed, ForceMode.Impulse);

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
        Rigidbody rb = rifleBullet.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(shootDirection * rifleBulletSpeed, ForceMode.Impulse);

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

        yield return new WaitForSeconds(shotgunFireRate);
        canShoot = true;
    }
}
/*
 IEnumerator ShootPistol()
    {
        RaycastHit hit;
        Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit);
        float distanceToHit = Vector3.Distance(Camera.main.transform.position, hit.point);
        if (distanceToHit > 3)
        {
            Camera.main.transform.LookAt(hit.point);
        }

        canShoot = false;
        GameObject pistolBullets = BulletPool.Instance.GetBullet();
        pistolBullets.transform.position = pistolBulletSpawnPoint.transform.position;
        pistolBullets.transform.rotation = pistolBulletSpawnPoint.transform.rotation * Quaternion.Euler(90, 0, 0);
        pistolBullets.SetActive(true);
        pistolBullets.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        pistolBullets.GetComponent<Rigidbody>().AddForce(-pistolBulletSpawnPoint.transform.up * pistolBulletSpeed, ForceMode.Impulse);
        yield return new WaitForSeconds(pistolFireRate);
        canShoot = true;
    }
 */