using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "DreamCraftTest/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject weaponPrefab;
    public int damage;
    public int maxAmmo;
    public float fireRate;
}