using Godot;
using Escape;

[Tool]
public partial class Game : Node3D
{
    [Export] private Level? _level1;
    
    public override void _Ready()
    {
        _level1?.Generate();
    }
}
