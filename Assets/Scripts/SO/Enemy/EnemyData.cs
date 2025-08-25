using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "DreamCraftTest/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;
    public float health = 100f;
    public int damage;
    public float damageRate;
    public float speedMove;
}
