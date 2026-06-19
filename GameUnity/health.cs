using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    //public System.Action<float, float> OnHealthChanged; // Для UI

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"Получено урона: {damage}. Осталось здоровья: {currentHealth}");

        //OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Герой умер!");
        // Варианты реакции:
        // Destroy(gameObject); // Уничтожить героя
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Перезагрузить сцену
        //StartCoroutine(DeathAnimation()); // Анимация смерти
    }
}
