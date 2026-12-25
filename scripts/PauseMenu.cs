using Godot;

public partial class PauseMenu : Control
{
    public static bool IsOpen { get; private set; }

    public override void _Ready()
    {
        IsOpen = false;
        Visible = false;
        GetNode<Button>("%Resume").Pressed += Close;
        GetNode<Button>("%Quit").Pressed += QuitToMenu;
    }

    public override void _UnhandledInput(InputEvent @event) {
        if (!@event.IsActionPressed("pause")) return;

        if (IsOpen) Close(); else Open();
    }

    private void Open()
    {
        IsOpen = true;
        Visible = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void Close()
    {
        IsOpen = false;
        Visible = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    private void QuitToMenu()
    {
        IsOpen = false;
        // quit multiplayer network
        Input.MouseMode = Input.MouseModeEnum.Visible;
        GetTree().ChangeSceneToFile("res://scenes/main_menu/main_menu.tscn");
    }

    public override void _ExitTree() => IsOpen = false;
}
