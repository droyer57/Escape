using Escape;
using Godot;

public partial class Enemy : CharacterBody3D, IGameObject
{
    private Timer _animationTimer = null!;
    private CollisionShape3D _collider = null!;
    private Vector3 _directionToPlayer;
    private int _health = 3;
    private bool _hurting;
    private float _hurtTime;
    private Timer _hurtTimer = null!;
    private bool _isActive;
    private StandardMaterial3D _material = null!;
    private MeshInstance3D _mesh = null!;
    private Color _originalColor;
    private RayCast3D _raycast = null!;
    private bool _showPlayer;
    private Vector3 _velocity;
    protected float Speed = 6;
    private Vector3 _hitDirection;

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
        SetPhysicsProcess(state);
    }

    public override void _Process(double deltaTime)
    {
        _directionToPlayer = (Game.Player.GlobalPosition - GlobalPosition).Normalized();
        _directionToPlayer.Y = 0;
        var rotationY = Mathf.Atan2(_directionToPlayer.X, _directionToPlayer.Z);
        Rotation = new Vector3(0, rotationY, 0);

        _showPlayer = _raycast.GetCollider() is Player;
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        if (!_hurting)
        {
            if (_directionToPlayer.LengthSquared() > 0.3f && _showPlayer)
            {
                _velocity = _directionToPlayer * 6;
            }
            else
            {
                _velocity = Vector3.Zero;
                if (_showPlayer)
                    Game.Player.Hurt();
            }
        }
        else
        {
            _velocity += _hitDirection * 150 * (float)deltaTime;
        }

        _velocity.Y = 0;
        Velocity = _velocity;
        MoveAndSlide();
    }

    public void Init(int x, int y, int z)
    {
        Position = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);

        _mesh = GetNode<MeshInstance3D>("Mesh");
        _collider = GetNode<CollisionShape3D>("Collider");
        _animationTimer = GetNode<Timer>("AnimationTimer");
        _animationTimer.Timeout += AnimationTimerOnTimeout;
        _hurtTimer = GetNode<Timer>("HurtTimer");
        _raycast = GetNode<RayCast3D>("RayCast3D");
        _hurtTimer.Timeout += HurtTimerOnTimeout;
        _material = (StandardMaterial3D)_mesh.MaterialOverride;
        _originalColor = _material.AlbedoColor;
    }

    private void AnimationTimerOnTimeout()
    {
        var offset = _material.Uv1Offset.X;
        if (offset == 0)
            offset = 0.5f;
        else
            offset = 0;
        _material.Uv1Offset = new Vector3(offset, 0, 0);
    }

    private void HurtTimerOnTimeout()
    {
        _material.AlbedoColor = _originalColor;
        _hurting = false;
    }

    public void Hurt()
    {
        if (_hurting) return;

        _hurting = true;
        _hitDirection = -GlobalTransform.Basis.Z;
        _hitDirection.Y = 0;
        _hurtTimer.Start();
        _material.AlbedoColor = Colors.Red;
        _health--;
        if (_health > 0)
            Audio.Play(AudioType.Hurt2);
        else
        {
            Audio.Play(AudioType.Kill);
            Game.NewParticleDead(GlobalPosition, _originalColor);
            Game.RemoveEnemy(this);
            QueueFree();
        }
    }
}