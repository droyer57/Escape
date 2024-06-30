using System.Threading.Tasks;
using Godot;

public partial class Bullet : Area3D
{
    private Vector3 _direction;
    private Sprite3D _sprite = null!;

    public override void _Ready()
    {
        Task.Run(async () =>
        {
            await Task.Delay(5000);
            QueueFree();
        });

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is not Player player) return;

        player.Hurt(1);
        QueueFree();
    }

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();

        GlobalPosition += _direction * 15 * (float)deltaTime;
    }

    public void Init(Vector3 position, Vector3 rotation, Vector3 direction, Color color)
    {
        _sprite = GetNode<Sprite3D>("Sprite");

        Position = position;
        Rotation = rotation;

        _direction = direction;
        _sprite.Modulate = color;
    }
}