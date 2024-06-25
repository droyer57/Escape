using Escape.Blocks;
using Godot;

namespace Escape.Extensions;

public static class NodeExtensions
{
    public static void LookToPlayer(this Node3D node)
    {
        var direction = (node.GlobalPosition - Game.Player.GlobalPosition).Normalized();
        direction.Y = 0;
        var rotationY = Mathf.Atan2(direction.X, direction.Z);
        node.Rotation = new Vector3(0, rotationY, 0);
    }

    public static Block GetBlock(this Node3D _, int x, int y, int z, Block[,,] blocks)
    {
        if (x < 0 || x >= blocks.GetLength(0)) return new BlockAir();
        if (y < 0 || y >= blocks.GetLength(1)) return new BlockAir();
        if (z < 0 || z >= blocks.GetLength(2)) return new BlockAir();

        return blocks[x, y, z];
    }

    public static void Rotate(this Node3D node)
    {
        node.RotateY(Mathf.DegToRad(-90));
        var position = node.Position;
        position.X += 1;
        node.Position = position;
    }
}