using Escape.Items;
using Godot;

namespace Escape;

public partial class EnemyOgre : Enemy
{
    private Timer _bulletTimer = null!;
    private bool _hasShowPlayer;

    public EnemyOgre()
    {
        Speed = 5;
        StopThreshold = 6f;
        ApplyGravity = true;
        Health = 4;
    }

    public override void _Ready()
    {
        base._Ready();

        _bulletTimer = GetNode<Timer>("BulletTimer");
        _bulletTimer.Timeout += BulletTimerOnTimeout;
    }

    public override void Init(int x, int y, int z, string levelName)
    {
        base.Init(x, y, z, levelName);

        ItemDrop = levelName switch
        {
            "Level2" => ItemId.Key,
            "Level6" => ItemId.KeyWall,
            _ => ItemDrop
        };
    }

    public override void _Process(double deltaTime)
    {
        base._Process(deltaTime);

        if (ShowPlayer && _bulletTimer.IsStopped() && !_hasShowPlayer)
        {
            BulletTimerOnTimeout();
            _hasShowPlayer = true;
        }
        else if (!ShowPlayer && _hasShowPlayer)
        {
            _hasShowPlayer = false;
        }

        if (ShowPlayer && _bulletTimer.IsStopped())
            _bulletTimer.Start();
        else if (!ShowPlayer && !_bulletTimer.IsStopped())
            _bulletTimer.Stop();
    }

    private void BulletTimerOnTimeout()
    {
        Game.NewBullet(GlobalPosition, DirectionToPlayer, OriginalColor);
    }
}