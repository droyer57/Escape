using Escape.Items;

namespace Escape;

public partial class EnemyEye : Enemy
{
    public EnemyEye()
    {
        Speed = 12.5f;
    }

    public override void Init(int x, int y, int z, string levelName)
    {
        base.Init(x, y, z, levelName);

        if (levelName == "Level5")
            ItemDrop = ItemId.KeyWall;
    }
}