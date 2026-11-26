using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    public float health;
    public float maxHealth;

    public Animator animator;

    public Image HealthBar;
    public TMP_Text HealthText;
    public bool isDead = false;

    public GameObject victoryPanel;

    private void Start()
    {
        victoryPanel.SetActive(false);
        health = maxHealth;
    }
    private void Update()
    {
        UpdateHealthBar();
    }
    public void Hurt(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            Death();
        }
        else
        {
            animator.Play("Hurt");
        }
    }
    public void ReturnToIdle()
    {
        animator.Play("Idle");
    }
    public void UpdateHealthBar()
    {
        HealthBar.fillAmount = health / maxHealth;
        HealthText.text = health.ToString();
    }
    public void Death()
    {
        isDead = true;
        animator.Play("Death");
        Destroy(gameObject, 2f);
    }
    public void SetVictoryPanel()
    {
        victoryPanel.SetActive(true);
    }
}
