using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [ExportGroup("Ground")]
    [Export]
    public float WalkSpeed = 6.0f;
    [Export]
    public float SprintSpeed = 10.0f;

    private Vector3 _targetVelocity = Vector3.Zero;

    public override void _PhysicsProcess(double delta)
    {
        var direction = Vector3.Zero;

        if (Input.IsActionPressed("move_forward"))
        {
            direction.Z += -1.0f;
        }
        if (Input.IsActionPressed("move_backward"))
        {
            direction.Z += 1.0f;
        }
        if (Input.IsActionPressed("move_left"))
        {
            direction.X += -1.0f;
        }
        if (Input.IsActionPressed("move_right"))
        {
            direction.X += 1.0f;
        }

        if (direction != Vector3.Zero)
        {
            direction = direction.Normalized();
        }
        var speed = WalkSpeed;
        if (Input.IsActionPressed("sprint"))
        {
            speed = SprintSpeed;
        }
        _targetVelocity.X = direction.X * speed;
        _targetVelocity.Z = direction.Z * speed;
        Velocity = _targetVelocity;
        MoveAndSlide();
    }
}
