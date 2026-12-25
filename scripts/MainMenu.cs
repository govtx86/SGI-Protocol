using Godot;

public partial class MainMenu : Control
{
    public override void _Ready() {
        GetNode<Button>("%Play").Pressed += Play;
        GetNode<Button>("%Quit").Pressed += QuitGame;
    }

    private void Play()
    {
        GetTree().ChangeSceneToFile("res://scenes/test_room.tscn");
    }

    private void QuitGame() {
        GetTree().Quit();
    }
}
