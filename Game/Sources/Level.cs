using System.Collections.Generic;
using Escape.Blocks;
using Godot;

namespace Escape;

[Tool]
public partial class Level : Node3D
{
    private readonly List<IBlockLiquid> _liquidBlocks = [];
    [Export] private bool _hasCeiling = true;

    private Image _levelImage = null!;
    [Export] private Texture2D _levelTexture = null!;
    private Timer _liquidAnimationTimer = null!;
    private Layer _liquidLayer = null!;
    private Layer _mainLayer = null!;

    [Export] public Color FloorGrassColor { get; private set; } = new(1, 1, 1);
    [Export] public Color WallGrassColor { get; private set; } = new(1, 1, 1);
    [Export] public Color FloorWoodColor { get; private set; } = new(1, 1, 1);
    public Block[,,] Blocks { get; private set; } = null!;
    public Vector3I Size { get; private set; }

    public override void _Ready()
    {
        _mainLayer = GetNode<Layer>("MainLayer");
        _liquidLayer = GetNode<Layer>("LiquidLayer");
        _liquidAnimationTimer = GetNode<Timer>("LiquidAnimationTimer");

        _levelImage = _levelTexture.GetImage();
        Size = new Vector3I(_levelImage.GetWidth(), _hasCeiling ? 3 : 2, _levelImage.GetHeight());

        Scale = Vector3.One * 3;

        _liquidAnimationTimer.Timeout += AnimateLiquid;
    }

    public void Generate()
    {
        Blocks = new Block[Size.X, Size.Y, Size.Z];

        for (var x = 0; x < Size.X; x++)
        for (var y = 0; y < Size.Y; y++)
        for (var z = 0; z < Size.Z; z++)
        {
            var pixel = _levelImage.GetPixel(x, z).ToRgba32();

            if (y == 0)
            {
                var block = Block.GetFloor(pixel, _hasCeiling);
                Blocks[x, y, z] = block;
                if (block is IBlockLiquid blockLiquid)
                    _liquidBlocks.Add(blockLiquid);
            }
            else if (y == 1)
            {
                Blocks[x, 1, z] = Block.GetWall(pixel);
            }
            else if (_hasCeiling && y == Size.Y - 1)
            {
                Blocks[x, 2, z] = Block.GetCeiling();
            }
        }

        GenerateItems();

        _mainLayer.UpdateMesh(this);
        _liquidLayer.UpdateMesh(this);
    }

    public void GenerateItems()
    {
        for (var x = 0; x < Size.X; x++)
        for (var y = 0; y < Size.Y; y++)
        for (var z = 0; z < Size.Z; z++)
        {
            var pixel = _levelImage.GetPixel(x, z).ToRgba32();

            if (y == 0)
            {
            }
            else if (y == 1)
            {
                if (pixel == 0xFFD800FF)
                {
                    var torch = Game.NewTorch();
                    torch.Init(Blocks, x, y, z);
                    AddChild(torch);
                }
            }
            else if (_hasCeiling && y == Size.Y - 1)
            {
            }
        }
    }

    private void AnimateLiquid()
    {
        foreach (var block in _liquidBlocks)
            block.Animate();

        _liquidLayer.UpdateMesh(this);
    }
}