using System;
using System.Collections.Generic;
using System.Linq;
using Escape;
using Escape.Items;
using Godot;

public partial class Inventory : TextureRect
{
    private const int SlotCount = 8;
    private const int MinIndex = 0;
    private const int MaxIndex = SlotCount - 1;
    private static Inventory _instance = null!;

    private readonly Item?[] _items = new Item[SlotCount];

    private int _currentIndex;
    [Export] private Texture2D _cutterTexture = null!;

    [Export] private Texture2D _handTexture = null!;

    [Export] private PackedScene _hearthScene = null!;
    private HBoxContainer _heartsContainer = null!;
    private Label _itemCountLabel = null!;
    private Label _itemNameLabel = null!;
    private Control _itemsControl = null!;

    [Export] private Texture2D _keyTexture = null!;
    [Export] private Texture2D _keyWallTexture = null!;
    [Export] private Texture2D _pistolTexture = null!;
    [Export] private Texture2D _potionTexture = null!;

    private TextureRect _selection = null!;
    private Vector2 _startSelectionPosition;
    public static Item? CurrentItem { get; private set; }

    public override void _Ready()
    {
        _instance = this;

        _selection = GetNode<TextureRect>("Selection");
        _itemsControl = GetNode<Control>("Items");
        _itemNameLabel = GetNode<Label>("ItemName");
        _itemCountLabel = GetNode<Label>("ItemCount");
        _heartsContainer = GetNode<HBoxContainer>("Hearts");
        _startSelectionPosition = _selection.Position;

        UpdateCurrentItem();
    }

    public static void UpdateIndex(int delta)
    {
        _instance._UpdateIndex(delta);
    }

    public static void NewItem(ItemId id, int? count = null)
    {
        _instance._NewItem(id, count);
    }

    public static void TryRemoveCurrentItem()
    {
        _instance._TryRemoveCurrentItem();
    }

    public static bool TryRemoveItem(ItemId id)
    {
        return _instance._TryRemoveItem(id);
    }

    public static void UpdateCurrentItem()
    {
        _instance._UpdateCurrentItem();
    }

    public static void SetIndex(int index)
    {
        _instance._SetIndex(index);
    }

    public static void InitHearts(int health)
    {
        foreach (var child in _instance._heartsContainer.GetChildren())
            child.QueueFree();
        for (var i = 0; i < health; i++)
            AddHearth();
    }

    public static void AddHearth()
    {
        var heart = _instance._hearthScene.Instantiate();
        _instance._heartsContainer.AddChild(heart);
    }

    public static void RemoveHearth()
    {
        var children = _instance._heartsContainer.GetChildren();
        if (children.Count == 0) return;

        _instance._heartsContainer.RemoveChild(children[0]);
    }

    public static Texture2D GetItemTexture(ItemId itemId)
    {
        return _instance._GetItemTexture(itemId);
    }

    public static void Reset()
    {
        for (var i = 0; i < _instance._items.Length; i++)
            _instance._items[i] = null;
        foreach (var child in _instance._itemsControl.GetChildren())
            child.QueueFree();
        SetIndex(0);
        CurrentItem = null;
    }

    public static List<ItemData> Save()
    {
        return _instance._Save();
    }

    private List<ItemData> _Save()
    {
        List<ItemData> data = [];
        foreach (var item in _items)
        {
            if (item is null) continue;
            data.Add(new ItemData { Id = item.Id, Count = item.Count });
        }

        return data;
    }

    private void _TryRemoveCurrentItem()
    {
        TryRemoveItem(_currentIndex);
    }

    private bool _TryRemoveItem(ItemId id)
    {
        for (var i = 0; i < _items.Length; i++)
        {
            var item = _items[i];

            if (item?.Id != id) continue;

            TryRemoveItem(i);
            UpdateCurrentItem();

            return true;
        }

        return false;
    }

    private void TryRemoveItem(int index)
    {
        var item = _items[index];
        if (item is null || item.IsInfinite) return;

        item.Count--;
        if (_currentIndex == index)
            _itemCountLabel.Text = item.Count.ToString();
        if (item.Count == 0)
        {
            _itemsControl.GetChildren().First(x => x.Name == item.Name).QueueFree();
            _items[index] = null;
        }
    }

    private void _UpdateIndex(int delta)
    {
        _currentIndex += delta;
        if (_currentIndex < MinIndex)
            _currentIndex = MaxIndex;
        if (_currentIndex > MaxIndex)
            _currentIndex = MinIndex;

        SetIndex(_currentIndex);
    }

    private void _SetIndex(int index)
    {
        _currentIndex = index;
        _selection.Position = _startSelectionPosition + new Vector2(1, 0) * 16 * _currentIndex;
        UpdateCurrentItem();
    }

    private void _UpdateCurrentItem()
    {
        ItemAnim.ResetAnimation();
        CurrentItem = _items[_currentIndex];
        _itemNameLabel.Text = CurrentItem is not null ? CurrentItem.Name : string.Empty;

        var countText = string.Empty;
        if (CurrentItem is not null)
            countText = CurrentItem.IsInfinite ? "Inf" : CurrentItem.Count.ToString();

        _itemCountLabel.Text = countText;
    }

    private void _NewItem(ItemId id, int? count)
    {
        var index = GetSlot(id);
        var item = Item.Get(id);

        if (_items[index] is not null)
        {
            _items[index]!.Count += item.Count;
        }
        else
        {
            var textureRect = new TextureRect
            {
                Texture = GetItemTexture(id),
                StretchMode = StretchModeEnum.KeepCentered,
                Size = new Vector2(15, 15),
                Name = item.Name,
                Modulate = item.Color,
                Position = Vector2.Zero + new Vector2(1, 0) * 16 * index
            };

            if (id == ItemId.KeyWall)
            {
                textureRect.Scale = new Vector2(1.5f, 1.5f);
                textureRect.Size = new Vector2(10, 10);
                textureRect.Position += new Vector2(0, 1);
            }

            _itemsControl.AddChild(textureRect);
            if (count is not null)
                item.Count = count.Value;
            _items[index] = item;
        }

        if (ConfigService.AutoSwitchChestItem)
            SetIndex(index);
        UpdateCurrentItem();
    }

    private Texture2D _GetItemTexture(ItemId itemId)
    {
        return itemId switch
        {
            ItemId.Potion => _potionTexture,
            ItemId.Cutter => _cutterTexture,
            ItemId.Key => _keyTexture,
            ItemId.Hand => _handTexture,
            ItemId.Pistol => _pistolTexture,
            ItemId.KeyWall => _keyWallTexture,
            _ => throw new ArgumentOutOfRangeException(nameof(itemId), itemId, null)
        };
    }

    private int GetSlot(ItemId id)
    {
        for (var i = 0; i < _items.Length; i++)
            if (_items[i]?.Id == id)
                return i;

        for (var i = 0; i < _items.Length; i++)
            if (_items[i] is null)
                return i;

        throw new Exception();
    }
}