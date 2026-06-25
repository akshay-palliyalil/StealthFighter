using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.AI;

public class Movement : MonoBehaviour
{
    private NavMeshAgent agent;
    public AudioSource audioSource;
    public AudioClip moveSound;
    private void Start()
    {
        Time.timeScale = 1f;
        Application.targetFrameRate = 60; // Set target frame rate to 60 FPS
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
       
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0f; 
            audioSource.PlayOneShot(moveSound);

            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("box"))
            {
              
                Debug.Log("Clicked on a box, no movement allowed!");
                return; 
            }

          
            agent.SetDestination(mouseWorldPos);

           
            Vector2 direction = (mouseWorldPos - transform.position).normalized;
            float absX = Mathf.Abs(direction.x);
            float absY = Mathf.Abs(direction.y);

           
            if (absX > absY)
            {
                if (direction.x > 0)
                    transform.rotation = Quaternion.Euler(0, 0, -90);
                else
                    transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                if (direction.y > 0)
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                else
                    transform.rotation = Quaternion.Euler(0, 0, 180);
            }
        }
    }


  
}

