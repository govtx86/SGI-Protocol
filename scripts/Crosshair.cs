using Godot;

public partial class Crosshair : Control
{
    [Export] public float Gap = 6f;            // empty space in the middle
    [Export] public float Length = 10f;        // length of each line
    [Export] public float Thickness = 2f;
    [Export] public Color LineColor = new Color(1, 1, 1, 0.9f);
    [Export] public Color OutlineColor = new Color(0, 0, 0, 0.6f);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public override void _Process(double delta)
    {
        Visible = !PauseMenu.IsOpen;     // hide while the pause menu is open
    }

    public override void _Draw()
    {
        Vector2 c = Size / 2f;

        // four lines: up, down, left, right
        DrawArm(c, Vector2.Up);
        DrawArm(c, Vector2.Down);
        DrawArm(c, Vector2.Left);
        DrawArm(c, Vector2.Right);
    }

    private void DrawArm(Vector2 center, Vector2 dir)
    {
        Vector2 from = center + dir * Gap;
        Vector2 to = center + dir * (Gap + Length);

        // dark outline first so the crosshair stays visible on bright backgrounds
        DrawLine(from, to, OutlineColor, Thickness + 2f);
        DrawLine(from, to, LineColor, Thickness);
    }
}