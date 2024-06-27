using System.Threading.Tasks;
using Escape.Extensions;
using Godot;

public partial class Particle : RigidBody3D
{
    private CollisionShape3D _collider = null!;
    private MeshInstance3D _mesh = null!;

    public override void _Ready()
    {
        Task.Run(async () =>
        {
            await Task.Delay(5000);
            QueueFree();
        });
    }

    public override void _Process(double deltaTime)
    {
        _mesh.LookToPlayer();
        _collider.LookToPlayer();
    }

    public void Init(Vector3 position, Color color)
    {
        Position = position;

        _mesh = GetNode<MeshInstance3D>("Mesh");
        _collider = GetNode<CollisionShape3D>("Collider");

        var material = (StandardMaterial3D)_mesh.MaterialOverride;
        material.AlbedoColor = color;
    }
}