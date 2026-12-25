namespace TacticalDrill.Core
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        void ApplyDamage(float damage, object source);
    }
}
