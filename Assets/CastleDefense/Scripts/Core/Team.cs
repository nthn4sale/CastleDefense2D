public enum Team
{
    Player, // base on the RIGHT, units walk LEFT
    Enemy   // base on the LEFT, units walk RIGHT
}

/// <summary>Anything that can be attacked: units and castles.</summary>
public interface IDamageable
{
    Team Team { get; }
    bool IsAlive { get; }
    float X { get; }
    float HalfWidth { get; }
    void TakeDamage(int amount);
}
