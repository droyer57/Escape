using System;
using Godot;

namespace Escape.Items;

public abstract class Item
{
    public ItemId Id { get; protected set; }
    public string Name { get; protected init; } = null!;
    public Color Color { get; protected init; }
    public int Count { get; set; } = 1;
    public bool IsInfinite { get; protected init; }
    public float AnimationTime { get; set; } = 0.2f;

    public static Item Get(ItemId itemId)
    {
        return itemId switch
        {
            ItemId.Pistol => new ItemPistol(),
            ItemId.Cutter => new ItemCutter(),
            ItemId.Key => new ItemKey(),
            ItemId.Potion => new ItemPotion(),
            ItemId.Hand => new ItemHand(),
            ItemId.KeyWall => new ItemKeyWall(),
            _ => throw new ArgumentOutOfRangeException(nameof(itemId), itemId, null)
        };
    }

    public virtual bool Use()
    {
        return true;
    }
}