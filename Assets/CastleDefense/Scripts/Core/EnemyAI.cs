using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// AI spawner for the single match. The weakest enemy is available from the start
/// and spawns often; stronger enemies unlock over time and spawn less often.
/// All intervals slowly get shorter as the match goes on.
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        public UnitData unit;
        [Tooltip("Seconds into the match before this enemy starts spawning.")]
        public float unlockAtSecond = 0f;
        [Tooltip("Seconds between spawns.")]
        public float interval = 5f;
        [Range(0f, 0.5f)] public float randomness = 0.2f;

        [NonSerialized] public bool unlocked;
        [NonSerialized] public float timer;
    }

    public List<Entry> entries = new List<Entry>();
    [Tooltip("How much faster all intervals get per minute (0.1 = 10%).")]
    public float speedUpPerMinute = 0.1f;
    [Tooltip("Intervals never go below this fraction of their base value.")]
    public float minIntervalMultiplier = 0.45f;

    public float Elapsed { get; private set; }
    public event Action<UnitData> EnemyUnlocked;

    void Update()
    {
        var bm = BattleManager.Instance;
        if (bm == null || bm.IsOver) return;

        Elapsed += Time.deltaTime;
        float mult = Mathf.Max(minIntervalMultiplier, 1f - speedUpPerMinute * Elapsed / 60f);

        foreach (var e in entries)
        {
            if (e.unit == null) continue;
            if (!e.unlocked)
            {
                if (Elapsed < e.unlockAtSecond) continue;
                e.unlocked = true;
                e.timer = e.unlockAtSecond <= 0f ? 2f : 0.5f; // first spawn comes quickly
                if (e.unlockAtSecond > 0f) EnemyUnlocked?.Invoke(e.unit);
            }

            e.timer -= Time.deltaTime;
            if (e.timer <= 0f)
            {
                bm.Spawn(e.unit, Team.Enemy);
                e.timer = e.interval * mult * UnityEngine.Random.Range(1f - e.randomness, 1f + e.randomness);
            }
        }
    }
}
