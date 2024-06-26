using Godot;

namespace Escape.Blocks;

public abstract class Block
{
    public int TextureCoord { get; protected set; }
    public LayerType LayerType { get; protected set; } = LayerType.Main;
    public Color? Color { get; protected set; }

    public static Block GetCeiling(uint color)
    {
        if ((color & Level.BlockMask) is Level.LadderLargePixel)
            return new BlockHole();

        return new BlockFloor();
    }

    public static Block GetFloor(uint color, bool hasCeiling)
    {
        Block? block = color switch
        {
            0x653A00FF => new BlockFloorWood(),
            0x0000FFFF => new BlockWater(),
            0x7F0000FF => new BlockLava(),
            _ => null
        };

        if (block is not null) return block;

        if ((color & Level.BlockMask) is Level.LadderSmallPixel)
            return new BlockHole();

        if (hasCeiling) return new BlockFloor();
        return new BlockFloorGrass();
    }

    public static Block GetWall(uint color)
    {
        Block? block = color switch
        {
            0x93FF9BFF => new BlockWallGrass(),
            0xFFFFFFFF => new BlockWall(),
            _ => null
        };

        if (block is not null)
            return block;

        if ((color & Level.BlockMask) is 0x42420000)
            return new BlockWallPulse((int)(color & Level.BlockIdMask) >> 8);
        if ((color & Level.BlockMask) is 0x43430000)
            return new BlockWallKey((int)(color & Level.BlockIdMask) >> 8);

        return new BlockAir();
    }
}