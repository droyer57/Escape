using System;
using Escape.Items;
using Godot;

public partial class ItemAnim : Control
{
    private static ItemAnim _instance = null!;

    private TextureRect _regularTextureRect = null!;
    private TextureRect _pistolTextureRect = null!;

    [Export] private Texture2D _handAnim0 = null!;
    [Export] private Texture2D _handAnim1 = null!;

    [Export] private Texture2D _potionAnim0 = null!;
    [Export] private Texture2D _potionAnim1 = null!;

    [Export] private Texture2D _cutterAnim0 = null!;
    [Export] private Texture2D _cutterAnim1 = null!;

    [Export] private Texture2D _keyAnim0 = null!;

    [Export] private Texture2D _pistolAnim0 = null!;
    [Export] private Texture2D _pistolAnim1 = null!;
    [Export] private Texture2D _pistolAnim2 = null!;

    private const float HeadbobMoveAmount = 2.06f;
    private const float HeadbobFrequency = 2.4f;
    private float _headbobTime;

    private Vector2 _startRegularPos;
    private Vector2 _startPistolPos;
    private TextureRect? _currentTextureRect;

    public override void _Ready()
    {
        _instance = this;

        _regularTextureRect = GetNode<TextureRect>("Regular");
        _pistolTextureRect = GetNode<TextureRect>("Pistol");

        _startRegularPos = _regularTextureRect.Position;
        _startPistolPos = _pistolTextureRect.Position;
    }

    public override void _Process(double deltaTime)
    {
        var currentItem = Inventory.CurrentItem;

        if (currentItem is null)
        {
            _regularTextureRect.Hide();
            _pistolTextureRect.Hide();
            return;
        }

        var lastTextureRect = _currentTextureRect;
        _currentTextureRect = GetTextureRect(currentItem.Id);
        if (lastTextureRect is not null && _currentTextureRect != lastTextureRect)
            lastTextureRect.Hide();

        _currentTextureRect.Show();
        _currentTextureRect.Modulate = currentItem.Color;

        if (currentItem.Id is ItemId.Hand)
        {
            _currentTextureRect.Texture = _handAnim0;
        }
        else if (currentItem.Id is ItemId.Potion)
        {
            _currentTextureRect.Texture = _potionAnim0;
        }
        else if (currentItem.Id is ItemId.Cutter)
        {
            _currentTextureRect.Texture = _cutterAnim0;
        }
        else if (currentItem.Id is ItemId.Key or ItemId.KeyWall)
        {
            _currentTextureRect.Texture = _keyAnim0;
        }
        else if (currentItem.Id is ItemId.Key or ItemId.Pistol)
        {
            _currentTextureRect.Texture = _pistolAnim0;
        }

        _headbobTime += (float)deltaTime * Game.Player.Velocity.Length();
        _currentTextureRect.Position = GetStartPos(currentItem.Id) + new Vector2(
            MathF.Cos(_headbobTime * HeadbobFrequency * 0.5f) * HeadbobMoveAmount,
            MathF.Sin(_headbobTime * HeadbobFrequency) * HeadbobMoveAmount
        );
    }

    private TextureRect GetTextureRect(ItemId id)
    {
        return id is ItemId.Pistol ? _pistolTextureRect : _regularTextureRect;
    }

    private Vector2 GetStartPos(ItemId id)
    {
        return id is ItemId.Pistol ? _startPistolPos : _startRegularPos;
    }
}