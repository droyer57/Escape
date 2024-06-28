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
    private Timer _fireTimer = null!;

    private float _gravityScale = 2.0f;

    private float _groundAccel = 14.0f;
    private float _groundDecel = 10.0f;
    private float _groundFriction = 6.0f;
    private bool _hasEnteredWater;
    private Node3D _head = null!;
    private float _headbobTime;
    private float _headDeathFactor = 1.65f;
    private float _headDeathTransitionSpeed = 5.0f;
    private float _headInWaterFactor = 1.5f;
    private float _headInWaterTransitionSpeed = 15.0f;
    private int _health = MaxHealth;
    private CanvasLayer _hud = null!;
    private ColorRect _hurtFlashRect = null!;
    private Timer _hurtTimer = null!;
    private bool _isDead;

    private bool _isInWater;
    private float _jumpHeight = 1;

    private float _jumpVelocity;
    private Vector3 _lastPosition;
    private float _lookSensitivity = 0.3f;
    private float _maxMouseRotX = 90;

    private float _minMouseRotX = -90;
    private RayCast3D _pistolRaycast = null!;
    private RayCast3D _raycast = null!;
    private Vector3 _targetDir;
    private Vector3 _targetHeadPosition;
    private Vector3 _velocity;
    private float _walkSpeed = 10.0f;

    private float MovementSpeed => _isInWater ? _walkSpeed * 0.5f : _walkSpeed;
    private float HeadTransitionSpeed => _isDead ? _headDeathTransitionSpeed : _headInWaterTransitionSpeed;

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

        // Input.MouseMode = Input.MouseModeEnum.Captured;

        _lookSensitivity = Mathf.DegToRad(_lookSensitivity);
        _minMouseRotX = Mathf.DegToRad(_minMouseRotX);
        _maxMouseRotX = Mathf.DegToRad(_maxMouseRotX);

        _jumpVelocity = MathF.Sqrt(2 * _gravityScale * _gravity * _jumpHeight);

        _hurtTimer.Timeout += HurtTimerOnTimeout;

        _targetHeadPosition = _head.Position;
        _lastPosition = Position;

        // Temp
        Inventory.NewItem(ItemId.Hand);
        Inventory.NewItem(ItemId.Potion);
        Inventory.NewItem(ItemId.Potion);
        Inventory.NewItem(ItemId.Potion);
        Inventory.NewItem(ItemId.Cutter);
        Inventory.NewItem(ItemId.Key);
        Inventory.NewItem(ItemId.KeyWall);
        Inventory.NewItem(ItemId.Pistol);

        Inventory.NewItem(ItemId.KeyWall);
        Inventory.NewItem(ItemId.KeyWall);
        Inventory.NewItem(ItemId.KeyWall);

        Inventory.InitHearts(_health);
    }

    public override void _Process(double deltaTime)
    {
        // if (Input.IsKeyPressed(Key.Escape))
        // GetTree().Quit();

        _head.Position = _head.Position.Lerp(_targetHeadPosition, (float)deltaTime * HeadTransitionSpeed);

        HandleUse();
        HandleInventory();
        HandleFire();

        // if (Input.IsActionPressed("Hurt"))
        // Hurt();
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        _velocity = Velocity;

        var inputDir = Input.GetVector("Left", "Right", "Backward", "Forward");
        if (_isDead)
            inputDir = Vector2.Zero;

        _targetDir = GlobalTransform.Basis * new Vector3(inputDir.X, 0, -inputDir.Y);

        if (IsOnFloor())
        {
            HandleBlockCollision();
            HandleGroundPhysics((float)deltaTime);

            if (Input.IsActionPressed("Jump") && !_isInWater && !_isDead)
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
        if (_isDead) return;

        if (@event is InputEventMouseButton)
            Input.MouseMode = Input.MouseModeEnum.Captured;
        else if (Input.IsActionPressed("Menu"))
            Input.MouseMode = Input.MouseModeEnum.Visible;

        if (Input.MouseMode == Input.MouseModeEnum.Captured)
            if (@event is InputEventMouseMotion mouseMotion)
            {
                RotateY(-mouseMotion.Relative.X * _lookSensitivity);
                _camera.RotateX(-mouseMotion.Relative.Y * _lookSensitivity);
                var rotationX = Math.Clamp(_camera.Rotation.X, _minMouseRotX, _maxMouseRotX);
                _camera.Rotation = new Vector3(rotationX, _camera.Rotation.Y, _camera.Rotation.Z);
            }
    }

    public bool Heal()
    {
        if (_health == MaxHealth)
            return false;

        _health++;
        Inventory.AddHearth();
        return true;
    }

    public void Hurt()
    {
        if (!_hurtTimer.IsStopped()) return;
        _hurtTimer.Start();

        if (_health == 0) return;

        _health--;
        if (_health != 0)
            Audio.Play(AudioType.Hurt);
        _hurtFlashRect.Show();

        Inventory.RemoveHearth();

        if (_health <= 0)
            Dead();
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
        if (Position == _lastPosition || _isDead) return;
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
        _hurtFlashRect.Show();
        _isDead = true;
        _targetHeadPosition += Vector3.Down * _headDeathFactor;
        Audio.Play(AudioType.Death);
        _hud.GetNode<TextureRect>("Crosshair").Hide();
    }

    private void HandleUse()
    {
        if (_isDead) return;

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
        if (_isDead) return;

        var currentItem = Inventory.CurrentItem;
        if (currentItem is null) return;
        if (currentItem.Id is ItemId.Key or ItemId.KeyWall) return;

        _fireTimer.WaitTime = currentItem.AnimationTime;
        if (currentItem.Id is ItemId.Pistol)
            _fireTimer.WaitTime = 0.1f;

        if (!Input.IsActionJustPressed("Fire") || !_fireTimer.IsStopped()) return;

        if (currentItem.Use())
        {
            ItemAnim.Animate();
            _fireTimer.Start();
            // Inventory.TryRemoveCurrentItem();
        }

        if (currentItem.Id is ItemId.Cutter && _raycast.GetCollider() is IHitObject hitObject)
        {
            hitObject.Hit();
            return;
        }

        if (currentItem.Id is ItemId.Pistol)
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
        else if (currentItem.Id is ItemId.Hand)
        {
            var hitCollider = _raycast.GetCollider();
            if (hitCollider is Enemy enemy)
                enemy.Hurt();
        }
    }

    private void HandleInventory()
    {
        if (_isDead) return;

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
        if (_isDead) return;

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
}