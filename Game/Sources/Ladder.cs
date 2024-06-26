using Escape;
using Escape.Extensions;
using Godot;

public partial class Ladder : Area3D
{
    private CollisionShape3D _collider = null!;
    private MeshInstance3D _mesh = null!;
    public int Id { get; private set; }

    public override void _Ready()
    {
        _collider = GetNode<CollisionShape3D>("Collider");

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is not Player) return;

        Game.ChangeLevel(Id);
    }

    public override void _Process(double delta)
    {
        _mesh.LookToPlayer();
        _collider.LookToPlayer();
    }

    public void Init(Vector3 position, LadderType type, int id)
    {
        Position = position;
        Id = id;

        _mesh = GetNode<MeshInstance3D>("Mesh");
        var material = (StandardMaterial3D)_mesh.MaterialOverride;

        var offset = 0f;
        if (type == LadderType.Large)
            offset = 0.5f;

        material.Uv1Offset = new Vector3(offset, 0, 0);
    }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
    }
}