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
    private bool playerIsHidden = false;
    private bool wasPlayerHidden = false;

    [Header("Chase Settings")]
    public float killDistance = 1.5f;
    private float detectionStartDelay = 2f;
    private float detectionTimer = 0f;
    private bool canDetectPlayer = false;

    private Vector3 lastHeardPosition;
    private bool playerInSight;
    private bool isChasingPlayer = false;
    private float lostSightTimer = 0f;
    public float sightLoseDelay = 3f;

    private PlayerHiding playerHiding; // script on Player

    void Start()
    {
        currentState = State.Patrol;
        agent = GetComponent<NavMeshAgent>();
        GoToNextPatrolPoint();
        playerHiding = player.GetComponent<PlayerHiding>();
        GameEvents.OnSoundEmitted += HearSound;

    }

    void Update()
    {
        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                ChasePlayer();
                break;
            case State.Investigate:
                InvestigateSound();
                break;
        }

        detectionTimer += Time.deltaTime;
        if (!canDetectPlayer && detectionTimer >= detectionStartDelay)
        {
            canDetectPlayer = true;
        }

        if (canDetectPlayer)
        {
            DetectPlayer();
        }


        if (Input.GetKeyDown(KeyCode.L))
        {
            Debug.Log($"Grandma current state is {currentState}");
        }

    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPatrolPoint();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        agent.destination = patrolPoints[currentPatrolIndex].position;
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void ChasePlayer()
    {
        if (player == null) return;

        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) < killDistance)
        {
            Debug.Log("Player caught!");

            // Trigger the global event
            GameEvents.OnPlayerCaught?.Invoke();

            // Stop movement or AI if needed
            currentState = State.Patrol;
        }
    }

    
    void InvestigateSound()
    {
        agent.SetDestination(lastHeardPosition);

        if (Vector3.Distance(transform.position, lastHeardPosition) < 1f)
        {
            // Go back to patrol after reaching sound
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
            return; // ← prevent further detection
        }

        // Update hiding state
        wasPlayerHidden = playerIsHidden;
        playerIsHidden = playerHiding != null && playerHiding.IsHiding();

        // Just un-hid this frame? Reset detection timer
        if (wasPlayerHidden && !playerIsHidden)
        {
            lostSightTimer = 0f;
            // allow detection logic to run
        }

        // Still hiding? Skip detection
        if (playerIsHidden)
        {
            if (isChasingPlayer)
            {
                isChasingPlayer = false;
                currentState = State.Patrol;
                GoToNextPatrolPoint();
            }
            return; // Early exit
        }

        // Proceed with visual detection
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, viewRadius, playerLayer);

        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 dirToPlayer = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2)
            {
                float distToPlayer = Vector3.Distance(transform.position, target.position);

                if (!Physics.Raycast(transform.position, dirToPlayer, distToPlayer, obstructionMask))
                {
                    isChasingPlayer = true;
                    currentState = State.Chase;
                    lostSightTimer = 0f;
                    return;
                }
            }
        }

        // Lose sight timer
        if (isChasingPlayer)
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= sightLoseDelay)
            {
                isChasingPlayer = false;
                currentState = State.Patrol;
                GoToNextPatrolPoint();
            }
        }
    }



    public void HearSound(Vector3 soundPosition)
    {
        float distance = Vector3.Distance(transform.position, soundPosition);

        if (distance <= hearingRadius)
        {
            lastHeardPosition = soundPosition;

            // If player is hiding and close, force unhide
            if (playerHiding != null && playerHiding.IsHiding() && distance < 3f)
            {
                playerHiding.ForceUnhide(); // new method you’ll add to unhide from AI
            }

            currentState = State.Investigate;
            agent.SetDestination(lastHeardPosition);
        }

    }


    void OnDestroy()
    {
        GameEvents.OnSoundEmitted -= HearSound;
    }

}
