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
    private int currentPatrolIndex;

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
    private float incapacitatedElapsed;
    private bool stunByHammer;
    private bool playerAlreadyCaught;
    private Transform stunVisual;
    private Vector3 visualRestPosition;
    private Quaternion visualRestRotation;

    public bool IsIncapacitated => isIncapacitated;
    public bool IsChasingPlayer => currentState == State.Chase || isChasingPlayer;

    private PlayerHiding playerHiding;

    void Start()
    {
        currentState = State.Patrol;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        playerHiding = player != null ? player.GetComponent<PlayerHiding>() : null;
        GameEvents.OnSoundEmitted += HearSound;
        CreateStunVisual();
        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (isIncapacitated)
        {
            UpdateIncapacitation();
            return;
        }

        // Physical contact is dangerous even when Grandma has not entered the chase state.
        // Hiding remains the one exception, matching the existing hiding mechanic.
        if (player != null && (playerHiding == null || !playerHiding.IsHiding()) &&
            Vector3.Distance(transform.position, player.position) <= killDistance)
        {
            CatchPlayer();
            return;
        }

        switch (currentState)
        {
            case State.Patrol: Patrol(); break;
            case State.Chase: ChasePlayer(); break;
            case State.Investigate: InvestigateSound(); break;
        }

        detectionTimer += Time.deltaTime;
        if (!canDetectPlayer && detectionTimer >= detectionStartDelay)
            canDetectPlayer = true;
        if (canDetectPlayer) DetectPlayer();
    }

    public bool HasDetectedPlayer(Transform candidate)
    {
        if (isIncapacitated) return false;
        if (IsChasingPlayer || candidate == null) return true;
        if (playerHiding != null && playerHiding.IsHiding()) return false;

        Vector3 eye = transform.position + Vector3.up * 0.8f;
        Vector3 target = candidate.position + Vector3.up * 0.7f;
        Vector3 toTarget = target - eye;
        float distance = toTarget.magnitude;

        if (distance > viewRadius || distance <= 0.01f) return false;
        if (Vector3.Angle(transform.forward, toTarget.normalized) > viewAngle * 0.5f)
            return false;
        return !Physics.Raycast(eye, toTarget.normalized, distance, obstructionMask);
    }

    public void Incapacitate(float duration, bool byHammer)
    {
        if (duration <= 0f || isIncapacitated) return;

        isIncapacitated = true;
        incapacitatedTimer = duration;
        incapacitatedElapsed = 0f;
        stunByHammer = byHammer;
        isChasingPlayer = false;
        currentState = State.Patrol;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    private void UpdateIncapacitation()
    {
        incapacitatedTimer -= Time.deltaTime;
        incapacitatedElapsed += Time.deltaTime;

        if (stunVisual != null)
        {
            const float transition = 0.35f;
            float fall = Mathf.Clamp01(incapacitatedElapsed / transition);
            float stand = Mathf.Clamp01(incapacitatedTimer / transition);
            float amount = Mathf.Min(fall, stand);

            Quaternion pose = stunByHammer
                ? Quaternion.Euler(72f * amount, 0f, 0f)
                : Quaternion.Euler(0f, 0f, 72f * amount);

            stunVisual.localRotation = visualRestRotation * pose;
            stunVisual.localPosition = visualRestPosition + Vector3.down * (0.22f * amount);
        }

        if (incapacitatedTimer <= 0f)
            RecoverFromIncapacitation();
    }

    private void CreateStunVisual()
    {
        MeshFilter sourceFilter = GetComponent<MeshFilter>();
        MeshRenderer sourceRenderer = GetComponent<MeshRenderer>();
        if (sourceFilter == null || sourceRenderer == null || sourceFilter.sharedMesh == null)
            return;

        GameObject visual = new GameObject("GrandmaStunVisual");
        stunVisual = visual.transform;
        stunVisual.SetParent(transform, false);
        stunVisual.localPosition = Vector3.zero;
        stunVisual.localRotation = Quaternion.identity;
        stunVisual.localScale = Vector3.one;

        MeshFilter filter = visual.AddComponent<MeshFilter>();
        filter.sharedMesh = sourceFilter.sharedMesh;
        MeshRenderer renderer = visual.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = sourceRenderer.sharedMaterials;
        renderer.shadowCastingMode = sourceRenderer.shadowCastingMode;
        renderer.receiveShadows = sourceRenderer.receiveShadows;

        sourceRenderer.enabled = false;
        sourceFilter.enabled = false;
        visualRestPosition = stunVisual.localPosition;
        visualRestRotation = stunVisual.localRotation;
    }

    private void RecoverFromIncapacitation()
    {
        isIncapacitated = false;
        incapacitatedTimer = 0f;

        if (stunVisual != null)
        {
            stunVisual.localPosition = visualRestPosition;
            stunVisual.localRotation = visualRestRotation;
        }

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            GoToNextPatrolPoint();
        }
        currentState = State.Patrol;
    }

    void Patrol()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh &&
            !agent.pathPending && agent.remainingDistance < 0.5f)
            GoToNextPatrolPoint();
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 ||
            agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;
        agent.destination = patrolPoints[currentPatrolIndex].position;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void CatchPlayer()
    {
        if (playerAlreadyCaught) return;
        playerAlreadyCaught = true;
        GameEvents.OnPlayerCaught?.Invoke();
        currentState = State.Patrol;
        isChasingPlayer = false;
    }

    void ChasePlayer()
    {
        if (player == null || agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

        agent.SetDestination(player.position);
        if (Vector3.Distance(transform.position, player.position) < killDistance)
        {
            CatchPlayer();
        }
    }

    void InvestigateSound()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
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
        if (playerIsHidden || player == null) return;

        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, viewRadius, playerLayer);
        bool hasVisibleTarget = false;

        foreach (Collider candidate in rangeChecks)
        {
            if (candidate.transform == transform || candidate.transform.IsChildOf(transform))
                continue;

            Vector3 direction = (candidate.transform.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, direction) > viewAngle * 0.5f)
                continue;

            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (Physics.Raycast(transform.position, direction, distance, obstructionMask))
                continue;

            hasVisibleTarget = true;
            break;
        }

        if (hasVisibleTarget)
        {
            isChasingPlayer = true;
            currentState = State.Chase;
            lostSightTimer = 0f;
            return;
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
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.SetDestination(lastHeardPosition);
    }

    void OnDestroy()
    {
        GameEvents.OnSoundEmitted -= HearSound;
    }
}