using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyController : MonoBehaviour
{
    [Header("Patrol Settings")]
    public GameObject[] patrolObjects; // Use GameObjects that contain the children as patrol points
    public float patrolSpeed = 2f;

    [Header("Chase Settings")]
    public float chaseSpeed = 3.5f;
    public float visionRange = 5f;

    [Range(0, 360)]
    public float fieldOfViewAngle = 90f;

    public LayerMask playerLayer;

    private List<Transform> patrolPoints = new List<Transform>();
    private int currentPointIndex = 0;
    private Transform player;
    private bool isChasing = false;
    public GameObject enemySprite;

    void Start()
    {
        // Populate patrolPoints from children of patrolObjects
        patrolPoints.Clear();

        foreach (GameObject obj in patrolObjects)
        {
            foreach (Transform child in obj.transform)
            {
                patrolPoints.Add(child);
            }
        }
    }

    void Update()
    {
        if (isChasing)
            ChasePlayer();
        else
        {
            Patrol();
            DetectPlayerByTag();
        }
    }

    void Patrol()
    {
        if (patrolPoints.Count == 0) return;

        Transform targetPoint = patrolPoints[currentPointIndex];
        MoveTowards(targetPoint.position, patrolSpeed);

        if (Vector2.Distance(transform.position, targetPoint.position) < 0.1f)
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Count;
    }

    void DetectPlayerByTag()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, visionRange, playerLayer);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Vector2 directionToPlayer = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                Vector2 forward = transform.up; // Ensure your enemy's forward is 'up'

                float dot = Vector2.Dot(forward, directionToPlayer);
                float angleThreshold = Mathf.Cos(fieldOfViewAngle * 0.5f * Mathf.Deg2Rad);

                if (dot > angleThreshold)
                {
                    // Raycast for line of sight
                    RaycastHit2D rayHit = Physics2D.Raycast(transform.position, directionToPlayer, visionRange, playerLayer);
                    if (rayHit.collider != null && rayHit.collider.CompareTag("Player"))
                    {
                        player = hit.transform;
                        isChasing = true;
                        break;
                    }
                }
            }
        }
    }

    void ChasePlayer()
    {
        if (player == null)
        {
            isChasing = false;
            return;
        }

        MoveTowards(player.position, chaseSpeed);

        // Stop chasing if player is too far
        if (Vector2.Distance(transform.position, player.position) > visionRange * 1.5f)
        {
            isChasing = false;
            player = null;
        }
    }

    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.up = direction; // Align enemy to face direction
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Vector3 forward = transform.up;
        float halfAngle = fieldOfViewAngle * 0.5f;

        Vector3 leftBoundary = Quaternion.Euler(0, 0, -halfAngle) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0, 0, halfAngle) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * visionRange);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * visionRange);
    }
}
