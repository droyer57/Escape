using Escape;
using Escape.Blocks;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class Bars : StaticBody3D, IHitObject
{
    private Block[,,] _blocks = null!;
    private CollisionShape3D _collider = null!;
    private bool _isCut;
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;

    public void Init(int x, int y, int z, Block[,,] blocks)
    {
        Position = new Vector3(x, y, z);
        _blocks = blocks;

        _mesh = GetNode<MeshInstance3D>("Mesh");
        _material = (StandardMaterial3D)_mesh.MaterialOverride;
        _collider = GetNode<CollisionShape3D>("Collider");

        if (this.GetBlock(x, y, z - 1, _blocks) is not BlockAir ||
            this.GetBlock(x, y, z + 1, _blocks) is not BlockAir) this.Rotate();
    }

    public void SetActive(bool state)
    {
        if (_isCut) return;

        _collider.Disabled = !state;
    }

    public void Hit()
    {
        if (Inventory.CurrentItem?.Id is not ItemId.Cutter) return;

        _material.Uv1Offset = new Vector3(0.5f, 0, 0);
        _collider.Disabled = true;
        Audio.Play(AudioType.Cut);
        _isCut = true;
    }
}