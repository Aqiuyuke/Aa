using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 基础的幽灵 AI：巡逻、追逐、攻击（近战触发）。
/// 需要：NavMeshAgent，Player 带 tag = "Player"
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class GhostAI : MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;

    [Header("Detection")]
    public float sightRadius = 8f;
    public float loseSightRadius = 12f;
    public float attackDistance = 1.2f;
    public LayerMask obstacleMask;

    [Header("Patrol")]
    public float wanderRadius = 6f;
    Vector3 currentPatrolTarget;

    enum State { Patrol, Chase, Attack }
    State state = State.Patrol;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        bool canSee = dist <= sightRadius && HasLineOfSight();

        switch (state)
        {
            case State.Patrol:
                if (canSee) { state = State.Chase; }
                if (!agent.hasPath || agent.remainingDistance < 0.5f)
                {
                    currentPatrolTarget = RandomNavSphere(transform.position, wanderRadius);
                    agent.SetDestination(currentPatrolTarget);
                }
                break;
            case State.Chase:
                if (dist <= attackDistance) { state = State.Attack; break; }
                if (dist > loseSightRadius) { state = State.Patrol; agent.ResetPath(); break; }
                agent.SetDestination(player.position);
                break;
            case State.Attack:
                if (dist > attackDistance) state = State.Chase;
                break;
        }
    }

    bool HasLineOfSight()
    {
        Vector3 dir = (player.position + Vector3.up * 0.9f) - (transform.position + Vector3.up * 0.9f);
        if (Physics.Raycast(transform.position + Vector3.up * 0.9f, dir.normalized, out RaycastHit hit, sightRadius, ~0))
        {
            if (((1 << hit.collider.gameObject.layer) & obstacleMask) != 0) return false;
            return hit.transform == player;
        }
        return false;
    }

    static Vector3 RandomNavSphere(Vector3 origin, float dist)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, NavMesh.AllAreas);
        return navHit.position;
    }
}