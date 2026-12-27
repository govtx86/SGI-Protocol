using Godot;

public partial class Weapon : Node3D
{
    [Export] public Camera3D MainCamera;
    [Export] public Player Owner3D;
    [Export] public WeaponData Data;

    private float _cooldown;

    public override void _Process(double delta)
    {
        _cooldown -= (float)delta;
        if (PauseMenu.IsOpen || Data == null) return;

        if (Input.IsActionJustPressed("shoot") && _cooldown <= 0f)
        {
            _cooldown = Data.FireRate;
            FireFrom(MainCamera.GlobalPosition, -MainCamera.GlobalTransform.Basis.Z);
        }
    }

    private void FireFrom(Vector3 origin, Vector3 forward)
    {
        Vector3 dir = ApplySpread(forward, Data.SpreadDegrees);

        var space = MainCamera.GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(origin, origin + dir * Data.Range);
        query.Exclude = new Godot.Collections.Array<Rid> { Owner3D.GetRid() };

        var hit = space.IntersectRay(query);
        if (hit.Count == 0) return;

        Node collider = hit["collider"].As<Node>();
        Vector3 pos = hit["position"].As<Vector3>();

        if (collider is IDamageable target)
            target.TakeDamage(Data.Damage, pos);

        if (collider is RigidBody3D body)
        {
            Vector3 offset = pos - body.GlobalPosition;
            body.ApplyImpulse(dir * Data.ImpactForce, offset);
        }
    }

    private Vector3 ApplySpread(Vector3 forward, float degrees)
    {
        if (degrees <= 0f) return forward;
        var basis = Basis.LookingAt(forward, Vector3.Up);
        float angle = Mathf.DegToRad(degrees) * Mathf.Sqrt(GD.Randf());
        float around = GD.Randf() * Mathf.Tau;
        Vector3 offset = basis.X * Mathf.Cos(around) + basis.Y * Mathf.Sin(around);
        return (forward + offset * Mathf.Tan(angle)).Normalized();
    }
}
