namespace Escape.Blocks;

public sealed class BlockWallPulse : Block, IUsableObject
{
    private readonly int _id;

    public BlockWallPulse(int id)
    {
        _id = id;

        TextureCoord = 0;
        LayerType = LayerType.WallPulse;
    }

    public void Use()
    {
        TextureCoord++;
        TextureCoord %= 2;

        Game.SwitchPulseDoor(_id);
        Audio.Play(TextureCoord == 1 ? AudioType.Click : AudioType.Click2);

        Game.UpdateLayer(LayerType.WallPulse);
    }
}