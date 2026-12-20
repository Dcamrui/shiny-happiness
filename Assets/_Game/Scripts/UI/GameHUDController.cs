using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// HUD de los niveles (GDD 7.3):
//  - Vidas de Chilly con iconos (arriba a la izquierda).
//  - Temporizador del nivel (debajo de las vidas).
//  - Barra de vida del enemigo (abajo en el centro).
//  - Texto de fase / indicaciones (OSD).
// Los campos de texto antiguos (healthText, enemyHealthText) siguen
// funcionando si se dejan asignados, pero ya no son necesarios.
public class GameHUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemyHealth enemyHealth;

    [Header("Vidas del jugador")]
    [Tooltip("Un Image por vida, en orden de izquierda a derecha.")]
    [SerializeField] private Image[] iconosVida;
    [SerializeField] private Sprite spriteVidaLlena;
    [Tooltip("Si se deja vacío, la vida perdida se ve semitransparente.")]
    [SerializeField] private Sprite spriteVidaVacia;
    [SerializeField, Range(0f, 1f)] private float alphaVidaPerdida = 0.3f;

    [Header("Barra de vida del enemigo")]
    [Tooltip("Image con Image Type = Filled, Fill Method = Horizontal.")]
    [SerializeField] private Image barraVidaEnemigo;
    [Tooltip("Opcional: segunda barra detrás (blanca) que baja más despacio.")]
    [SerializeField] private Image barraRetraso;
    [SerializeField] private float velocidadBarra = 1.5f;
    [SerializeField] private float velocidadRetraso = 0.4f;
    [Tooltip("Opcional: el color de la barra cambia según la vida (derecha = llena).")]
    [SerializeField] private bool usarGradiente = false;
    [SerializeField] private Gradient colorSegunVida;

    [Header("Textos")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private string prefijoTiempo = "";
    [SerializeField] private TMP_Text phaseText;
    [Tooltip("Antiguo: 'VIDA: 3 / 3'. Dejar vacío si se usan iconos.")]
    [SerializeField] private TMP_Text healthText;
    [Tooltip("Antiguo: 'ENEMIGO: 80 / 100'. Dejar vacío si se usa la barra.")]
    [SerializeField] private TMP_Text enemyHealthText;

    [Header("Animación al perder vida")]
    [SerializeField] private float escalaGolpe = 1.4f;
    [SerializeField] private float duracionGolpe = 0.25f;

    private float elapsedTime;
    private int vidaMostrada = -1;
    private float rellenoActual = 1f;
    private float rellenoRetraso = 1f;

    private void Start()
    {
        elapsedTime = 0f;

        UpdateHealthDisplay();
        UpdateEnemyHealthDisplay(true);
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (playerHealth != null && !playerHealth.IsDead)
        {
            elapsedTime += Time.deltaTime;
        }

        UpdateHealthDisplay();
        UpdateEnemyHealthDisplay(false);
        UpdateTimerDisplay();
    }

    // --------------------------------------------------
    // VIDAS
    // --------------------------------------------------

    private void UpdateHealthDisplay()
    {
        if (playerHealth == null)
            return;

        int vida = playerHealth.CurrentHealth;

        if (healthText != null)
        {
            healthText.text =
                "VIDA: " + vida + " / " + playerHealth.MaxHealth;
        }

        if (vida == vidaMostrada)
            return;

        // Animar el icono de la vida que se acaba de perder.
        if (vidaMostrada > vida && iconosVida != null)
        {
            for (int i = vida; i < vidaMostrada && i < iconosVida.Length; i++)
            {
                if (iconosVida[i] != null)
                    StartCoroutine(Golpe(iconosVida[i].transform));
            }
        }

        vidaMostrada = vida;

        if (iconosVida == null)
            return;

        for (int i = 0; i < iconosVida.Length; i++)
        {
            Image icono = iconosVida[i];

            if (icono == null)
                continue;

            bool llena = i < vida;

            if (spriteVidaVacia != null)
            {
                icono.sprite = llena ? spriteVidaLlena : spriteVidaVacia;
                icono.color = Color.white;
            }
            else
            {
                if (spriteVidaLlena != null)
                    icono.sprite = spriteVidaLlena;

                Color c = icono.color;
                c.a = llena ? 1f : alphaVidaPerdida;
                icono.color = c;
            }
        }
    }

    private IEnumerator Golpe(Transform icono)
    {
        float tiempo = 0f;

        while (tiempo < duracionGolpe)
        {
            tiempo += Time.unscaledDeltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(tiempo / duracionGolpe) * Mathf.PI);
            icono.localScale = Vector3.one * Mathf.Lerp(1f, escalaGolpe, k);
            yield return null;
        }

        icono.localScale = Vector3.one;
    }

    // --------------------------------------------------
    // VIDA DEL ENEMIGO
    // --------------------------------------------------

    private float ObjetivoBarra()
    {
        if (enemyHealth == null || enemyHealth.MaxHealth <= 0)
            return 1f;

        return (float)enemyHealth.CurrentHealth / enemyHealth.MaxHealth;
    }

    private void UpdateEnemyHealthDisplay(bool inmediato)
    {
        if (enemyHealth == null)
            return;

        if (enemyHealthText != null)
        {
            enemyHealthText.text =
                "ENEMIGO: " + enemyHealth.CurrentHealth +
                " / " + enemyHealth.MaxHealth;
        }

        float objetivo = ObjetivoBarra();

        // Tiempo sin escalar: la barra baja aunque el juego esté
        // congelado durante el minijuego.
        float dt = Time.unscaledDeltaTime;

        if (inmediato)
        {
            rellenoActual = objetivo;
            rellenoRetraso = objetivo;
        }
        else
        {
            rellenoActual = Mathf.MoveTowards(
                rellenoActual, objetivo, velocidadBarra * dt);

            if (rellenoRetraso < rellenoActual)
                rellenoRetraso = rellenoActual;
            else
                rellenoRetraso = Mathf.MoveTowards(
                    rellenoRetraso, rellenoActual, velocidadRetraso * dt);
        }

        if (barraVidaEnemigo != null)
        {
            barraVidaEnemigo.fillAmount = rellenoActual;

            if (usarGradiente && colorSegunVida != null)
                barraVidaEnemigo.color = colorSegunVida.Evaluate(rellenoActual);
        }

        if (barraRetraso != null)
            barraRetraso.fillAmount = rellenoRetraso;
    }

    // --------------------------------------------------
    // TIEMPO Y FASE
    // --------------------------------------------------

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        timerText.text = prefijoTiempo + string.Format(
            "{0:00}:{1:00}",
            minutes,
            seconds
        );
    }

    public void SetPhaseText(string message)
    {
        if (phaseText != null)
        {
            phaseText.text = message;
        }
    }
}
