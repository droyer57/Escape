using Escape;
using Escape.Blocks;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class Bars : StaticBody3D, IHitObject, IGameObject
{
    private Block[,,] _blocks = null!;
    private CollisionShape3D _collider = null!;
    private bool _isCut;
    private Sprite3D _sprite = null!;

    public void SetActive(bool state)
    {
        if (_isCut) return;

        _collider.Disabled = !state;
    }

    public void Hit()
    {
        if (Inventory.CurrentItem?.Id is not ItemId.Cutter) return;

        _sprite.Frame = 1;
        _collider.Disabled = true;
        Audio.Play(AudioType.Cut);
        _isCut = true;
    }

    public override void _Ready()
    {
        _sprite = GetNode<Sprite3D>("Sprite");
    }

    public void Init(int x, int y, int z, Block[,,] blocks)
    {
        Position = new Vector3(x, y, z) + new Vector3(0.5f, 0.5f, 0.5f);
        _blocks = blocks;

        _collider = GetNode<CollisionShape3D>("Collider");

        if (this.GetBlock(x, y, z - 1, _blocks) is not BlockAir ||
            this.GetBlock(x, y, z + 1, _blocks) is not BlockAir)
            this.Rotate();
    }
}