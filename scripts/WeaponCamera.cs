using Godot;
using System;

public partial class WeaponCamera : Camera3D
{
    [Export] public Camera3D MainCamera;
    public override void _Process(double delta)
    {
        GlobalTransform = MainCamera.GlobalTransform;
    }
}
