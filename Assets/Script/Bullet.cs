using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("hit the player");

            PlayerHealth health = collision.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage();
            }

             Destroy(gameObject); // Optionally destroy the bullet
        }
    }
    private void Update()
    {
        //transform.position += transform.up * Time.deltaTime * 10f; // Move the bullet forward  
    }
}