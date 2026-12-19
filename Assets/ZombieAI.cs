using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform[] patrolPoints;
    public Transform player;

    public float detectionRange = 12f;
    public float attackRange = 1.5f;

    private int currentPoint = 0;
    private bool chasingPlayer = false;

    public float loseSightDuration = 3f;
    private float loseSightTimer = 0f;

    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 4f;

    private Animator anim;

    public AudioClip detectSound;

    private AudioSource audioSource;
    private bool hasPlayedDetectSound = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPoint].position);
        }
    }

    void Update()
    {
        float distanceToPlayer =
            Vector3.Distance(transform.position, player.position);

        // animations
        anim.SetFloat("Speed", agent.velocity.magnitude);

        // when the zombie detect player
        if (distanceToPlayer < detectionRange)
        {
            if (!chasingPlayer && detectSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(detectSound);
            }

            chasingPlayer = true;
            loseSightTimer = 0f;
        }
        else if (chasingPlayer)
        {
            loseSightTimer += Time.deltaTime;

            if (loseSightTimer >= loseSightDuration)
            {
                chasingPlayer = false;

                if (patrolPoints.Length > 0)
                {
                    agent.SetDestination(patrolPoints[currentPoint].position);
                }
            }
        }

        // chases player
        if (chasingPlayer)
        {
            agent.speed = chaseSpeed;

            agent.SetDestination(player.position);

            if (distanceToPlayer < attackRange)
            {
                agent.isStopped = true;

                FindFirstObjectByType<GameManager>().Fail();
            }
            else
            {
                agent.isStopped = false;
            }

            return;
        }

        // patrol
        agent.speed = patrolSpeed;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPatrolPoint();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        currentPoint = (currentPoint + 1) % patrolPoints.Length;
        agent.SetDestination(patrolPoints[currentPoint].position);
    }
}