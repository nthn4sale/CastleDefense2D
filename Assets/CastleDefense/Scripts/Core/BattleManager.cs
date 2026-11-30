using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The match: economy, recruiting, unit registry/targeting, pause and game over.
/// </summary>
public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Bases")]
    public Castle playerCastle; // right side
    public Castle enemyCastle;  // left side

    [Header("Lane")]
    public float laneY = -1.6f;
    public float laneJitter = 0.15f;

    [Header("Economy (index 0 = level 1)")]
    public float startingMoney = 50f;
    public int[] maxMoney = { 250, 400, 600, 850, 1150, 1500 };
    public float[] incomePerSecond = { 12, 18, 25, 33, 42, 52 };
    [Tooltip("Cost to upgrade FROM this level to the next (one fewer entry than levels).")]
    public int[] upgradeCost = { 100, 250, 450, 700, 1000 };

    public float Money { get; private set; }
    public int EconomyLevel { get; private set; }          // 0-based
    public int MaxMoney => maxMoney[EconomyLevel];
    public float Income => incomePerSecond[EconomyLevel];
    public bool CanUpgradeEconomy => EconomyLevel < maxMoney.Length - 1;
    public int EconomyUpgradeCost => CanUpgradeEconomy ? upgradeCost[EconomyLevel] : 0;

    public bool IsOver { get; private set; }
    public bool Victory { get; private set; }
    public bool IsPaused { get; private set; }

    public event Action<bool> BattleEnded; // true = player won

    readonly List<Unit> playerUnits = new List<Unit>();
    readonly List<Unit> enemyUnits = new List<Unit>();

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Money = startingMoney;
    }

    void Start()
    {
        playerCastle.Destroyed += OnCastleDestroyed;
        enemyCastle.Destroyed += OnCastleDestroyed;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (IsOver) return;
        Money = Mathf.Min(MaxMoney, Money + Income * Time.deltaTime);
    }

    // ---------------- economy ----------------

    public bool CanAfford(int amount) => Money >= amount;

    bool TrySpend(int amount)
    {
        if (IsOver || IsPaused || Money < amount) return false;
        Money -= amount;
        return true;
    }

    public bool TryUpgradeEconomy()
    {
        if (!CanUpgradeEconomy || !TrySpend(EconomyUpgradeCost)) return false;
        EconomyLevel++;
        AudioManager.PlayUpgrade();
        return true;
    }

    /// <summary>Player recruit: pays the unit's cost and spawns it. Cooldown is handled by the card.</summary>
    public bool TryRecruit(UnitData data)
    {
        if (data == null || !TrySpend(data.cost)) return false;
        Spawn(data, Team.Player);
        AudioManager.PlaySpawn();
        return true;
    }

    // ---------------- units ----------------

    public Unit Spawn(UnitData data, Team team)
    {
        if (IsOver || data == null) return null;
        var castle = team == Team.Player ? playerCastle : enemyCastle;
        float dir = team == Team.Player ? -1f : 1f;
        var pos = new Vector3(castle.X + dir * castle.halfWidth * 0.6f,
                              laneY + UnityEngine.Random.Range(-laneJitter, laneJitter), 0f);
        var go = new GameObject(data.displayName);
        go.transform.position = pos;
        var unit = go.AddComponent<Unit>();
        unit.Init(data, team);
        return unit;
    }

    public void Register(Unit u) { var l = ListFor(u.Team); if (!l.Contains(u)) l.Add(u); }
    public void Unregister(Unit u) => ListFor(u.Team).Remove(u);
    public IReadOnlyList<Unit> UnitsOf(Team team) => ListFor(team);
    List<Unit> ListFor(Team team) => team == Team.Player ? playerUnits : enemyUnits;

    /// <summary>Space between the attacker's front and the target's body (negative = overlapping).</summary>
    static float Gap(Unit from, IDamageable t) => (t.X - from.X) * from.Dir - t.HalfWidth - from.HalfWidth;

    static bool InRange(Unit from, IDamageable t)
    {
        if (t == null || !t.IsAlive) return false;
        if ((t.X - from.X) * from.Dir < -0.3f) return false; // behind us
        return Gap(from, t) <= from.Data.range;
    }

    /// <summary>Closest enemy unit in range, otherwise the enemy castle if in range, otherwise null.</summary>
    public IDamageable FindClosestTarget(Unit from)
    {
        IDamageable best = null;
        float bestGap = float.MaxValue;
        foreach (var u in ListFor(from.Team == Team.Player ? Team.Enemy : Team.Player))
        {
            if (!InRange(from, u)) continue;
            float g = Gap(from, u);
            if (g < bestGap) { bestGap = g; best = u; }
        }
        if (best != null) return best;
        var castle = from.Team == Team.Player ? enemyCastle : playerCastle;
        return InRange(from, castle) ? castle : null;
    }

    // ---------------- flow ----------------

    public void SetPaused(bool paused)
    {
        if (IsOver) return;
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    void OnCastleDestroyed(Castle c)
    {
        if (IsOver) return;
        IsOver = true;
        IsPaused = false;
        Time.timeScale = 1f;
        Victory = c.Team == Team.Enemy;
        if (Victory) AudioManager.PlayVictory(); else AudioManager.PlayDefeat();
        BattleEnded?.Invoke(Victory);
    }
}
