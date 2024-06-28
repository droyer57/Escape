using System.Threading.Tasks;
using Escape.Extensions;
using Godot;

public partial class ParticleDead : Node3D
{

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(Vector3 position, Color color)
    {
        Position = position;
        var mesh = GetNode<MeshInstance3D>("Mesh");
        var material = (StandardMaterial3D)mesh.MaterialOverride;
        material.AlbedoColor = color;

        Task.Run(async () =>
        {
            await Task.Delay(750);
            QueueFree();
        });
    }
}