using Escape;
using Escape.Blocks;
using Escape.Extensions;
using Godot;

public partial class Torch : Node3D, IGameObject
{
    private StandardMaterial3D _material = null!;

    public void SetActive(bool state)
    {
        SetProcess(state);
    }

    public override void _Ready()
    {
        var mesh = GetNode<MeshInstance3D>("Mesh");
        _material = (StandardMaterial3D)mesh.MaterialOverride;
    }

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(Block[,,] blocks, int x, int y, int z)
    {
        var position = new Vector3(x, y + 0.25f, z) + new Vector3(0.5f, 0.5f, 0.5f);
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
        offset = offset == 0 ? 0.5f : 0;
        _material.Uv1Offset = new Vector3(offset, 0, 0);
    }
}