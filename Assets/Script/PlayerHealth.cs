using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : Singleton<PlayerHealth>
{
    public int maxHealth = 5;
    public int currentHealth;

    public SpriteRenderer playerSprite;
    public GameObject canvas;
    public Image healthBarImage;
    public AudioSource audioSource;
    public AudioClip damageSound;
    public float lerpSpeed = 5f;

    private void Start()
    {
        currentHealth = maxHealth;
        canvas.SetActive(false);
    }

    private void Update()
    {
        float targetFill = (float)currentHealth / maxHealth;
        healthBarImage.fillAmount = Mathf.Lerp(healthBarImage.fillAmount, targetFill, Time.deltaTime * lerpSpeed);

    }

    public void TakeDamage()
    {
        currentHealth--;
        audioSource.PlayOneShot(damageSound);

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdatePlayerSpriteColor();
        UpdateHealthBarColor();

        if (currentHealth <= 0)
        {
            Die();
        }
    }


    void UpdatePlayerSpriteColor()
    {
        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent <= 0.2f)
        {
            playerSprite.color = new Color(231f / 255f, 36f / 255f, 36f / 255f, 1f); 
        }
        else
        {
            playerSprite.color = new Color(214f / 255f, 104f / 255f, 104f / 255f, 1f);
        }
    }

    void UpdateHealthBarColor()
    {
        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent <= 0.2f)
        {
            healthBarImage.color = Color.red;
        }
        else if (healthPercent <= 0.4f)
        {
            healthBarImage.color = new Color(1f, 0.624f, 0f); 
        }
        else
        {
            healthBarImage.color = Color.green; 
        }
    }

    public void Die()
    {
        Debug.Log("Player Died");
        healthBarImage.fillAmount = 0f; 
        gameObject.SetActive(false);
        canvas.SetActive(true);
        Time.timeScale = 0f;
    }


    public void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
