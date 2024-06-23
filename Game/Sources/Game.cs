using Escape;
using Godot;

[Tool]
public partial class Game : Node3D
{
    private static Game _instance = null!;

    [Export] private Level? _level1;

    [Export] private PackedScene _torchScene = null!;

    public override void _Ready()
    {
        _instance = this;

        _level1?.Generate();
    }

    public static Torch NewTorch()
    {
        return _instance._torchScene.Instantiate<Torch>();
    }
}