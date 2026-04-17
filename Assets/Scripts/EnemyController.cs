using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyController : MonoBehaviour
{
    public Transform playerTransform;
    public Health health;
    bool shieldActive;
    float shieldTimer;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void Update()
    {
        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f) shieldActive = false;
        }
    }

    public void Shoot()
    {
        if (playerTransform == null) return;
        var player = playerTransform.GetComponent<PlayerController>();
        if (player == null) return;

        int dmg = 10;
        if (player.IsShielded()) dmg = player.ReduceIncomingDamage(dmg);
        player.GetComponent<Health>().TakeDamage(dmg);
    }

    public void EnableShield(float seconds)
    {
        shieldActive = true;
        shieldTimer = seconds;
    }

    public bool IsShielded() => shieldActive;

    public float GetShieldTimeLeft() => shieldActive ? shieldTimer : 0f;
}