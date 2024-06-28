using System.Threading.Tasks;
using Escape.Extensions;
using Godot;

public partial class ParticleDead : Node3D
{
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(Vector3 position, Color color)
    {
        Position = position;
        _mesh = GetNode<MeshInstance3D>("Mesh");
        _material = (StandardMaterial3D)_mesh.MaterialOverride;
        _material.AlbedoColor = color;

        Task.Run(async () =>
        {
            await Task.Delay(750);
            QueueFree();
        });
    }
}