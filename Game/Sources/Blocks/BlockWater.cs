using Godot;

namespace Escape.Blocks;

public sealed class BlockWater : Block, IBlockLiquid
{
    public BlockWater()
    {
        TextureCoord = 0;
        LayerType = LayerType.Liquid;
        Color = Colors.Blue;
    }

    public void Animate()
    {
        TextureCoord++;
        TextureCoord %= 3;
    }
}