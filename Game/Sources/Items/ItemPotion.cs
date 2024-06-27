using Godot;

namespace Escape.Items;

public sealed class ItemPotion : Item
{
    public ItemPotion()
    {
        Id = ItemId.Potion;
        Name = "Potion";
        Color = new Color(0x4AFF47FF);
        AnimationTime = 0.5f;
    }

    public override void Use()
    {
        Audio.Play(AudioType.Potion);
    }
}