using System;
using Escape;
using Escape.Blocks;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class Door : StaticBody3D, IUsableObject, IGameObject
{
    private Block[,,] _blocks = null!;
    private CollisionShape3D _collider = null!;

    private bool _isLocked = true;
    private bool _isOpen;
    private bool _isRotated;

    private MeshInstance3D _mesh = null!;
    [Export] private Texture2D _pulseTexture = null!;
    [Export] private Texture2D _regularTexture = null!;

    private Vector3 _targetPosition;
    private DoorType _type;

    public int? Id { get; private set; }
    public Color Color { get; private set; }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
    }

    public void Use()
    {
        if (_type is not DoorType.Regular) return;
        if (_isLocked)
        {
            if (!Inventory.TryRemoveItem(ItemId.Key))
                return;
            _isLocked = false;
        }

        Switch();
        Audio.Play(_isOpen ? AudioType.Click : AudioType.Click2);
    }

    public override void _Process(double deltaTime)
    {
        if (Position != _targetPosition)
            Position = Position.Lerp(_targetPosition, (float)deltaTime * 5);
    }

    public void Init(int x, int y, int z, DoorType type, Block[,,] blocks, int? id)
    {
        _blocks = blocks;
        Position = new Vector3(x, y, z) + new Vector3(0.5f, 0.5f, 0.5f);
        _type = type;
        Id = id;

        _mesh = GetNode<MeshInstance3D>("Front");
        _collider = GetNode<CollisionShape3D>("Collider");

        var materialFront = (StandardMaterial3D)_mesh.MaterialOverride;

        var texture = type switch
        {
            DoorType.Regular => _regularTexture,
            DoorType.Pulse => _pulseTexture,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        materialFront.AlbedoTexture = texture;
        Color = materialFront.AlbedoColor;

        if (this.GetBlock(x, y, z - 1, _blocks) is not BlockAir && this.GetBlock(x, y, z + 1, _blocks) is not BlockAir)
        {
            this.Rotate();
            _isRotated = true;
        }

        _targetPosition = Position;
    }

    public void Switch()
    {
        _isOpen = !_isOpen;
        const float openFactor = 0.85f;

        var direction = _isRotated switch
        {
            true => new Vector3(0, 0, 1),
            false => new Vector3(1, 0, 0)
        };

        _targetPosition = _isOpen switch
        {
            true => _targetPosition + direction * openFactor,
            false => _targetPosition - direction * openFactor
        };

        CollisionLayer = _isOpen ? (uint)64 : 2;
    }
}