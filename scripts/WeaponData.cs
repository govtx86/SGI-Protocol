using Godot;

[GlobalClass]
public partial class WeaponData : Resource
{
    [Export] public string DisplayName = "pistol";
    [Export] public float Damage = 25f;
    [Export] public float FireRate = 0.25f;
    [Export] public float SpreadDegrees = 1.0f;
    [Export] public float Range = 100f;
    [Export] public float ImpactForce = 8f;
}
