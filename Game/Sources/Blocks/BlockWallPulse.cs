namespace Escape.Blocks;

public sealed class BlockWallPulse : Block
{
    public BlockWallPulse()
    {
        TextureCoord = 0;
        LayerType = LayerType.WallPulse;
    }

    public void Switch()
    {
        TextureCoord++;
        TextureCoord %= 2;

        Audio.Play(TextureCoord == 1 ? AudioType.Click : AudioType.Click2);
    }
}