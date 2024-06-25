using System;
using Escape;
using Escape.Blocks;
using Godot;

public partial class Door : StaticBody3D
{
    private Block[,,] _blocks = null!;
    private CollisionShape3D _collider = null!;
    private bool _isOpen;
    private bool _isRotated;

    private MeshInstance3D _mesh = null!;
    [Export] private Texture2D _pulseTexture = null!;
    [Export] private Texture2D _regularTexture = null!;

    private Vector3 _targetPosition;

    public int? Id { get; private set; }
    public DoorType Type { get; private set; }

    public override void _Process(double deltaTime)
    {
        Position = Position.Lerp(_targetPosition, (float)deltaTime * 5);
    }

    public void Init(int x, int y, int z, DoorType type, Block[,,] blocks, int? id)
    {
        _blocks = blocks;
        Position = new Vector3(x, y, z);
        Type = type;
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

        if (GetBlock(x, y, z - 1) is not BlockAir && GetBlock(x, y, z + 1) is not BlockAir)
        {
            RotateY(Mathf.DegToRad(-90));
            var position = Position;
            position.X += 1;
            Position = position;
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
    }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
    }

    public void PlaySound()
    {
        Audio.Play(_isOpen ? AudioType.Click : AudioType.Click2);
    }

    private Block GetBlock(int x, int y, int z)
    {
        if (x < 0 || x >= _blocks.GetLength(0)) return new BlockAir();
        if (y < 0 || y >= _blocks.GetLength(1)) return new BlockAir();
        if (z < 0 || z >= _blocks.GetLength(2)) return new BlockAir();

        return _blocks[x, y, z];
    }
}