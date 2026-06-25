using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : Singleton<SpawnEnemy>
{
    public GameObject enemyPrefab;
    public float timeIntervel = 2f;
    public AnimationCurve spawnCurve;
    public List<GameObject> enemieGameobject = new List<GameObject>();
    public Transform[] spawnPoint;

    [Header("Patrol Object Assignment")]
    public GameObject[] patrolObjects; // assign these in order

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeIntervel);

            for (int i = 0; i < spawnPoint.Length; i++)
            {
                if (spawnPoint[i] != null)
                {
                    Vector3 spawnPosition = spawnPoint[i].position;

                    GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
                    enemy.SetActive(true);
                    enemieGameobject.Add(enemy);

                    EnemyController controller = enemy.GetComponent<EnemyController>();
                    if (controller != null)
                    {
                        if (i < patrolObjects.Length && patrolObjects[i] != null)
                        {
                            controller.patrolObjects = new GameObject[] { patrolObjects[i] };
                        }
                        else
                        {
                            Debug.LogWarning($"No patrol object assigned for spawn point index {i}.");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("Spawn point is not assigned in the inspector.");
                }
            }
        }
    }

    private void Update()
    {
        timeIntervel = spawnCurve.Evaluate(Time.time);

        if (enemieGameobject.Count >= 10)
        {
            PlayerHealth.Instance.TakeDamage();
        }
    }
}
