using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    public BeatManager beatManager;
    public float timingWindow = 0.15f;
    public int baseDamage = 10;
    public float tempoMultiplier = 2f;
    public float shieldDurationSeconds = 1.0f;
    public KeyCode attackKey = KeyCode.Z;
    public KeyCode shieldKey = KeyCode.X;

    Health health;
    bool shieldActive;
    float shieldTimer;

    public RectTransform tempoIndicator;
    Color tempoNormal = Color.white;
    Color tempoActive = Color.yellow;
    float tempoFlashTime = 0.12f;
    float tempoFlashTimer = 0f;

    void Awake() => health = GetComponent<Health>();

    void Update()
    {
        if (Input.GetKeyDown(attackKey)) Attack();
        if (Input.GetKeyDown(shieldKey)) EnableShield(shieldDurationSeconds);

        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f) shieldActive = false;
        }

        if (tempoFlashTimer > 0f)
        {
            tempoFlashTimer -= Time.deltaTime;
            if (tempoIndicator != null)
            {
                var img = tempoIndicator.GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.color = Color.Lerp(tempoNormal, tempoActive, tempoFlashTimer / tempoFlashTime);
            }
        }
    }

    void Attack()
    {
        bool inTempo = beatManager != null && beatManager.IsInTimingWindow(timingWindow);
        int dmg = baseDamage;
        if (inTempo) dmg = Mathf.RoundToInt(dmg * tempoMultiplier);

        var enemy = FindObjectOfType<EnemyController>();
        if (enemy == null) return;

        if (enemy.IsShielded()) dmg = 0;

        enemy.GetComponent<Health>().TakeDamage(dmg);

        if (inTempo) FlashTempoIndicator();
    }

    void FlashTempoIndicator()
    {
        tempoFlashTimer = tempoFlashTime;
        if (tempoIndicator != null)
        {
            var img = tempoIndicator.GetComponent<UnityEngine.UI.Image>();
            if (img != null) img.color = tempoActive;
        }
    }

    public void EnableShield(float seconds)
    {
        shieldActive = true;
        shieldTimer = seconds;
    }

    public bool IsShielded() => shieldActive;

    public int ReduceIncomingDamage(int incoming)
    {
        return shieldActive ? 0 : incoming;
    }

    public int GetHP() => health.CurrentHP();
}