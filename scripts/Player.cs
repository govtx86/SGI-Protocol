using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [ExportGroup("Ground")]
    [Export]
    public float WalkSpeed = 6.0f;
    [Export]
    public float SprintSpeed = 10.0f;
    [Export]
    public float jumpSpeed = 10.0f;
    [Export]
    public float gravity = 50.0f;

    [ExportGroup("Look")]
    [Export]
    public float xLookSensitivity = 2.5f;
    [Export]
    public float yLookSensitivity = 2.0f;

    private Node3D _head;
    private Vector3 _targetVelocity = Vector3.Zero;

    public override void _Ready()
    {
        _head = GetNode<Node3D>("Head");
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            RotateY(-motion.Relative.X * xLookSensitivity * 0.001f);
            _head.RotateX(-motion.Relative.Y * yLookSensitivity * 0.001f);

            Vector3 rotation = _head.Rotation;
            rotation.X = Mathf.Clamp(rotation.X, Mathf.DegToRad(-89f), Mathf.DegToRad(89f));
            _head.Rotation = rotation;
        }
        else if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

    }

    public override void _PhysicsProcess(double delta)
    {
        var inputDirection = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 moveDirection = GlobalTransform.Basis * new Vector3(inputDirection.X, 0, inputDirection.Y).Normalized();

        var speed = WalkSpeed;
        if (Input.IsActionPressed("sprint"))
        {
            speed = SprintSpeed;
        }

        _targetVelocity.Y -= gravity * (float)delta;
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            _targetVelocity.Y = jumpSpeed;
        }

        _targetVelocity.X = moveDirection.X * speed;
        _targetVelocity.Z = moveDirection.Z * speed;
        Velocity = _targetVelocity;
        MoveAndSlide();
    }
}
