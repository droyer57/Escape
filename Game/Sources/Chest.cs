using Escape;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class Chest : StaticBody3D, IUsableObject
{
    private CollisionShape3D _collider = null!;
    private int _id;
    private bool _isOpen;
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;
    public Color Color { get; private set; }

    public void Use()
    {
        if (_isOpen) return;

        _isOpen = true;
        _material.Uv1Offset = new Vector3(0.5f, 1, 1);
        Audio.Play(AudioType.Chest);
        Inventory.NewItem((ItemId)_id);
    }

    public override void _Process(double deltaTime)
    {
        _mesh.LookToPlayer();
        _collider.LookToPlayer();
    }

    public void Init(int x, int y, int z, int id)
    {
        _id = id;
        _mesh = GetNode<MeshInstance3D>("Mesh");
        _collider = GetNode<CollisionShape3D>("Collider");
        _material = (StandardMaterial3D)_mesh.MaterialOverride;
        Color = _material.AlbedoColor;

        Position = new Vector3(x, y, z);
    }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
    }
}