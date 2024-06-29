namespace Escape;

public partial class EnemyGhost : Enemy
{
    public EnemyGhost()
    {
        Speed = 8.5f;
    }

    public override void _Process(double deltaTime)
    {
        base._Process(deltaTime);

        if (ShowPlayer && !MoveToPlayer)
            MoveToPlayer = true;
    }
}