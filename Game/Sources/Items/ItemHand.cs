using Godot;

namespace Escape.Items;

public sealed class ItemHand : Item
{
    public ItemHand()
    {
        Id = ItemId.Hand;
        Name = "Hand";
        Color = new Color(0xFFC363FF);
        IsInfinite = true;
    }
}