namespace Escape.Blocks;

public sealed class BlockWallPulse : Block
{
    public BlockWallPulse(int id)
    {
        Id = id;

        TextureCoord = 0;
        LayerType = LayerType.WallPulse;
    }

    public int Id { get; }

    public void Switch()
    {
        TextureCoord++;
        TextureCoord %= 2;

        Game.SwitchPulseDoor(Id);

        Audio.Play(TextureCoord == 1 ? AudioType.Click : AudioType.Click2);
    }
}