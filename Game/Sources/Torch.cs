using Escape.Blocks;
using Godot;

[Tool]
public partial class Torch : Node3D
{
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;
    private Player _player = null!;
    private Timer _timer = null!;

    public override void _Ready()
    {
        if (Engine.IsEditorHint()) return;

        _player = GetNode<Player>("/root/Game/Player");
        _timer = GetNode<Timer>("Timer");
        _mesh = GetNode<MeshInstance3D>("Mesh");

        _material = (StandardMaterial3D)_mesh.MaterialOverride;

        _timer.Timeout += TimerOnTimeout;
    }

    public override void _Process(double deltaTime)
    {
        if (Engine.IsEditorHint()) return;

        var direction = (_mesh.GlobalPosition - _player.GlobalPosition).Normalized();
        direction.Y = 0;

        var rotationY = Mathf.Atan2(direction.X, direction.Z);
        _mesh.Rotation = new Vector3(0, rotationY, 0);
    }

    public void Init(Block[,,] blocks, int x, int y, int z)
    {
        var position = new Vector3(x, y + 0.25f, z);
        const float delta = 0.45f;

        if (blocks[x + 1, y, z] is BlockWall)
            position.X += delta;
        else if (blocks[x - 1, y, z] is BlockWall)
            position.X -= delta;
        else if (blocks[x, y, z - 1] is BlockWall)
            position.Z -= delta;
        else if (blocks[x, y, z + 1] is BlockWall)
            position.Z += delta;

        Position = position;
    }

    private void TimerOnTimeout()
    {
        var offset = _material.Uv1Offset.X;
        // ReSharper disable once CompareOfFloatsByEqualityOperator
        offset = offset == 0.5f ? 0 : 0.5f;
        _material.Uv1Offset = new Vector3(offset, 0, 0);
    }
}