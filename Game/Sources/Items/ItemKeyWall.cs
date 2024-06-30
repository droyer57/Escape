using Godot;

public sealed class ItemKeyWall : Item
{
    public ItemKeyWall()
    {
        Id = ItemId.KeyWall;
        Name = "Key Wall";
        Color = new Color(0x00FFFFFF);
    }
}