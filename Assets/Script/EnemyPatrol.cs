//using UnityEngine;
//using static UnityEngine.InputManagerEntry;

//public class EnemyPatrol : MonoBehaviour
//{
//    [Header("Patrol Settings")]
//    public Transform[] patrolPoints;
//    public float patrolSpeed = 2f;
//    [Header("Chase Settings")]
//    public float chaseSpeed = 3.5f;
//    public float visionRange = 5f;
//    private int currentPointIndex = 0;
//    private Transform player;
//    private bool isChasing = false;
//    void Update()
//    {

//        if (isChasing)
//            ChasePlayer();
//        else
//        {
//            Patrol();
//            DetectPlayerByTag();
//        }
//    }
//    void Patrol()
//    {
//        Transform targetPoint = patrolPoints[currentPointIndex];
//        MoveTowards(targetPoint.position, patrolSpeed);
//        if (Vector2.Distance(transform.position, targetPoint.position) < 0.1f)
//            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
//    }
//    void DetectPlayerByTag()
//    {

//        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, visionRange);
//        foreach (Collider2D hit in hits)
//        {
//            if (hit.CompareTag("Player"))
//            {
//                player = hit.transform;
//                isChasing = true;
//                break;
//            }
//        }
//    }
//    void ChasePlayer()
//    {
//        if (player == null)
//        {
//            isChasing = false;
//            return;
//        }
//        MoveTowards(player.position, chaseSpeed);

//        if (Vector2.Distance(transform.position, player.position) > visionRange * 1.5f)
//        {
//            isChasing = false;
//            player = null;
//        }
//    }
//    void MoveTowards(Vector2 target, float speed)
//    {
//        Vector2 direction = (target - (Vector2)transform.position).normalized;
//        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);


//        transform.up = direction;
//    }
//    void OnDrawGizmosSelected()
//    {

//        Gizmos.color = Color.red;
//        Gizmos.DrawWireSphere(transform.position, visionRange);
//    }


//    public class EnemyShoting : MonoBehaviour

//    {
//        [Header("Shooting")]
//        public GameObject bulletPrefab;
//        public Transform firePoint;
//        public float shootCooldown = 1f;
//        private float shootTimer = 0f;

//        [Header("Vision")]
//        public float viewDistance = 10f;
//        public float viewAngle = 90f;
//        public Transform player;

//        void Update()
//        {
//            if (player == null) return;

//            Vector2 toPlayer = (player.position - transform.position).normalized;
//            float distance = Vector2.Distance(transform.position, player.position);


//            float dot = Vector2.Dot(transform.up, toPlayer);
//            float threshold = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);

//            if (distance <= viewDistance && dot >= threshold)
//            {
//                shootTimer -= Time.deltaTime;
//                if (shootTimer <= 0f)
//                {
//                    Shoot(toPlayer);
//                    shootTimer = shootCooldown;
//                }
//            }
//        }

//        void Shoot(Vector2 direction)
//        {
//            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
//            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * 10f;

//            // Optional: rotate bullet to face direction
//            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
//            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
//        }

//        void OnDrawGizmosSelected()
//        {
//            if (player == null) return;

//            Gizmos.color = Color.yellow;
//            Gizmos.DrawWireSphere(transform.position, viewDistance);

//            float halfAngle = viewAngle / 2f;
//            Vector3 left = Quaternion.Euler(0, 0, -halfAngle) * transform.up;
//            Vector3 right = Quaternion.Euler(0, 0, halfAngle) * transform.up;

//            Gizmos.color = Color.blue;
//            Gizmos.DrawRay(transform.position, left * viewDistance);
//            Gizmos.DrawRay(transform.position, right * viewDistance);

//            Gizmos.color = Color.green;
//            Gizmos.DrawLine(transform.position, player.position);
//        }
//    }
//}
//using UnityEngine;

//public class EnemyShoting : MonoBehaviour

//{
//    [Header("Shooting")]
//    public GameObject bulletPrefab;
//    public Transform firePoint;
//    public float shootCooldown = 2f;
//    public int burstCount = 3;
//    public float burstInterval = 0.2f;
//    private float shootTimer = 0f;

//    [Header("Vision")]
//    public float viewDistance = 8f;
//    public float viewAngle = 120f;
//    public Transform player;

//    private bool isBursting = false;

//    void Update()
//    {
//        if (player == null || isBursting) return;

//        Vector2 toPlayer = (player.position - transform.position).normalized;
//        float distance = Vector2.Distance(transform.position, player.position);
//        float dot = Vector2.Dot(transform.up, toPlayer);
//        float threshold = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);

//        if (distance <= viewDistance && dot >= threshold)
//        {
//            shootTimer -= Time.deltaTime;
//            if (shootTimer <= 0f)
//            {
//                StartCoroutine(BurstShoot(toPlayer));
//                shootTimer = shootCooldown;
//            }
//        }
//    }

//    System.Collections.IEnumerator BurstShoot(Vector2 direction)
//    {
//        isBursting = true;

//        for (int i = 0; i < burstCount; i++)
//        {
//            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
//            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * 7f;

//            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
//            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

//            yield return new WaitForSeconds(burstInterval);
//        }

//        isBursting = false;
//    }

//    void OnDrawGizmosSelected()
//    {
//        if (player == null) return;

//        Gizmos.color = Color.yellow;
//        Gizmos.DrawWireSphere(transform.position, viewDistance);

//        float halfAngle = viewAngle / 2f;
//        Vector3 left = Quaternion.Euler(0, 0, -halfAngle) * transform.up;
//        Vector3 right = Quaternion.Euler(0, 0, halfAngle) * transform.up;

//        Gizmos.color = Color.blue;
//        Gizmos.DrawRay(transform.position, left * viewDistance);
//        Gizmos.DrawRay(transform.position, right * viewDistance);

//        Gizmos.color = Color.green;
//        Gizmos.DrawLine(transform.position, player.position);
//    }
//}





















