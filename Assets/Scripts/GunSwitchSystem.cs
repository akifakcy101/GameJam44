using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class GunSwitchSystem : MonoBehaviour
{
    public List<GameObject> guns;
    public List<Sprite> crosshairs;
    public Image cross;
    public int activeGuns = 0; // 0=NoGun , 1=Pistol , 2=Pistol+Rifle , 3=Pistol+Rifle+Shotgun , 4=Pistol+Shotgun , 5=Shotgun+Rifle , 6=Rifle , 7=Shotgun
    public int currentGun = 0; // 0=Empty , 1=Pistol , 2=Rifle , 3=Shotgun 

    void Start()
    {

    }

    void Update()
    {
        SwitchWithKeyboard();
        SwitchWithMouse();
        switch (currentGun)
        {
            case 0:
                guns[0].SetActive(false);
                guns[1].SetActive(false);
                guns[2].SetActive(false);
                cross.sprite = crosshairs[0]; break;

            case 1:
                guns[0].SetActive(true);
                guns[1].SetActive(false);
                guns[2].SetActive(false);
                cross.sprite = crosshairs[1]; break;
            case 2:
                guns[0].SetActive(false);
                guns[1].SetActive(true);
                guns[2].SetActive(false);
                cross.sprite = crosshairs[2]; break;
            case 3:
                guns[0].SetActive(false);
                guns[1].SetActive(false);
                guns[2].SetActive(true);
                cross.sprite = crosshairs[3]; break;
        }
    }

    public void SwitchWithKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && (activeGuns == 1 || activeGuns == 2 || activeGuns == 3 || activeGuns == 4))
        {
            if (currentGun - 1 == 0)
            {
                currentGun = 0; //empty
            }
            else
            {
                currentGun = 1;//pistol
            }

        }

        else if (Input.GetKeyDown(KeyCode.Alpha2) && (activeGuns == 2 || activeGuns == 3 || activeGuns == 4 || activeGuns == 5 || activeGuns == 6))
        {
            if (currentGun - 2 == 0)
            {
                currentGun = 0; //empty
            }
            else
            {
                currentGun = 2;//rifle
            }
        }

        else if (Input.GetKeyDown(KeyCode.Alpha3) && (activeGuns == 3 || activeGuns == 4 || activeGuns == 5 || activeGuns == 7))
        {
            if (currentGun - 3 == 0)
            {
                currentGun = 0; //empty
            }
            else
            {
                currentGun = 3;//shotgun
            }
        }
    }

    public void SwitchWithMouse()
    {
        if (activeGuns != 0)
        {
            if (Input.mouseScrollDelta.y < 0)
            {
                if (activeGuns == 7)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 3; break;
                        case 3: currentGun = 0; break;
                    }
                }
                else if (activeGuns == 6)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 2; break;
                        case 2: currentGun = 0; break;

                    }
                }
                else if (activeGuns == 5)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 2; break;
                        case 2: currentGun = 3; break;
                        case 3: currentGun = 0; break;

                    }
                }
                else if (activeGuns == 4)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 1; break;
                        case 1: currentGun = 3; break;
                        case 3: currentGun = 0; break;
                    }
                }
                else if (activeGuns == 3)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 1; break;
                        case 1: currentGun = 2; break;
                        case 2: currentGun = 3; break;
                        case 3: currentGun = 0; break;

                    }
                }
                else if (activeGuns == 2)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 1; break;
                        case 1: currentGun = 2; break;
                        case 2: currentGun = 0; break;

                    }
                }
                else if (activeGuns == 1)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 1; break;
                        case 1: currentGun = 0; break;

                    }
                }

            }
            else if (Input.mouseScrollDelta.y > 0)
            {
                if (activeGuns == 7)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 3; break;
                        case 3: currentGun = 0; break;
                    }
                }
                else if (activeGuns == 6)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 2; break;
                        case 2: currentGun = 0; break;

                    }
                }
                else if (activeGuns == 5)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 3; break;
                        case 2: currentGun = 0; break;
                        case 3: currentGun = 2; break;

                    }
                }
                else if (activeGuns == 4)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 3; break;
                        case 1: currentGun = 0; break;
                        case 3: currentGun = 1; break;
                    }
                }
                else if (activeGuns == 3)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 3; break;
                        case 1: currentGun = 0; break;
                        case 2: currentGun = 1; break;
                        case 3: currentGun = 2; break;

                    }
                }
                else if (activeGuns == 2)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 2; break;
                        case 1: currentGun = 0; break;
                        case 2: currentGun = 1; break;

                    }
                }
                else if (activeGuns == 1)
                {
                    switch (currentGun)
                    {
                        case 0: currentGun = 1; break;
                        case 1: currentGun = 0; break;

                    }
                }

            }
        }

    }
}
