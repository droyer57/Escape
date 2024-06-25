using Escape.Blocks;
using Escape.Extensions;
using Godot;

public partial class Torch : Node3D
{
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;

    public override void _Ready()
    {
        _mesh = GetNode<MeshInstance3D>("Mesh");
        _material = (StandardMaterial3D)_mesh.MaterialOverride;
    }

    public override void _Process(double deltaTime)
    {
        _mesh.LookToPlayer();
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

    public void Animate()
    {
        var offset = _material.Uv1Offset.X;
        // ReSharper disable once CompareOfFloatsByEqualityOperator
        offset = offset == 0.5f ? 0 : 0.5f;
        _material.Uv1Offset = new Vector3(offset, 0, 0);
    }
}