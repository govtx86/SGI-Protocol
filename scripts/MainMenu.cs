using Godot;

public partial class MainMenu : Control
{
    private Control _mainMenuContainer;
    private Control _multiplayerMenuContainer;
    
    public override void _Ready() {
        _mainMenuContainer = GetNode<Control>("MainMenuContainer");
        _multiplayerMenuContainer = GetNode<Control>("MultiplayerPanelContainer");
        _mainMenuContainer.Visible = true;
        _multiplayerMenuContainer.Visible = false;
        
        GetNode<Button>("%Play").Pressed += Play;
        GetNode<Button>("%Quit").Pressed += QuitGame;
        GetNode<Button>("%Multiplayer").Pressed += ShowMultiplayer;
        GetNode<Button>("%MultiplayerBack").Pressed += HideMultiplayer;
    }

    private void Play()
    {
        GetTree().ChangeSceneToFile("res://scenes/test_room.tscn");
    }

    private void QuitGame()
    {
        GetTree().Quit();
    }

    private void ShowMultiplayer()
    {
        _mainMenuContainer.Visible = false;
        _multiplayerMenuContainer.Visible = true;
    }

    private void HideMultiplayer() {
        _mainMenuContainer.Visible = true;
        _multiplayerMenuContainer.Visible = false;
    }
}
