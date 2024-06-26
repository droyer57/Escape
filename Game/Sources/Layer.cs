using System.Threading;
using Escape.Blocks;
using Godot;

namespace Escape;

public partial class Layer : StaticBody3D
{
    private readonly int[] _back = [7, 5, 4, 6];
    private readonly int[] _bottom = [0, 4, 5, 1];
    private readonly int[] _front = [2, 0, 1, 3];
    private readonly int[] _left = [6, 4, 0, 2];
    private readonly int[] _right = [3, 1, 5, 7];

    private readonly SurfaceTool _surfaceTool = new();

    private readonly int[] _top = [2, 3, 7, 6];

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

    private CollisionShape3D _collisionShape = null!;

    private Level _level = null!;
    private StandardMaterial3D _material = null!;

    private MeshInstance3D _meshInstance = null!;
    [Export] private Texture2D _texture = null!;
    private Thread _thread = null!;
    [Export] private LayerType _type;

    public override void _Ready()
    {
        _meshInstance = GetNode<MeshInstance3D>("Mesh");
        _collisionShape = GetNode<CollisionShape3D>("Collider");

        _material = new StandardMaterial3D
        {
            AlbedoTexture = _texture,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.Nearest,
            VertexColorUseAsAlbedo = true
        };
    }

    public void UpdateMesh(Level level)
    {
        _level = level;

        _thread = new Thread(UpdateMeshThread);
        _thread.Start();
    }

    public void SetActive(bool state)
    {
        _collisionShape.Disabled = !state;
    }

    private void UpdateMeshThread()
    {
        _surfaceTool.Clear();

        _surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

        for (var x = 0; x < _level.Size.X; x++)
        for (var y = 0; y < _level.Size.Y; y++)
        for (var z = 0; z < _level.Size.Z; z++)
            CreateBlock(new Vector3I(x, y, z));

        _surfaceTool.SetMaterial(_material);
        var mesh = _surfaceTool.Commit();

        var shape = mesh.CreateTrimeshShape();
        CallDeferred(nameof(UpdateMeshData), mesh, shape);
    }

    private void UpdateMeshData(ArrayMesh mesh, ConcavePolygonShape3D shape)
    {
        _meshInstance.Mesh = mesh;
        _collisionShape.Shape = shape;
    }

    private void CreateFace(int[] face, Vector3I position, Block block, Color? color = null)
    {
        var textureAtlasSize = new Vector2(_texture.GetWidth() / 16f, _texture.GetHeight() / 16f);
        var uvOffset = new Vector2I(1, 0) * block.TextureCoord / textureAtlasSize;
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
        var block = _level.Blocks[position.X, position.Y, position.Z];
        if (block is BlockAir || block.LayerType != _type) return;

        Color? color = null;

        if (block.Color is not null)
        {
            color = block.Color;
        }
        else
        {
            if (block is BlockFloorGrass)
                color = _level.FloorGrassColor;
            else if (block is BlockWallGrass)
                color = _level.WallGrassColor;
            else if (block is BlockFloorWood)
                color = _level.FloorWoodColor;
            else if (block is BlockWall or BlockWallPulse or BlockWallKey)
                color = _level.WallColor;
            else if (block is BlockFloor or BlockHole)
                color = _level.FloorColor;
        }

        switch (position.Y)
        {
            case 0 when CheckTransparent(position + Vector3I.Up):
                CreateFace(_top, position, block, color);
                break;
            case 2 when CheckTransparent(position + Vector3I.Down):
                CreateFace(_bottom, position, block, color);
                break;
            case 1:
            {
                if (position.X != 0 && CheckTransparent(position + Vector3I.Left))
                    CreateFace(_left, position, block, color);
                if (position.X != _level.Size.X - 1 && CheckTransparent(position + Vector3I.Right))
                    CreateFace(_right, position, block, color);
                if (position.Z != 0 && CheckTransparent(position + Vector3I.Forward))
                    CreateFace(_front, position, block, color);
                if (position.Z != _level.Size.Z - 1 && CheckTransparent(position + Vector3I.Back))
                    CreateFace(_back, position, block, color);
                break;
            }
        }
    }

    private bool CheckTransparent(Vector3I position)
    {
        if (position.X < 0 || position.X >= _level.Size.X) return true;
        if (position.Y < 0 || position.Y >= _level.Size.Y) return true;
        if (position.Z < 0 || position.Z >= _level.Size.Z) return true;

        return _level.Blocks[position.X, position.Y, position.Z] is BlockAir;
    }
}