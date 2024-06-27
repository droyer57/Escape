using Escape.Items;

namespace Escape.Blocks;

public sealed class BlockWallKey : Block, IUsableObject
{
    private const int MaxTextureCoord = 4;
    private readonly int _id;

    public BlockWallKey(int id)
    {
        _id = id;

        TextureCoord = 0;
        LayerType = LayerType.WallKey;
    }

    public void Use()
    {
        if (TextureCoord == MaxTextureCoord) return;

        if (!Inventory.TryRemoveItem(ItemId.KeyWall)) return;

        TextureCoord++;
        if (TextureCoord == MaxTextureCoord)
            Game.SwitchPulseDoor(_id);

        Audio.Play(AudioType.Click);
        Game.UpdateLayer(LayerType.WallKey);
    }
}