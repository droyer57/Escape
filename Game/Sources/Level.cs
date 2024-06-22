using Godot;

namespace Escape;

[Tool]
public partial class Level : StaticBody3D
{
    private readonly SurfaceTool _surfaceTool = new();

    private readonly Vector3I[] _vertices =
    [
        new Vector3I(0, 0, 0),
        new Vector3I(1, 0, 0),
        new Vector3I(0, 1, 0),
        new Vector3I(1, 1, 0),
        new Vector3I(0, 0, 1),
        new Vector3I(1, 0, 1),
        new Vector3I(0, 1, 1),
        new Vector3I(1, 1, 1)
    ];

    private readonly int[] _top = [2, 3, 7, 6];
    private readonly int[] _bottom = [0, 4, 5, 1];
    private readonly int[] _left = [6, 4, 0, 2];
    private readonly int[] _right = [3, 1, 5, 7];
    private readonly int[] _back = [7, 5, 4, 6];
    private readonly int[] _front = [2, 0, 1, 3];

    private MeshInstance3D _meshInstance = null!;
    private CollisionShape3D _collisionShape = null!;

    [Export] private Texture2D _levelTexture = null!;
    [Export] private bool _hasCeiling = true;
    [Export] private Color _floorGrassColor = new(1, 1, 1);
    [Export] private Color _wallGrassColor = new(1, 1, 1);
    private Image _levelImage = null!;

    private Block[,,] _blocks = null!;
    private Vector3I _size;

    public override void _Ready()
    {
        _meshInstance = GetNode<MeshInstance3D>("MeshInstance3D");
        _collisionShape = GetNode<CollisionShape3D>("CollisionShape3D");

        _levelImage = _levelTexture.GetImage();
        _size.X = _levelImage.GetWidth();
        _size.Y = _hasCeiling ? 3 : 2;
        _size.Z = _levelImage.GetHeight();

        Scale = Vector3.One * 3;
    }

    public void Generate()
    {
        _blocks = new Block[_size.X, _size.Y, _size.Z];

        for (var x = 0; x < _size.X; x++)
        {
            for (var y = 0; y < _size.Y; y++)
            {
                for (var z = 0; z < _size.Z; z++)
                {
                    _blocks[x, y, z] = BlockManager.Instance.Air;

                    if (y == 0 || (_hasCeiling && y == _size.Y - 1))
                    {
                        _blocks[x, y, z] = BlockManager.Instance.FloorGrass;
                    }
                    else if (y == 1)
                    {
                        var pixel = _levelImage.GetPixel(x, z);
                        if (pixel.ToRgba32() == 0x93FF9BFF)
                        {
                            _blocks[x, 1, z] = BlockManager.Instance.WallGrass;
                        }
                        else
                        {
                            _blocks[x, 1, z] = BlockManager.Instance.Air;
                        }
                    }
                }
            }
        }

        UpdateMesh();
    }

    private void UpdateMesh()
    {
        _surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

        for (var x = 0; x < _size.X; x++)
        {
            for (var y = 0; y < _size.Y; y++)
            {
                for (var z = 0; z < _size.Z; z++)
                {
                    CreateBlock(new Vector3I(x, y, z));
                }
            }
        }

        _surfaceTool.SetMaterial(BlockManager.Instance.LevelMaterial);
        var mesh = _surfaceTool.Commit();

        _meshInstance.Mesh = mesh;
        _collisionShape.Shape = mesh.CreateTrimeshShape();
    }

    private void CreateFace(int[] face, Vector3I position, Texture2D? texture, Color? color = null)
    {
        var texturePosition = BlockManager.Instance.GetTextureAtlasPosition(texture);
        var textureAtlasSize = BlockManager.Instance.TextureAtlasSize;

        var uvOffset = texturePosition / textureAtlasSize;
        var uvWidth = 1f / textureAtlasSize.X;
        var uvHeight = 1f / textureAtlasSize.Y;

        var uvA = uvOffset + new Vector2(0, 0);
        var uvB = uvOffset + new Vector2(0, uvHeight);
        var uvC = uvOffset + new Vector2(uvWidth, uvHeight);
        var uvD = uvOffset + new Vector2(uvWidth, 0);

        var a = _vertices[face[0]] + position;
        var b = _vertices[face[1]] + position;
        var c = _vertices[face[2]] + position;
        var d = _vertices[face[3]] + position;

        var uvTriangle1 = new[] { uvA, uvB, uvC };
        var uvTriangle2 = new[] { uvA, uvC, uvD };

        var triangle1 = new Vector3[] { a, b, c };
        var triangle2 = new Vector3[] { a, c, d };
        
        _surfaceTool.SetColor(color ?? new Color(1, 1, 1));

        _surfaceTool.AddTriangleFan(triangle1, uvTriangle1);
        _surfaceTool.AddTriangleFan(triangle2, uvTriangle2);
    }

    private void CreateBlock(Vector3I position)
    {
        var block = _blocks[position.X, position.Y, position.Z];
        if (block == BlockManager.Instance.Air) return;

        Color? color = null;
        if (block == BlockManager.Instance.FloorGrass)
        {
            color = _floorGrassColor;
        }
        if (block == BlockManager.Instance.WallGrass)
        {
            color = _wallGrassColor;
        }
        
        if (CheckTransparent(position + Vector3I.Up))
        {
            CreateFace(_top, position, block.Texture, color);
        }

        if (CheckTransparent(position + Vector3I.Down))
        {
            CreateFace(_bottom, position, block.Texture, color);
        }

        if (CheckTransparent(position + Vector3I.Left))
        {
            CreateFace(_left, position, block.Texture, color);
        }

        if (CheckTransparent(position + Vector3I.Right))
        {
            CreateFace(_right, position, block.Texture, color);
        }

        if (CheckTransparent(position + Vector3I.Forward))
        {
            CreateFace(_front, position, block.Texture, color);
        }

        if (CheckTransparent(position + Vector3I.Back))
        {
            CreateFace(_back, position, block.Texture, color);
        }
    }

    private bool CheckTransparent(Vector3I position)
    {
        if (position.X < 0 || position.X >= _size.X) return true;
        if (position.Y < 0 || position.Y >= _size.Y) return true;
        if (position.Z < 0 || position.Z >= _size.Z) return true;

        return _blocks[position.X, position.Y, position.Z] == BlockManager.Instance.Air;
    }
}