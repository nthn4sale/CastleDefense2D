using UnityEngine;

/// <summary>
/// Stats of one unit type (player or enemy).
/// Create more with: Right click > Create > Castle Defense > Unit Data.
/// </summary>
[CreateAssetMenu(menuName = "Castle Defense/Unit Data", fileName = "NewUnit")]
public class UnitData : ScriptableObject
{
    [Header("Look")]
    public string displayName = "Unit";
    public Sprite sprite;
    [Tooltip("Tick this if your sprite is drawn facing right. It is flipped automatically for each side.")]
    public bool spriteFacesRight = true;
    [Tooltip("Height in world units; the sprite is scaled to fit.")]
    public float height = 1f;
    [Tooltip("Body width in world units, used for distance/range checks.")]
    public float width = 0.7f;

    [Header("Main stats")]
    public int maxHealth = 100;
    public int damage = 10;
    [Tooltip("Seconds between attacks.")]
    public float attackInterval = 1f;
    [Tooltip("Distance between bodies needed to attack.")]
    public float range = 0.5f;
    public float moveSpeed = 1.5f;

    [Header("Recruitment (player only)")]
    public int cost = 50;
    [Tooltip("Seconds before this unit can be recruited again.")]
    public float spawnCooldown = 2f;

    [Header("Ranged (optional)")]
    [Tooltip("If set, attacks shoot this projectile instead of hitting instantly.")]
    public Sprite projectileSprite;
    public float projectileSpeed = 12f;
}
