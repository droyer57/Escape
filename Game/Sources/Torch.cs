using Escape;
using Escape.Blocks;
using Escape.Extensions;
using Godot;

public partial class Torch : Node3D, IGameObject
{
    private Timer _animationTimer = null!;
    private Sprite3D _sprite = null!;

    public void SetActive(bool state)
    {
        SetProcess(state);
        if (state)
            _animationTimer.Start();
        else
            _animationTimer.Stop();
    }

    public override void _Ready()
    {
        _sprite = GetNode<Sprite3D>("Sprite");
        _animationTimer = GetNode<Timer>("AnimationTimer");
        _animationTimer.Timeout += Animate;
    }

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();
    }

    public void Init(Block[,,] blocks, int x, int y, int z)
    {
        var position = new Vector3(x, y, z) + new Vector3(0.5f, 0.5f, 0.5f);
        const float delta = 0.45f;

        if (blocks[x + 1, y, z] is BlockWall)
            position.X += delta;
        else if (blocks[x - 1, y, z] is BlockWall)
            position.X -= delta;
        else if (blocks[x, y, z - 1] is BlockWall)
            position.Z -= delta;
        else if (blocks[x, y, z + 1] is BlockWall)
            position.Z += delta;

        Position = position;
    }

    private void Animate()
    {
        _sprite.Frame = _sprite.Frame == 0 ? 1 : 0;
    }
}