using Escape;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class Chest : StaticBody3D, IUsableObject, IGameObject
{
    private CollisionShape3D _collider = null!;
    private int _id;
    private bool _isOpen;
    private Sprite3D _sprite = null!;
    public Color Color { get; private set; }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
    }

    public void Use()
    {
        if (_isOpen) return;

        _isOpen = true;
        _sprite.Frame = 1;
        Audio.Play(AudioType.Chest);
        Inventory.NewItem((ItemId)_id);
    }

    public override void _Ready()
    {
        _collider = GetNode<CollisionShape3D>("Collider");
        _sprite = GetNode<Sprite3D>("Sprite");
        Color = _sprite.Modulate;
    }

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(int x, int y, int z, int id)
    {
        _id = id;
        Position = new Vector3(x, y, z) + new Vector3(0.5f, 0.5f, 0.5f);
    }
}