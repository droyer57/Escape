using System.Threading.Tasks;
using Godot;

public partial class ParticleDead : Node3D
{
    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(Vector3 position, Vector3 rotation, Color color)
    {
        Position = position;
        Rotation = rotation;
        var sprite = GetNode<Sprite3D>("Sprite");
        sprite.Modulate = color;

        Task.Run(async () =>
        {
            await Task.Delay(750);
            QueueFree();
        });
    }
}