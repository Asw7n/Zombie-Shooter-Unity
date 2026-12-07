using System;
using System.Diagnostics;
using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] int currentWeapon = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetWeaponActive();
    }

    // Update is called once per frame
    void Update()
    {
        int previousWeapon = currentWeapon;
        ProcessInput();
        ProcessScrollWheel();

        if (previousWeapon != currentWeapon)
        {
            SetWeaponActive();
        }
    }

    private void ProcessScrollWheel()
    {
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (currentWeapon >= transform.childCount - 1)
            {
                currentWeapon = 0;
            }
            else
            {
                currentWeapon++;
            }


        }


        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {

            if (currentWeapon >= transform.childCount - 1)
            {
                currentWeapon = 0;
            }

            else
            {
                currentWeapon--;
            }
        }
    }

    private void ProcessInput()
    {


        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            currentWeapon = 0;
        }


        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            currentWeapon = 1;
        }


        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            currentWeapon = 2;
        }


    }

    private void SetWeaponActive()
    {
        int weaponIndex = 0;
        foreach (Transform weapon in transform)
        {
            if (weaponIndex == currentWeapon)
            {
                weapon.gameObject.SetActive(true);
            }

            else
            {
                weapon.gameObject.SetActive(false);
            }

            weaponIndex++;
        }
    }


}

