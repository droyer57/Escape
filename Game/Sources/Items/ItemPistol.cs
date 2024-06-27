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
        AnimationTime = 0.05f;
    }

    public override bool Use()
    {
        Audio.Play(AudioType.Shoot);
        return base.Use();
    }
}