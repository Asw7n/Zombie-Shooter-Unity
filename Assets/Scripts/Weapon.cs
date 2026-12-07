using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] Camera FPCamera;
    [SerializeField] float range = 100f;
    [SerializeField] float damage = 30f;

    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] GameObject hitEffects;
    [SerializeField] Ammo ammoSlot;
    bool canShoot = true;
    [SerializeField] float timeForNextFire = 0.5f;
    [SerializeField] AmmoType ammoType;

    private void Update()
    {
        if (Input.GetMouseButton(0) && canShoot == true)
        {
            StartCoroutine(Shoot());
        }
    }

    private IEnumerator Shoot()
    {
        canShoot = false;
        if (ammoSlot.GetCurrentAmmo(ammoType) > 0)
        {
            ProcessRaycast();
            PlayMuzzleFlash();
            ammoSlot.ReduceCurrentAmmo(ammoType);

        }

        yield return new WaitForSeconds(timeForNextFire);

        canShoot = true;
    }

    private void PlayMuzzleFlash()
    {
        //Debug.Log("MuzzleFlash");
        muzzleFlash.Play();
    }

    private void ProcessRaycast()
    {
        RaycastHit hit;
        if (Physics.Raycast(FPCamera.transform.position, FPCamera.transform.forward, out hit, range))
        {
            CreateHitImpact(hit);

            EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            if (target == null)
            {
                return;
            }

            target.TakeDamage(damage);
        }

        else
        {
            return;
        }
    }

    private void CreateHitImpact(RaycastHit hit)
    {
        GameObject impact = Instantiate(hitEffects, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(impact, 1);
    }
}


