using UnityEngine;
using UnityEngine.AI;

public class GrandmaAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Investigate }
    public State currentState;

    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = 0;

    [Header("Detection Settings")]
    public float viewRadius = 10f;
    public float viewAngle = 90f;
    public float hearingRadius = 7f;
    public LayerMask playerLayer;
    public LayerMask obstructionMask;
    private bool playerIsHidden;
    private bool wasPlayerHidden;

    [Header("Chase Settings")]
    public float killDistance = 1.5f;
    private float detectionStartDelay = 2f;
    private float detectionTimer;
    private bool canDetectPlayer;
    private Vector3 lastHeardPosition;
    private bool isChasingPlayer;
    private float lostSightTimer;
    public float sightLoseDelay = 3f;

    [Header("Temporary stun")]
    [SerializeField] private bool isIncapacitated;
    private float incapacitatedTimer;
    public bool IsIncapacitated => isIncapacitated;
    public bool IsChasingPlayer => currentState == State.Chase;

    private PlayerHiding playerHiding;

    void Start()
    {
        currentState = State.Patrol;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        playerHiding = player != null ? player.GetComponent<PlayerHiding>() : null;
        GameEvents.OnSoundEmitted += HearSound;
        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (isIncapacitated)
        {
            incapacitatedTimer -= Time.deltaTime;
            if (incapacitatedTimer <= 0f) RecoverFromIncapacitation();
            return;
        }

        switch (currentState)
        {
            case State.Patrol: Patrol(); break;
            case State.Chase: ChasePlayer(); break;
            case State.Investigate: InvestigateSound(); break;
        }

        detectionTimer += Time.deltaTime;
        if (!canDetectPlayer && detectionTimer >= detectionStartDelay) canDetectPlayer = true;
        if (canDetectPlayer) DetectPlayer();
    }

    public void Incapacitate(float duration)
    {
        if (duration <= 0f || isIncapacitated) return;
        isIncapacitated = true;
        incapacitatedTimer = duration;
        isChasingPlayer = false;
        currentState = State.Patrol;
        if (agent != null && agent.enabled) agent.isStopped = true;
    }

    private void RecoverFromIncapacitation()
    {
        isIncapacitated = false;
        incapacitatedTimer = 0f;
        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
            GoToNextPatrolPoint();
        }
        currentState = State.Patrol;
    }

    void Patrol()
    {
        if (agent != null && !agent.pathPending && agent.remainingDistance < 0.5f)
            GoToNextPatrolPoint();
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || agent == null || !agent.enabled) return;
        agent.isStopped = false;
        agent.destination = patrolPoints[currentPatrolIndex].position;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void ChasePlayer()
    {
        if (player == null || agent == null) return;
        agent.SetDestination(player.position);
        if (Vector3.Distance(transform.position, player.position) < killDistance)
        {
            GameEvents.OnPlayerCaught?.Invoke();
            currentState = State.Patrol;
        }
    }

    void InvestigateSound()
    {
        if (agent == null) return;
        agent.SetDestination(lastHeardPosition);
        if (Vector3.Distance(transform.position, lastHeardPosition) < 1f)
        {
            currentState = State.Patrol;
            GoToNextPatrolPoint();
        }
    }

    void DetectPlayer()
    {
        if (playerHiding != null && playerHiding.IsHiding())
        {
            isChasingPlayer = false;
            currentState = State.Patrol;
            return;
        }

        wasPlayerHidden = playerIsHidden;
        playerIsHidden = playerHiding != null && playerHiding.IsHiding();
        if (wasPlayerHidden && !playerIsHidden) lostSightTimer = 0f;
        if (playerIsHidden) return;
        if (player == null) return;

        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, viewRadius, playerLayer);
        if (rangeChecks.Length > 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 dirToPlayer = (target.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2)
            {
                float distance = Vector3.Distance(transform.position, target.position);
                if (!Physics.Raycast(transform.position, dirToPlayer, distance, obstructionMask))
                {
                    isChasingPlayer = true;
                    currentState = State.Chase;
                    lostSightTimer = 0f;
                    return;
                }
            }
        }

        if (isChasingPlayer && (lostSightTimer += Time.deltaTime) >= sightLoseDelay)
        {
            isChasingPlayer = false;
            currentState = State.Patrol;
            GoToNextPatrolPoint();
        }
    }

    public void HearSound(Vector3 soundPosition)
    {
        if (isIncapacitated) return;
        float distance = Vector3.Distance(transform.position, soundPosition);
        if (distance > hearingRadius) return;
        lastHeardPosition = soundPosition;
        if (playerHiding != null && playerHiding.IsHiding() && distance < 3f)
            playerHiding.ForceUnhide();
        currentState = State.Investigate;
        if (agent != null && agent.enabled) agent.SetDestination(lastHeardPosition);
    }

    void OnDestroy() => GameEvents.OnSoundEmitted -= HearSound;
}