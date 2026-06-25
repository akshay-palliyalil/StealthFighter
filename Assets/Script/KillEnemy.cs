using UnityEngine;

public class KillEnemy : MonoBehaviour
{
    public GameObject enemySprite;



    private void Start()
    {
        enemySprite.SetActive(true);
    }
   /* private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Kill"))
        {
            Debug.Log("Player collided with an enemy, sprite disabled!");
            Invoke("EnemyDie", 0.05f); // Delay to allow for collision response
            // Optionally, you can also handle player damage here
            // collision.gameObject.GetComponent<PlayerHealth>().TakeDamage();

        }
    }*/

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Kill"))
        {
            Debug.Log("Player collided with an enemy, sprite disabled!");
            Invoke("EnemyDie", 0.05f); 
            SpawnEnemy.Instance.enemieGameobject.Remove(enemySprite);
        }
    }

    private void EnemyDie()
    {
        enemySprite.SetActive(false);
        ScoreManager.Instance.AddScore(5);
        ScoreManager.Instance.BestScore();
    }

}
