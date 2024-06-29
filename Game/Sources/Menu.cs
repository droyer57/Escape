using Escape;
using Godot;

public partial class Menu : Panel
{
    private Button _exitButton = null!;

    private bool _hasStarted;
    private Button _restartButton = null!;
    private Button _startButton = null!;
    private bool _started;
    private Label _title = null!;

    public override void _Ready()
    {
        Audio.Play(AudioType.Altar);

        _startButton = GetNode<Button>("Container/StartButton");
        _exitButton = GetNode<Button>("Container/ExitButton");
        _restartButton = GetNode<Button>("Container/RestartButton");
        _title = GetNode<Label>("Container/Title");

        _startButton.Pressed += StartButtonOnPressed;
        _exitButton.Pressed += ExitButtonOnPressed;
        _restartButton.Pressed += RestartButtonOnPressed;
    }

    private void StartButtonOnPressed()
    {
        if (!_started)
            Audio.Play(AudioType.Click);
        Hide();
        GetTree().Paused = false;
        Game.Player.SetEnabled(true);
        _startButton.Text = "Resume";
        _restartButton.Show();
        _started = true;
    }

    private void ExitButtonOnPressed()
    {
        GetTree().Root.QueueFree();
    }

    private void RestartButtonOnPressed()
    {
        GetTree().ReloadCurrentScene();
    }

    public void Active(MenuState state)
    {
        GetTree().Paused = true;
        Show();
        Game.Player.SetEnabled(false);

        if (state == MenuState.Win)
        {
            _startButton.Hide();
            _title.Text = "You Win !";
            Audio.Play(AudioType.Altar);
        }
    }
}