using System;
using System.Collections.Generic;
using Escape.Blocks;
using Godot;

namespace Escape;

[Tool]
public partial class Level : Node3D
{
    [Export] private Texture2D _levelTexture = null!;
    [Export] private bool _hasCeiling = true;
    
    [Export] public Color FloorGrassColor { get; private set; } = new(1, 1, 1);
    [Export] public Color WallGrassColor { get; private set; } = new(1, 1, 1);
    
    private Image _levelImage = null!;
    public Block[,,] Blocks { get; private set; } = null!;
    public Vector3I Size { get; private set; }

    private Layer _mainLayer = null!;
    private Layer _liquidLayer = null!;

    private readonly List<BlockWater> _waterBlocks = [];

    public override void _Ready()
    {
        _mainLayer = GetNode<Layer>("MainLayer");
        _liquidLayer = GetNode<Layer>("LiquidLayer");
        
        _levelImage = _levelTexture.GetImage();
        Size = new Vector3I(_levelImage.GetWidth(), _hasCeiling ? 3 : 2, _levelImage.GetHeight());

        Scale = Vector3.One * 3;
    }

    // private double _time;
    // public override void _Process(double deltaTime)
    // {
    //     _time += deltaTime;
    //     if (_time >= 0.5f)
    //     {
    //         foreach (var waterBlock in _waterBlocks)
    //         {
    //             waterBlock.Animate();
    //         }
    //         
    //         _liquidLayer.UpdateMesh(this);
    //         _time = 0;
    //     }
    // }

    public void Generate()
    {
        Blocks = new Block[Size.X, Size.Y, Size.Z];

        for (var x = 0; x < Size.X; x++)
        {
            for (var y = 0; y < Size.Y; y++)
            {
                for (var z = 0; z < Size.Z; z++)
                {
                    Blocks[x, y, z] = new BlockAir();
                    var pixel = _levelImage.GetPixel(x, z).ToRgba32();

                    if (y == 0 || (_hasCeiling && y == Size.Y - 1))
                    {
                        Blocks[x, y, z] = Block.GetFloor(pixel, _hasCeiling);
                        if (Blocks[x, y, z] is BlockWater blockWater)
                        {
                            _waterBlocks.Add(blockWater);
                        }
                    }
                    else if (y == 1)
                    {
                        Blocks[x, 1, z] = Block.GetWall(pixel);
                    }
                }
            }
        }

        _mainLayer.UpdateMesh(this);
        _liquidLayer.UpdateMesh(this);
    }
}