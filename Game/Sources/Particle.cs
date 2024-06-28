using System.Threading.Tasks;
using Escape.Extensions;
using Godot;

public partial class Particle : RigidBody3D
{
    private CollisionShape3D _collider = null!;
    private Sprite3D _sprite = null!;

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
        _sprite.LookToPlayer();
        _collider.LookToPlayer();
    }

    public void Init(Vector3 position, Color color)
    {
        Position = position;

        _sprite = GetNode<Sprite3D>("Sprite");
        _collider = GetNode<CollisionShape3D>("Collider");

        _sprite.Modulate = color;
    }
}