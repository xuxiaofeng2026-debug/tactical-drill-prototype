using TacticalDrill.Core;
using UnityEngine;
using UnityEngine.AI;

namespace TacticalDrill.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class TacticalAI : MonoBehaviour, IDamageable
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] patrolPoints;

        private NavMeshAgent agent;
        private float health;
        private bool alive = true;
        private int patrolIndex;
        private float attackCooldown;

        public bool IsAlive => alive;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            health = config != null ? config.aiHealth : 80f;
            agent.enabled = NavMesh.IsLoaded;
        }

        private void Update()
        {
            if (!alive || !agent.enabled) return;
            attackCooldown -= Time.deltaTime;

            if (player == null)
            {
                Patrol();
                return;
            }

            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= config.aiDetectRange)
            {
                ChaseAndAttack(distance);
            }
            else
            {
                Patrol();
            }
        }

        private void Patrol()
        {
            agent.speed = config.aiPatrolSpeed;
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            if (!agent.pathPending && agent.remainingDistance < 2f)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[patrolIndex].position);
            }
        }

        private void ChaseAndAttack(float distance)
        {
            agent.speed = config.aiChaseSpeed;
            agent.SetDestination(player.position);

            transform.rotation = Quaternion.LookRotation(player.position - transform.position, Vector3.up);

            if (distance <= config.aiAttackRange && attackCooldown <= 0f)
            {
                attackCooldown = 0.8f;
                var target = player.GetComponent<IDamageable>();
                if (target != null && target.IsAlive)
                {
                    target.ApplyDamage(config.aiDamage, this);
                }
            }
        }

        public void ApplyDamage(float damage, object source)
        {
            if (!alive) return;
            health -= damage;
            if (health <= 0f)
            {
                alive = false;
                agent.isStopped = true;
                gameObject.SetActive(false);
            }
        }
    }
}
