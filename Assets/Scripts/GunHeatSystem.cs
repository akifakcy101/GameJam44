using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GunHeatSystem : MonoBehaviour
{
    public List<Image> heatAmounts;
    public bool canShootHeat = true;
    public float pistolHeat;
    public float rifleHeat;
    public float shotgunHeat;

    void Start()
    {

    }

    void Update()
    {
        int pistolShootedAmmo = GetComponent<GunShootSystem>().pistolShootedAmmo;
        int rifleShootedAmmo = GetComponent<GunShootSystem>().rifleShootedAmmo;
        int shotgunShootedAmmo = GetComponent<GunShootSystem>().shotgunShootedAmmo;

        heatAmounts[0].fillAmount = pistolShootedAmmo / 100f;
        heatAmounts[1].fillAmount = rifleShootedAmmo / 200f;
        heatAmounts[2].fillAmount = shotgunShootedAmmo / 160f;

        pistolHeat= heatAmounts[0].fillAmount;
        rifleHeat= heatAmounts[1].fillAmount;
        shotgunHeat= heatAmounts[2].fillAmount;


        if (pistolShootedAmmo == 100)
        {
            canShootHeat = false;
        }
    }
}
