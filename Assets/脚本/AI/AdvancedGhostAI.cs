using UnityEngine;
using UnityEngine.AI;
using System.Collections;

/// <summary>
/// 更复杂的幽灵 AI：
/// - 视锥检测（基于角度与射线）
/// - 听觉：通过 PlayerNoiseEmitter 监听玩家噪音事件
/// - 状态机：Patrol -> Investigate -> Chase -> Attack
/// - Jump scare 触发，调用 JumpScareUI、AudioManager、FearSystem 等
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class AdvancedGhostAI : MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;

    [Header("Vision")]
    public float viewDistance = 10f;
    [Range(0, 180)] public float viewAngle = 90f;
    public LayerMask obstacleMask;

    [Header("Hearing")]
    public float hearingRadius = 6f; // can detect sounds within this radius

    [Header("Combat")]
    public float attackDistance = 1.2f;
    public float timeBetweenAttacks = 1.5f;
    bool canAttack = true;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    int patrolIndex = 0;
    public float wanderRadius = 8f;

    enum State { Patrol, Investigate, Chase, Attack }
    State state = State.Patrol;

    Vector3 investigateTarget;
    Coroutine attackCoroutine;

    [Header("JumpScare")]
    public AudioClip jumpscareSFX;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void OnEnable()
    {
        PlayerNoiseEmitter.OnNoiseEmitted += OnNoiseHeard;
    }

    void OnDisable()
    {
        PlayerNoiseEmitter.OnNoiseEmitted -= OnNoiseHeard;
    }

    void Start()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            patrolPoints = new Transform[] { transform };
    }

    void Update()
    {
        if (player == null) return;

        bool seePlayer = CanSeePlayer();

        switch (state)
        {
            case State.Patrol:
                if (seePlayer) { state = State.Chase; break; }
                PatrolBehavior();
                break;
            case State.Investigate:
                if (seePlayer) { state = State.Chase; break; }
                if (Vector3.Distance(transform.position, investigateTarget) < 1f) { state = State.Patrol; break; }
                agent.SetDestination(investigateTarget);
                break;
            case State.Chase:
                if (!seePlayer && Vector3.Distance(transform.position, player.position) > viewDistance * 1.5f) { state = State.Patrol; agent.ResetPath(); break; }
                if (Vector3.Distance(transform.position, player.position) <= attackDistance) { state = State.Attack; break; }
                agent.SetDestination(player.position);
                break;
            case State.Attack:
                agent.isStopped = true;
                if (Vector3.Distance(transform.position, player.position) > attackDistance + 0.5f)
                {
                    agent.isStopped = false;
                    state = State.Chase;
                    break;
                }
                if (canAttack)
                {
                    attackCoroutine = StartCoroutine(PerformAttack());
                }
                break;
        }
    }

    bool CanSeePlayer()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dir);
        if (angle < viewAngle * 0.5f && Vector3.Distance(transform.position, player.position) <= viewDistance)
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.9f, dir, out RaycastHit hit, viewDistance))
            {
                if (hit.transform == player) return true;
            }
        }
        return false;
    }

    void OnNoiseHeard(Vector3 pos, float intensity)
    {
        if (Vector3.Distance(transform.position, pos) <= hearingRadius * intensity)
        {
            investigateTarget = pos;
            state = State.Investigate;
        }
    }

    void PatrolBehavior()
    {
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            if (patrolPoints.Length > 0)
            {
                agent.SetDestination(patrolPoints[patrolIndex].position);
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            }
            else
            {
                var pos = RandomNavSphere(transform.position, wanderRadius);
                agent.SetDestination(pos);
            }
        }
    }

    IEnumerator PerformAttack()
    {
        canAttack = false;
        // Jump scare: 播放音效并做 UI 特效
        if (jumpscareSFX) AudioManager.I?.PlayOneShot(jumpscareSFX, 1f);
        JumpScareUI.I?.PlayJumpScare();
        FearSystem.I?.AddFear(0.6f);
#if UNITY_ANDROID && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
        PlayerHealth.I?.TakeDamage(1);
        yield return new WaitForSeconds(timeBetweenAttacks);
        canAttack = true;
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