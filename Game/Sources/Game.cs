using Escape;
using Escape.Blocks;
using Godot;

[Tool]
public partial class Game : Node3D
{
    private static Game _instance = null!;

    private Level _currentLevel = null!;
    [Export] private Level? _level1;

    [Export] private PackedScene _torchScene = null!;

    public override void _Ready()
    {
        _instance = this;

        _level1?.Generate();
        if (_level1 != null)
            _currentLevel = _level1;
    }

    public static Torch NewTorch()
    {
        return _instance._torchScene.Instantiate<Torch>();
    }

    public static Block GetBlock(int x, int y, int z)
    {
        return _instance._currentLevel.Blocks[x, y, z];
    }
}