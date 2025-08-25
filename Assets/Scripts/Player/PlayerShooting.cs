using System.Collections;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform weapon;
    [SerializeField] private WeaponData[] allWeapons;

    private float nextFireTime = 0f;

    private GameObject[] weaponInstances;
    private int currentWeaponIndex = -1;

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => GameManager.instance.IsInitialized);

        GameManager.instance.InputManager.OnSwitchWeaponChanged += SwitchWeapon;
    
        weaponInstances = new GameObject[allWeapons.Length];
        for (int i = 0; i < allWeapons.Length; i++)
        {
            if (allWeapons[i].weaponPrefab != null)
            {
                weaponInstances[i] = Instantiate(allWeapons[i].weaponPrefab, weapon);
                weaponInstances[i].SetActive(false);
            }
        }

        SwitchWeapon(0);
    }

    private void OnDisable()
    {
        GameManager.instance.InputManager.OnSwitchWeaponChanged -= SwitchWeapon;
    }

    private void SwitchWeapon(int newIndex)
    {
        // Выходим, если пытаемся переключиться на то же оружие
        if (newIndex == currentWeaponIndex) return;

        // Деактивируем текущее оружие
        if (currentWeaponIndex >= 0)
        {
            weaponInstances[currentWeaponIndex].SetActive(false);
        }

        // Активируем новое
        currentWeaponIndex = newIndex;
        weaponInstances[currentWeaponIndex].SetActive(true);
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + allWeapons[currentWeaponIndex].fireRate;
        }
    }

    private void Shoot()
    {
        Bullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.Init(allWeapons[currentWeaponIndex].damage);
    }
}