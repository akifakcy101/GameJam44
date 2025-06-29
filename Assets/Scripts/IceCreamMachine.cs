using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;


public class IceCreamMachine : MonoBehaviour
{
    public int gunStage = 1;//1=Get Pistol , 2=Get Rifle , 3=Get Shotgun
    public GameObject systems;
    public int activeGuns;

    void Start()
    {
        
    }

    void Update()
    {
        activeGuns = systems.GetComponent<GunSwitchSystem>().activeGuns;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (gunStage == 1)
            {
               
                
            }
            else if (gunStage == 2)
            {
                

            }
            else if (gunStage == 3)
            {
                

            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (gunStage == 1)
            {
                
            }
        }
    }

    public void CoolGuns()
    {

    }
}
