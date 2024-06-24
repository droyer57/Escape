using System;
using Godot;

public partial class Player : CharacterBody3D
{
    private const float HeadbobMoveAmount = 0.06f;
    private const float HeadbobFrequency = 2.4f;
    private readonly float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

    private float _airAccel = 800.0f;
    private float _airCap = 0.85f;
    private float _airMoveSpeed = 500.0f;

    private Camera3D _camera = null!;

    private float _gravityScale = 2.0f;

    private float _groundAccel = 14.0f;
    private float _groundDecel = 10.0f;
    private float _groundFriction = 6.0f;
    private Node3D _head = null!;
    private float _headbobTime;
    private float _jumpHeight = 1;

    private float _jumpVelocity;
    private float _lookSensitivity = 0.3f;
    private float _maxMouseRotX = 90;

    private float _minMouseRotX = -90;
    private Vector3 _targetDir;
    private Vector3 _velocity;
    private float _walkSpeed = 10.0f;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Head/Camera");
        _head = GetNode<Node3D>("Head");

        Input.MouseMode = Input.MouseModeEnum.Captured;

        _lookSensitivity = Mathf.DegToRad(_lookSensitivity);
        _minMouseRotX = Mathf.DegToRad(_minMouseRotX);
        _maxMouseRotX = Mathf.DegToRad(_maxMouseRotX);

        _jumpVelocity = MathF.Sqrt(2 * _gravityScale * _gravity * _jumpHeight);
    }

    public override void _Process(double delta)
    {
        if (Input.IsKeyPressed(Key.Escape))
            GetTree().Quit();
    }

    public override void _PhysicsProcess(double deltaTime)
    {
        _velocity = Velocity;

        var inputDir = Input.GetVector("Left", "Right", "Backward", "Forward");
        _targetDir = GlobalTransform.Basis * new Vector3(inputDir.X, 0, -inputDir.Y);

        if (IsOnFloor())
        {
            if (Input.IsActionPressed("Jump"))
                _velocity.Y = _jumpVelocity;

            HandleGroundPhysics((float)deltaTime);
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
        if (Input.MouseMode == Input.MouseModeEnum.Captured)
            if (@event is InputEventMouseMotion mouseMotion)
            {
                RotateY(-mouseMotion.Relative.X * _lookSensitivity);
                _camera.RotateX(-mouseMotion.Relative.Y * _lookSensitivity);
                var rotationX = Math.Clamp(_camera.Rotation.X, _minMouseRotX, _maxMouseRotX);
                _camera.Rotation = new Vector3(rotationX, _camera.Rotation.Y, _camera.Rotation.Z);
            }
    }

    private void HandleGroundPhysics(float deltaTime)
    {
        var currentSpeedInTargetDir = _velocity.Dot(_targetDir);
        var addSpeedTillCap = _walkSpeed - currentSpeedInTargetDir;
        if (addSpeedTillCap > 0)
        {
            var accelSpeed = _groundAccel * deltaTime * _walkSpeed;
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
}