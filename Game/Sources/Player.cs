using System;
using Escape;
using Escape.Blocks;
using Escape.Items;
using Godot;

public partial class Player : CharacterBody3D
{
    private const float HeadbobMoveAmount = 0.06f;
    private const float HeadbobFrequency = 2.4f;
    private const int MaxHealth = 5;
    private readonly float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

    private float _airAccel = 800.0f;
    private float _airCap = 0.85f;
    private float _airMoveSpeed = 500.0f;

    private Camera3D _camera = null!;
    private Label _checkpointLabel = null!;
    private Timer _checkpointTimer = null!;
    private bool _enabled;
    private Timer _fireTimer = null!;

    private float _gravityScale = 2.0f;

    private float _groundAccel = 14.0f;
    private float _groundDecel = 10.0f;
    private float _groundFriction = 6.0f;
    private bool _hasEnteredWater;
    private Node3D _head = null!;
    private bool _headbob = true;
    private float _headbobTime;
    private float _headDeathFactor = 1.65f;
    private float _headDeathTransitionSpeed = 5.0f;
    private float _headInWaterFactor = 1.5f;
    private float _headInWaterTransitionSpeed = 15.0f;
    private CanvasLayer _hud = null!;
    private ColorRect _hurtFlashRect = null!;
    private Timer _hurtTimer = null!;

    private bool _isInWater;
    private float _jumpHeight = 1;

    private float _jumpVelocity;
    private Vector3 _lastPosition;
    private float _lookSensitivity = 0.3f;
    private float _maxMouseRotX = 90;

    private float _minMouseRotX = -90;
    private Vector3 _originalHeadPosition;
    private RayCast3D _pistolRaycast = null!;
    private RayCast3D _raycast = null!;
    private Vector3 _targetDir;
    private Vector3 _targetHeadPosition;
    private Vector3 _velocity;
    private float _walkSpeed = 10.0f;
    public int Health { get; private set; } = MaxHealth;
    public bool IsDead { get; private set; }

    private float MovementSpeed => _isInWater ? _walkSpeed * 0.5f : _walkSpeed;
    private float HeadTransitionSpeed => IsDead ? _headDeathTransitionSpeed : _headInWaterTransitionSpeed;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Head/Camera");
        _head = GetNode<Node3D>("Head");
        _hud = GetNode<CanvasLayer>("HUD");
        _raycast = GetNode<RayCast3D>("Head/Camera/RayCast3D");
        _fireTimer = GetNode<Timer>("FireTimer");
        _hurtTimer = GetNode<Timer>("HurtTimer");
        _hurtFlashRect = GetNode<ColorRect>("HUD/HurtFlash");
        _pistolRaycast = GetNode<RayCast3D>("Head/Camera/PistolRayCast");
        _checkpointTimer = GetNode<Timer>("CheckpointTimer");
        _checkpointLabel = GetNode<Label>("HUD/CheckpointLabel");

        _lookSensitivity = Mathf.DegToRad(ConfigService.MouseSensitivity);
        _minMouseRotX = Mathf.DegToRad(_minMouseRotX);
        _maxMouseRotX = Mathf.DegToRad(_maxMouseRotX);

        _headbob = ConfigService.Headbob;
        _jumpVelocity = MathF.Sqrt(2 * _gravityScale * _gravity * _jumpHeight);

        _hurtTimer.Timeout += HurtTimerOnTimeout;
        _checkpointTimer.Timeout += CheckpointTimerOnTimeout;

        _originalHeadPosition = _head.Position;
        _targetHeadPosition = _head.Position;
        _lastPosition = Position;

