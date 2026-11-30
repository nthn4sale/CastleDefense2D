using UnityEngine;

/// <summary>
/// Walks toward the enemy base. When an enemy (unit or castle) is in range it
/// stops and attacks every attackInterval seconds until nothing is in range,
/// then keeps walking. Removed from the screen when its HP reaches 0.
/// </summary>
public class Unit : MonoBehaviour, IDamageable
{
    public UnitData Data { get; private set; }
    public Team Team { get; private set; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;
    public float X => transform.position.x;
    public float HalfWidth => Data.width * 0.5f;
    /// <summary>-1 = walks left (player), +1 = walks right (enemy).</summary>
    public float Dir => Team == Team.Player ? -1f : 1f;

    float attackTimer;
    bool walking;
    float animTime, lungeTimer, flashTimer;
    SpriteRenderer sr;
    Transform visual;
    Vector3 visualBase;

    public void Init(UnitData data, Team team)
    {
        Data = data;
        Team = team;
        Health = data.maxHealth;
        attackTimer = 0.25f;

        visual = new GameObject("Visual").transform;
        visual.SetParent(transform, false);
        sr = visual.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = data.sprite;
        bool shouldFaceRight = Dir > 0f;
        sr.flipX = shouldFaceRight != data.spriteFacesRight;
        sr.sortingOrder = 500 - Mathf.RoundToInt(transform.position.y * 100f);

        if (data.sprite != null)
        {
            // scale to the wanted height and stand the sprite's bottom on our position
            float s = data.height / data.sprite.bounds.size.y;
            visual.localScale = new Vector3(s, s, 1f);
            visualBase = new Vector3(0f, -data.sprite.bounds.min.y * s, 0f);
            visual.localPosition = visualBase;
        }

        animTime = Random.value * 10f;
        BattleManager.Instance.Register(this);
    }

    void Update()
    {
        var bm = BattleManager.Instance;
        float dt = Time.deltaTime;
        animTime += dt;

        if (bm == null || bm.IsOver)
        {
            walking = false;
            Animate(dt);
            return;
        }

        attackTimer -= dt;
        var target = bm.FindClosestTarget(this);
        if (target != null)
        {
            walking = false;
            if (attackTimer <= 0f)
            {
                Attack(target);
                attackTimer = Data.attackInterval;
            }
        }
        else
        {
            walking = true;
            attackTimer = Mathf.Max(attackTimer, 0.25f); // small wind-up when meeting a new enemy
            transform.position += Vector3.right * (Dir * Data.moveSpeed * dt);
        }
        Animate(dt);
    }

    void Attack(IDamageable target)
    {
        lungeTimer = 0.2f;
        if (Data.projectileSprite != null)
        {
            var from = transform.position + new Vector3(Dir * HalfWidth, Data.height * 0.6f, 0f);
            Projectile.Fire(Data.projectileSprite, from, target, Data.damage, Data.projectileSpeed);
        }
        else
        {
            target.TakeDamage(Data.damage);
            AudioManager.PlayHit();
        }
    }

    void Animate(float dt)
    {
        if (visual == null) return;
        float bob = walking ? Mathf.Abs(Mathf.Sin(animTime * 12f)) * 0.07f : 0f;
        float lunge = 0f;
        if (lungeTimer > 0f)
        {
            lungeTimer -= dt;
            lunge = Mathf.Sin((1f - lungeTimer / 0.2f) * Mathf.PI) * 0.2f;
        }
        visual.localPosition = visualBase + new Vector3(lunge * Dir, bob, 0f);

        if (flashTimer > 0f) flashTimer -= dt;
        sr.color = flashTimer > 0f ? new Color(1f, 0.45f, 0.45f) : Color.white;
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive) return;
        Health = Mathf.Max(0, Health - amount);
        flashTimer = 0.1f;
        if (Health <= 0)
        {
            BattleManager.Instance.Unregister(this);
            Destroy(gameObject); // simply removed from the screen
        }
    }

    void OnDestroy()
    {
        if (BattleManager.Instance != null) BattleManager.Instance.Unregister(this);
    }
}
