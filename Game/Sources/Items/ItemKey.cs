using Godot;

namespace Escape.Items;

public sealed class ItemKey : Item
{
    public ItemKey()
    {
        Id = ItemId.Key;
        Name = "Key";
        Color = new Color(0xFF4040FF);
    }
}