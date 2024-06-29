using Escape;
using Escape.Items;
using Godot;

public partial class Enemy : CharacterBody3D, IGameObject
{
    private Timer _animationTimer = null!;
    private CollisionShape3D _collider = null!;
    private float _distanceToPlayer;
    private Vector3 _hitDirection;
    private bool _hurting;
    private float _hurtTime;
    private Timer _hurtTimer = null!;
    private bool _isActive;
    private RayCast3D _raycast = null!;
    private Sprite3D _sprite = null!;
    private Vector3 _velocity;
    protected bool ApplyGravity = false;
    protected int Health = 3;
    protected int HitDamage = 1;
    protected float HitThreshold = 1f;
    protected ItemId? ItemDrop;
    protected bool MoveToPlayer;
    protected float Speed = 7.5f;
    protected float StopThreshold = 1f;
    protected Vector3 DirectionToPlayer { get; private set; }
    protected Color OriginalColor { get; private set; }
    protected bool ShowPlayer { get; private set; }

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
        SetPhysicsProcess(state);
    }

    public override void _Process(double deltaTime)
    {
        var directionToPlayer = Game.Player.GlobalPosition - GlobalPosition;
        directionToPlayer.Y = 0;
        _distanceToPlayer = directionToPlayer.Length();
        DirectionToPlayer = directionToPlayer.Normalized();

        var rotationY = Mathf.Atan2(DirectionToPlayer.X, DirectionToPlayer.Z);
        Rotation = new Vector3(0, rotationY, 0);

        ShowPlayer = _raycast.GetCollider() is Player || MoveToPlayer;

        if (_distanceToPlayer < HitThreshold)
            Game.Player.Hurt(HitDamage);
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        if (!_hurting)
        {
            if (_distanceToPlayer > StopThreshold && ShowPlayer)
                _velocity = DirectionToPlayer * Speed;
            else
                _velocity = Vector3.Zero;
        }
        else
        {
            _velocity += _hitDirection * 150 * (float)deltaTime;
        }

        if (ApplyGravity && !IsOnFloor())
            _velocity.Y -= 20 * (float)deltaTime;

        Velocity = _velocity;
        MoveAndSlide();
    }

    public virtual void Init(int x, int y, int z, string levelName)
    {
        Position = new Vector3(x, y, z) + new Vector3(0.5f, 0.5f, 0.5f);

        _sprite = GetNode<Sprite3D>("Sprite");
        _collider = GetNode<CollisionShape3D>("Collider");
        _animationTimer = GetNode<Timer>("AnimationTimer");
        _animationTimer.Timeout += AnimationTimerOnTimeout;
        _hurtTimer = GetNode<Timer>("HurtTimer");
        _raycast = GetNode<RayCast3D>("RayCast3D");
        _hurtTimer.Timeout += HurtTimerOnTimeout;
        OriginalColor = _sprite.Modulate;
    }

    private void AnimationTimerOnTimeout()
    {
        _sprite.Frame = _sprite.Frame == 0 ? 1 : 0;
    }

    private void HurtTimerOnTimeout()
    {
        _sprite.Modulate = OriginalColor;
        _hurting = false;
    }

    public void Hurt()
    {
        if (_hurting) return;

        _hurting = true;
        _hitDirection = -GlobalTransform.Basis.Z;
        _hitDirection.Y = 0;
        _hurtTimer.Start();
        _sprite.Modulate = Colors.Red;
        Health--;
        if (Health > 0)
            Audio.Play(AudioType.Hurt2);
        else
            Dead();
    }

    private void Dead()
    {
        if (ItemDrop.HasValue)
        {
            Audio.Play(AudioType.Kill2);
            Game.NewItemDrop(GlobalPosition, ItemDrop.Value);
        }
        else
        {
            Audio.Play(AudioType.Kill);
        }

        Game.NewParticleDead(GlobalPosition, OriginalColor);
        Game.RemoveGameObject(this);
        QueueFree();
    }
}