using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamagable
{
    private float health;
    private float damageRate;
   
    [SerializeField] private FadeHitEffect hitEffect;    

    private PlayerController player;
    private float nextDamageTime;
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Init(EnemyData enemyData)
    {
        player = PlayerController.instance;
        health = enemyData.health;
        agent.speed = enemyData.speedMove;
        damageRate = enemyData.damageRate;
    }

    private void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.transform.position);

            var dist = Vector3.Distance(transform.position, player.transform.position);

            if (dist < 1.5f && Time.time >= nextDamageTime)
            {
                player.TakeDamage(1);
                nextDamageTime = Time.time + damageRate;
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (hitEffect != null)
        {
            hitEffect.OnHit();
        }        

        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
