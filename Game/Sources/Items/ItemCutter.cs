using Godot;

public sealed class ItemCutter : Item
{
    public ItemCutter()
    {
        Id = ItemId.Cutter;
        Name = "Cutter";
        Color = new Color(0xCCCCCCFF);
        IsInfinite = true;
    }
}