using Godot;
using System.Collections.Generic;
using System.Linq;

namespace Escape;

[Tool]
public partial class BlockManager : Node
{
    public static BlockManager Instance { get; private set; } = null!;

    [Export] public Block Air { get; private set; }
    [Export] public Block Floor { get; private set; }
    [Export] public Block FloorGrass { get; private set; }
    [Export] public Block FloorWood { get; private set; }
    [Export] public Block Wall { get; private set; }
    [Export] public Block WallGrass { get; private set; }

    private readonly Dictionary<Texture2D, Vector2I> _atlasLookup = new();

    private int _gridWidth = 4;
    private int _gridHeight;

    public Vector2I BlockTextureSize { get; } = new(16, 16);

    public Vector2 TextureAtlasSize { get; private set; }

    public StandardMaterial3D LevelMaterial { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        
        var blockTextures = new[] { Air, Floor, FloorGrass, FloorWood, Wall, WallGrass }.Select(x => x.Texture).Where(x => x != null).Select(x => x!)
            .Distinct().ToArray();

        for (var i = 0; i < blockTextures.Length; i++)
        {
            _atlasLookup.Add(blockTextures[i], new Vector2I(i % _gridWidth, Mathf.FloorToInt(i / (float)_gridWidth)));
        }

        _gridHeight = Mathf.CeilToInt(blockTextures.Length / (float)_gridWidth);

        var image = Image.Create(_gridWidth * BlockTextureSize.X, _gridHeight * BlockTextureSize.Y, false,
            Image.Format.Rgb8);
        
        for (var x = 0; x < _gridWidth; x++)
        {
            for (var y = 0; y < _gridHeight; y++)
            {
                var imgIndex = x + y * _gridWidth;

                if (imgIndex >= blockTextures.Length) continue;

                var currentImage = blockTextures[imgIndex].GetImage();
                currentImage.Convert(Image.Format.Rgb8);

                image.BlitRect(currentImage, new Rect2I(Vector2I.Zero, BlockTextureSize),
                    new Vector2I(x, y) * BlockTextureSize);
            }
        }
        
        var textureAtlas = ImageTexture.CreateFromImage(image);

        LevelMaterial = new StandardMaterial3D
        {
            AlbedoTexture = textureAtlas,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.Nearest,
            VertexColorUseAsAlbedo = true
        };

        TextureAtlasSize = new Vector2(_gridWidth, _gridHeight);
        
        GD.Print($"Done loading {blockTextures.Length} images to make {_gridWidth} x {_gridHeight} atlas");
    }

    public Vector2I GetTextureAtlasPosition(Texture2D? texture)
    {
        return texture == null ? Vector2I.Zero : _atlasLookup[texture];
    }
}