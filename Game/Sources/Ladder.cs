using Escape;
using Escape.Extensions;
using Godot;

public partial class Ladder : Area3D, IGameObject
{
    private CollisionShape3D _collider = null!;
    public int Id { get; private set; }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
    }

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
        this.LookToPlayer();
    }

    public void Init(Vector3 position, LadderType type, int id)
    {
        Position = position + new Vector3(0.5f, 0.5f, 0.5f);
        Id = id;

        var mesh = GetNode<MeshInstance3D>("Mesh");
        var material = (StandardMaterial3D)mesh.MaterialOverride;

        var offset = 0f;
        if (type == LadderType.Large)
            offset = 0.5f;

        material.Uv1Offset = new Vector3(offset, 0, 0);
    }
}