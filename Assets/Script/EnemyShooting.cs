using System;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 5f;
    public float fireRate = 0.2f;

    private float nextFireTime = 0f;

    [Header("Detection Settings")]
    [Range(0, 360)]
    public float viewAngle = 90f;
    public float detectionRange = 10f;
    public Transform player;

    private void Update()
    {
        if (Time.time >= nextFireTime && PlayerInSight())
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private bool PlayerInSight()
    {
        if (player == null) return false;

        Vector2 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > detectionRange) return false;

        Vector2 forward = firePoint.up; 
        float dot = Vector2.Dot(forward.normalized, toPlayer.normalized);
        float angleThreshold = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);

        return dot >= angleThreshold;
    }

    private void Shoot()
    {
        if (player == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 directionToPlayer = (player.position - firePoint.position).normalized;
            rb.linearVelocity = directionToPlayer * bulletSpeed;
        }
    }



    private void OnDrawGizmosSelected()
    {
        if (firePoint == null || player == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Vector3 forward = firePoint.up;
        float halfAngle = viewAngle * 0.5f;

        Vector3 leftBoundary = Quaternion.Euler(0, 0, -halfAngle) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0, 0, halfAngle) * forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * detectionRange);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * detectionRange);
    }
}
