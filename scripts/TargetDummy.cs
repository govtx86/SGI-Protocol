using Godot;
public partial class TargetDummy : StaticBody3D, IDamageable
{
    [Export] public float MaxHealth = 100f;
    private float _health;
    public override void _Ready()
    {
        _health = MaxHealth;
    }

    public void TakeDamage(float amount, Vector3 hitPosition)
    {
        _health -= amount;
        GD.Print($"Hit for {amount}, health left {_health}");
        if (_health <= 0f) _health = MaxHealth;
    }
}
