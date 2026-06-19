using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int health = 3;
    private Animator animator;
    private bool isDead = false;

    private static readonly int DieHash = Animator.StringToHash("Die");

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        animator.SetTrigger(DieHash);

        GetComponent<Collider2D>().enabled = false;

        float deathAnimationLength = 1.5f;
        Destroy(gameObject, deathAnimationLength);
    }
}