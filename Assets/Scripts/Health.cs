using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHp = 100;
    int hp;
    public UnityEvent onDeath;
    public UnityEvent<int> onHit;
    void Awake() { hp = maxHp; }

    public void TakeDamage(int d)
    {
        if (d <= 0) return;
        hp -= d;
        hp = Mathf.Max(0, hp);
        onHit?.Invoke(hp);
        if (hp == 0) onDeath?.Invoke();
    }

    public int CurrentHP() => hp;
}