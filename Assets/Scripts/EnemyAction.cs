using UnityEngine;

public enum EnemyAction { None, Shoot, ShieldOn }

[RequireComponent(typeof(EnemyController))]
public class EnemyPattern : MonoBehaviour
{
    public BeatManager beatManager;
    public int patternLength = 4;
    public EnemyAction[] pattern;
    public float shieldDurationBeats = 1f;

    EnemyController enemy;

    void Start()
    {
        enemy = GetComponent<EnemyController>();
        if (pattern == null || pattern.Length != patternLength)
        {
            pattern = new EnemyAction[patternLength];
            for (int i = 0; i < patternLength; i++) pattern[i] = EnemyAction.None;
        }
        if (beatManager == null) Debug.LogError("BeatManager not assigned to EnemyPattern");
        beatManager.OnBeat += HandleBeat;
    }

    void HandleBeat(int beatIndex, int beatInBar)
    {
        int idx = (beatInBar - 1) % patternLength;
        var action = pattern[idx];
        if (action == EnemyAction.Shoot) enemy.Shoot();
        else if (action == EnemyAction.ShieldOn)
        {
            float seconds = shieldDurationBeats * (float)beatManager.GetSecPerBeat();
            enemy.EnableShield(seconds);
        }
    }

    void OnDestroy() => beatManager.OnBeat -= HandleBeat;
}