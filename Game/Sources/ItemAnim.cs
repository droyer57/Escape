using System;
using Escape.Items;
using Godot;

public partial class ItemAnim : Control
{
    private const float ItemMoveAmount = 2.06f;
    private const float ItemFrequency = 2.4f;
    private static ItemAnim _instance = null!;
    private float _animationTime;

    private int _currentAnimIndex;
    private TextureRect? _currentTextureRect;
    [Export] private Texture2D[] _cutterAnimTextures = null!;

    [Export] private Texture2D[] _handAnimTextures = null!;
    private float _headbobTime;
    private bool _isAnimating;
    [Export] private Texture2D[] _keyAnimTextures = null!;
    [Export] private Texture2D[] _pistolAnimTextures = null!;
    private TextureRect _pistolTextureRect = null!;
    [Export] private Texture2D[] _potionAnimTextures = null!;

    private TextureRect _regularTextureRect = null!;
    private Vector2 _startPistolPos;

    private Vector2 _startRegularPos;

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

        _currentTextureRect.Texture = currentItem.Id switch
        {
            ItemId.Hand => _handAnimTextures[_currentAnimIndex],
            ItemId.Potion => _potionAnimTextures[_currentAnimIndex],
            ItemId.Cutter => _cutterAnimTextures[_currentAnimIndex],
            ItemId.Key or ItemId.KeyWall => _keyAnimTextures[_currentAnimIndex],
            ItemId.Key or ItemId.Pistol => _pistolAnimTextures[_currentAnimIndex],
            _ => _currentTextureRect.Texture
        };

        _headbobTime += (float)deltaTime * Game.Player.Velocity.Length();
        _currentTextureRect.Position = GetStartPos(currentItem.Id) + new Vector2(
            MathF.Cos(_headbobTime * ItemFrequency * 0.5f) * ItemMoveAmount,
            MathF.Sin(_headbobTime * ItemFrequency) * ItemMoveAmount
        );

        if (_isAnimating)
        {
            _animationTime += (float)deltaTime;
            if (_animationTime >= currentItem.AnimationTime)
            {
                _animationTime = 0;
                _currentAnimIndex++;
                if (_currentAnimIndex >= GetAnimationLength(currentItem.Id))
                {
                    _currentAnimIndex = 0;
                    _isAnimating = false;
                    Inventory.UpdateCurrentItem();
                }
            }
        }
    }

    public static void Animate()
    {
        ResetAnimation();

        if (Inventory.CurrentItem is null) return;

        var animLength = _instance.GetAnimationLength(Inventory.CurrentItem.Id);
        if (animLength == 1) return;

        _instance._isAnimating = true;
        _instance._currentAnimIndex++;
    }

    public static void ResetAnimation()
    {
        _instance._currentAnimIndex = 0;
        _instance._isAnimating = false;
    }

    private TextureRect GetTextureRect(ItemId id)
    {
        return id is ItemId.Pistol ? _pistolTextureRect : _regularTextureRect;
    }

    private Vector2 GetStartPos(ItemId id)
    {
        return id is ItemId.Pistol ? _startPistolPos : _startRegularPos;
    }

    private int GetAnimationLength(ItemId id)
    {
        return id switch
        {
            ItemId.Pistol => _pistolAnimTextures.Length,
            ItemId.Cutter => _cutterAnimTextures.Length,
            ItemId.Key => _keyAnimTextures.Length,
            ItemId.Potion => _potionAnimTextures.Length,
            ItemId.Hand => _handAnimTextures.Length,
            ItemId.KeyWall => _keyAnimTextures.Length,
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
        };
    }
}