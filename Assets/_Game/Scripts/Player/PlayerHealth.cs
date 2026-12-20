using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    private void Start()
    {
        currentHealth = maxHealth;

        Debug.Log("Vida inicial: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("Jugador alcanzado. Vida restante: " + currentHealth);

        if (IsDead)
        {
            Die();
        }
        else if (currentHealth == 1)
        {
            SoundManager.Reproducir(Sonido.UnaVidaRestante);
        }
        else
        {
            SoundManager.Reproducir(Sonido.DanoJugador);
        }
    }

    private void Die()
    {
        Debug.Log("GAME OVER");
        SoundManager.Reproducir(Sonido.JugadorDerrotado);
    }
}