        Inventory.InitHearts(Health);
        SetEnabled(false);
    }

    public override void _Process(double deltaTime)
    {
        if (!_enabled) return;

        if (Input.IsActionJustPressed("Menu"))
            Game.ShowMenu();

        _head.Position = _head.Position.Lerp(_targetHeadPosition, (float)deltaTime * HeadTransitionSpeed);

        HandleUse();
        HandleInventory();
        HandleFire();
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        if (!_enabled) return;

        _velocity = Velocity;

        var inputDir = Input.GetVector("Left", "Right", "Backward", "Forward");
        if (IsDead)
            inputDir = Vector2.Zero;

        _targetDir = GlobalTransform.Basis * new Vector3(inputDir.X, 0, -inputDir.Y);

        if (IsOnFloor())
        {
            HandleBlockCollision();
            HandleGroundPhysics((float)deltaTime);

            if (Input.IsActionPressed("Jump") && !_isInWater && !IsDead)
                _velocity.Y = _jumpVelocity;
        }
        else
        {
            HandleAirPhysics((float)deltaTime);
        }

        Velocity = _velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (IsDead || !_enabled) return;

        if (Input.MouseMode == Input.MouseModeEnum.Captured)
            if (@event is InputEventMouseMotion mouseMotion)
            {
                RotateY(-mouseMotion.Relative.X * _lookSensitivity);
                _camera.RotateX(-mouseMotion.Relative.Y * _lookSensitivity);
                var rotationX = Math.Clamp(_camera.Rotation.X, _minMouseRotX, _maxMouseRotX);
                _camera.Rotation = new Vector3(rotationX, _camera.Rotation.Y, _camera.Rotation.Z);
            }
    }

    public bool TryHeal()
    {
        if (Health == MaxHealth)
            return false;

        Health++;
        Inventory.AddHearth();
        return true;
    }

    public void Hurt(int damage)
    {
        if (!_hurtTimer.IsStopped()) return;
        _hurtTimer.Start();

        if (Health == 0) return;

        Health -= damage;
        for (var i = 0; i < damage; i++)
            Inventory.RemoveHearth();
        if (Health != 0)
            Audio.Play(AudioType.Hurt);
        _hurtFlashRect.Show();

        if (Health <= 0)
            Dead();
    }

    public void SetEnabled(bool state)
    {
        _enabled = state;
        if (state)
        {
            _hud.Show();
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
        else
        {
            _hud.Hide();
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }

    public void SetHealth(int health)
    {
        UnDead();
        Health = health;
        Inventory.InitHearts(Health);
    }

    public void Checkpoint()
    {
        _checkpointTimer.Start();
        _checkpointLabel.Show();
    }

    private void HandleGroundPhysics(float deltaTime)
    {
        var currentSpeedInTargetDir = _velocity.Dot(_targetDir);
        var addSpeedTillCap = MovementSpeed - currentSpeedInTargetDir;
        if (addSpeedTillCap > 0)
        {
            var accelSpeed = _groundAccel * deltaTime * MovementSpeed;
            accelSpeed = MathF.Min(accelSpeed, addSpeedTillCap);
            _velocity += accelSpeed * _targetDir;
        }

        var control = MathF.Max(_velocity.Length(), _groundDecel);
        var drop = control * _groundFriction * deltaTime;
        var newSpeed = MathF.Max(_velocity.Length() - drop, 0.0f);
        if (_velocity.Length() > 0)
            newSpeed /= _velocity.Length();
        _velocity *= newSpeed;

        HandleHeadbobEffect(deltaTime);
    }

    private void HandleAirPhysics(float deltaTime)
    {
        _velocity.Y -= _gravity * _gravityScale * deltaTime;

        var currentSpeedInTargetDir = _velocity.Dot(_targetDir);
        var cappedSpeed = MathF.Min((_airMoveSpeed * _targetDir).Length(), _airCap);
        var addSpeedTillCap = cappedSpeed - currentSpeedInTargetDir;
        if (addSpeedTillCap > 0)
        {
            var accelerationSpeed = _airAccel * _airMoveSpeed * deltaTime;
            accelerationSpeed = MathF.Min(accelerationSpeed, addSpeedTillCap);
            _velocity += accelerationSpeed * _targetDir;
        }
    }

    private void HandleHeadbobEffect(float deltaTime)
    {
        if (!_headbob) return;

        _headbobTime += deltaTime * _velocity.Length();
        var transform = _camera.Transform;

        transform.Origin = new Vector3(
            MathF.Cos(_headbobTime * HeadbobFrequency * 0.5f) * HeadbobMoveAmount,
            MathF.Sin(_headbobTime * HeadbobFrequency) * HeadbobMoveAmount,
            0
        );
        _camera.Transform = transform;
    }

    private void HandleBlockCollision()
    {
        if (Position == _lastPosition || IsDead) return;
        _lastPosition = Position;

        var position = Position / 3f;
        var x = (int)MathF.Floor(position.X);
        var z = (int)MathF.Floor(position.Z);

        var block = Game.GetBlock(x, 0, z);
        if (block is BlockWater && !_hasEnteredWater)
        {
            _isInWater = true;
            _hasEnteredWater = true;

            Audio.Play(AudioType.Splash);

            _targetHeadPosition += Vector3.Down * _headInWaterFactor;
        }
        else if (block is not BlockWater && _hasEnteredWater)
        {
            _isInWater = false;
            _hasEnteredWater = false;

            _targetHeadPosition += Vector3.Up * _headInWaterFactor;
        }
        else if (block is BlockLava)
        {
            Dead();
        }
    }

    private void Dead()
    {
        for (var i = 0; i < Health; i++)
            Inventory.RemoveHearth();

        Health = 0;
        _hurtFlashRect.Show();
        IsDead = true;
        _targetHeadPosition += Vector3.Down * _headDeathFactor;
        Audio.Play(AudioType.Death);
        _hud.GetNode<TextureRect>("Crosshair").Hide();
    }

    private void UnDead()
    {
        _hurtFlashRect.Hide();
        IsDead = false;
        _targetHeadPosition = _originalHeadPosition;
        _head.Position = _originalHeadPosition;
        _hud.GetNode<TextureRect>("Crosshair").Show();
    }

    private void HandleUse()
    {
        if (IsDead || !_enabled) return;

        if (Input.IsActionJustPressed("Use") && _raycast.IsColliding())
        {
            if (_raycast.GetCollider() is IUsableObject usableObject)
            {
                usableObject.Use();
                return;
            }

            var block = GetBlockFromPosition(_pistolRaycast.GetCollisionPoint(), _pistolRaycast.GetCollisionNormal());
            if (block is IUsableObject blockObject)
                blockObject.Use();
        }
    }

    private void HandleFire()
    {
        if (IsDead || !_enabled) return;

        var currentItem = Inventory.CurrentItem;
        if (currentItem is null) return;
        if (currentItem.Id is ItemId.Key or ItemId.KeyWall) return;

        _fireTimer.WaitTime = currentItem.AnimationTime;

        if (!Input.IsActionJustPressed("Fire") || !_fireTimer.IsStopped()) return;

        if (currentItem.Use())
        {
            ItemAnim.Animate();
            _fireTimer.Start();
            Inventory.TryRemoveCurrentItem();
        }

        if (currentItem.Id is ItemId.Cutter && _raycast.GetCollider() is IHitObject hitObject)
        {
            hitObject.Hit();
        }
        else if (currentItem.Id is ItemId.Pistol)
        {
            var hitCollider = _pistolRaycast.GetCollider();
            if (hitCollider is not null)
            {
                var block = GetBlockFromPosition(_pistolRaycast.GetCollisionPoint(),
                    _pistolRaycast.GetCollisionNormal());

                Color? color = null;
                if (block is not null)
                    color = Game.GetBlockColor(block);
                else
                    color = hitCollider switch
                    {
                        Door door => door.Color,
                        Chest chest => chest.Color,
                        _ => color
                    };

                var position = _pistolRaycast.GetCollisionPoint() + _camera.GlobalTransform.Basis.Z * 0.1f;
                if (hitCollider is Enemy enemy)
                    enemy.Hurt();
                else
                    Game.NewParticle(position, color ?? Colors.White);
            }
        }
        else if (currentItem.Id is ItemId.Hand && _raycast.GetCollider() is Enemy enemy)
        {
            enemy.Hurt();
        }
    }

    private void HandleInventory()
    {
        if (IsDead || !_enabled) return;

        if (Input.IsActionJustPressed("ItemNext"))
            Inventory.UpdateIndex(1);
        else if (Input.IsActionJustPressed("ItemPrev"))
            Inventory.UpdateIndex(-1);

        else if (Input.IsActionJustPressed("Slot1"))
            Inventory.SetIndex(0);
        else if (Input.IsActionJustPressed("Slot2"))
            Inventory.SetIndex(1);
        else if (Input.IsActionJustPressed("Slot3"))
            Inventory.SetIndex(2);
        else if (Input.IsActionJustPressed("Slot4"))
            Inventory.SetIndex(3);
        else if (Input.IsActionJustPressed("Slot5"))
            Inventory.SetIndex(4);
        else if (Input.IsActionJustPressed("Slot6"))
            Inventory.SetIndex(5);
        else if (Input.IsActionJustPressed("Slot7"))
            Inventory.SetIndex(6);
        else if (Input.IsActionJustPressed("Slot8"))
            Inventory.SetIndex(7);
    }

    private void HurtTimerOnTimeout()
    {
        if (IsDead || !_enabled) return;

        _hurtFlashRect.Hide();
    }

    private Block? GetBlockFromPosition(Vector3 hitPoint, Vector3 normal)
    {
        var blockPosition = (hitPoint - 0.5f * normal) / Level.ScaleFactor;

        var x = (int)Math.Floor(blockPosition.X);
        var y = (int)Math.Floor(blockPosition.Y);
        var z = (int)Math.Floor(blockPosition.Z);

        var block = Game.GetBlock(x, y, z);
        return block is not BlockAir ? block : null;
    }

    private void CheckpointTimerOnTimeout()
    {
        _checkpointLabel.Hide();
    }
}