using System;
using Godot;

public partial class Player : CharacterBody3D
{
    private readonly float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

    private float _mouseSensitivity = 0.3f;
    private float _movementSpeed = 10f;
    private float _jumpVelocity = 5f;

    private Camera3D _camera = null!;
    private Node3D _head = null!;

    private float _cameraXRotation;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Head/Camera");
        _head = GetNode<Node3D>("Head");

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Process(double delta)
    {
        if (Input.IsKeyPressed(Key.Escape))
        {
            GetTree().Quit();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y -= _gravity * (float)delta;
        }

        if (Input.IsActionJustPressed("Jump") && IsOnFloor())
        {
            velocity.Y = _jumpVelocity;
        }

        var inputDir = Input.GetVector("MoveLeft", "MoveRight", "MoveBackward", "MoveForward");

        var direction = Vector3.Zero;

        direction += inputDir.X * _head.GlobalBasis.X;
        direction += inputDir.Y * -_head.GlobalBasis.Z;

        velocity.X = direction.X * _movementSpeed;
        velocity.Z = direction.Z * _movementSpeed;

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            var deltaX = mouseMotion.Relative.Y * _mouseSensitivity;
            var deltaY = -mouseMotion.Relative.X * _mouseSensitivity;

            _head.RotateY(Mathf.DegToRad(deltaY));
            if (_cameraXRotation + deltaX > -90 && _cameraXRotation + deltaX < 90)
            {
                _camera.RotateX(Mathf.DegToRad(-deltaX));
                _cameraXRotation += deltaX;
            }
        }
    }
}