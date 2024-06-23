using Godot;

namespace Escape.Blocks;

public sealed class BlockLava : Block, IBlockLiquid
{
    public BlockLava()
    {
        TextureCoord = 0;
        LayerType = LayerType.Liquid;
        Color = Colors.Red;
    }

    public void Animate()
    {
        TextureCoord++;
        TextureCoord %= 3;
    }
}