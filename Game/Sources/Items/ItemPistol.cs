using Godot;

namespace Escape.Items;

public sealed class ItemPistol : Item
{
    public ItemPistol()
    {
        Id = ItemId.Pistol;
        Name = "Pistol";
        Color = new Color(0xEAEAEAFF);
        Count = 20;
    }
}