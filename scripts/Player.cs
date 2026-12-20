using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [ExportGroup("Ground")]
    [Export] public float WalkSpeed = 6.0f;
    [Export] public float SprintSpeed = 10.0f;
    [Export] public float GroundAcceleration = 70.0f;
    [Export] public float GroundDeceleration = 90.0f;

    [ExportGroup("Air")]
    [Export] public float AirAcceleration = 25.0f;
    [Export] public float JumpHeight = 1.2f;
    // [Export] public float TimeToApex = 0.25f;
    [Export] public float FallGravityMultiplier = 1.6f;
    [Export] public float CoyoteTime = 0.1f;
    [Export] public float JumpBuffer = 0.12f;

    [ExportGroup("Physics")]
    [Export] public float PushForce = 4.0f;

    [ExportGroup("Look")]
    [Export] public float xLookSensitivity = 2.5f;
    [Export] public float yLookSensitivity = 2.0f;

    private Node3D _head;
    private float _gravity;
    private float _jumpVelocity;
    private float _coyote;
    private float _jumpBuffer;

    public override void _Ready()
    {
        _head = GetNode<Node3D>("Head");
        _gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
        _jumpVelocity = Mathf.Sqrt(2f* _gravity * JumpHeight);
        // _jumpVelocity = _gravity * TimeToApex;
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
        float deltaTime = (float)delta;
        bool isOnFloor = IsOnFloor();

        _coyote = isOnFloor ? CoyoteTime : _coyote - deltaTime;
        _jumpBuffer = Input.IsActionJustPressed("jump") ? JumpBuffer : _jumpBuffer - deltaTime;

        Vector3 velocity = Velocity;

        if (!isOnFloor)
        {
            float g = _gravity;
            if (velocity.Y < 0f || !Input.IsActionPressed("jump"))
            {
                g *= FallGravityMultiplier;
            }
            velocity.Y -= g * deltaTime;
        }

        if (_jumpBuffer > 0f && _coyote > 0f)
        {
            velocity.Y = _jumpVelocity;
            _coyote = 0f;
            _jumpBuffer = 0f;
        }

        var inputDirection = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 moveDirection = (GlobalTransform.Basis * new Vector3(inputDirection.X, 0, inputDirection.Y)).Normalized();
        var speed = Input.IsActionPressed("sprint") ? SprintSpeed : WalkSpeed;

        var horizontal = new Vector3(velocity.X, 0f, velocity.Z);

        if (isOnFloor)
        {
            float acceleration = moveDirection != Vector3.Zero ? GroundAcceleration : AirAcceleration;
            horizontal = horizontal.MoveToward(moveDirection * speed, acceleration * deltaTime);
        }
        else if (moveDirection != Vector3.Zero)
        {
            horizontal = horizontal.MoveToward(moveDirection * speed, AirAcceleration * deltaTime);
        }

        velocity.X = horizontal.X;
        velocity.Z = horizontal.Z;
        Velocity = velocity;
        MoveAndSlide();

        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            KinematicCollision3D c = GetSlideCollision(i);
            if (c.GetCollider() is RigidBody3D body)
                body.ApplyCentralImpulse(-c.GetNormal() * PushForce);
        }
    }
}
