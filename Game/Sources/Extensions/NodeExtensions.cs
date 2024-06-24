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
}