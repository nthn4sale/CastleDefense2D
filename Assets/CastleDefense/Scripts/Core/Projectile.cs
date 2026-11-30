using UnityEngine;

/// <summary>Arrow/bolt shot by ranged units. Deals damage when it reaches its target.</summary>
public class Projectile : MonoBehaviour
{
    IDamageable target;
    MonoBehaviour targetObject;
    int damage;
    float speed;
    Vector3 aimPoint;

    public static void Fire(Sprite sprite, Vector3 from, IDamageable target, int damage, float speed)
    {
        var go = new GameObject("Projectile");
        go.transform.position = from;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; // drawn pointing right; rotated toward the target
        sr.sortingOrder = 1500;
        var p = go.AddComponent<Projectile>();
        p.target = target;
        p.targetObject = target as MonoBehaviour;
        p.damage = damage;
        p.speed = speed;
        p.UpdateAim();
    }

    void UpdateAim()
    {
        if (targetObject != null && target.IsAlive)
        {
            aimPoint = new Vector3(target.X, transform.position.y, 0f); // flies straight along the lane
        }
    }

    void Update()
    {
        UpdateAim();
        var pos = transform.position;
        var delta = aimPoint - pos;
        float step = speed * Time.deltaTime;

        if (delta.magnitude <= step + 0.05f || (target is Castle c && Mathf.Abs(pos.x - c.X) <= c.HalfWidth))
        {
            if (targetObject != null && target.IsAlive)
            {
                target.TakeDamage(damage);
                AudioManager.PlayHit();
            }
            Destroy(gameObject);
            return;
        }

        transform.position = pos + delta.normalized * step;
        transform.rotation = Quaternion.Euler(0f, 0f, delta.x >= 0f ? 0f : 180f);
    }
}
