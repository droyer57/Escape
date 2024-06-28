using System;
using System.Collections.Generic;
using System.Linq;
using Escape.Blocks;
using Godot;

namespace Escape;

public partial class Level : Node3D
{
    public const float ScaleFactor = 3;
    private const uint TorchPixel = 0xFFD800FF;
    public const uint LadderSmallPixel = 0xFF6A0000;
    public const uint LadderLargePixel = 0xFF6B0000;
    public const uint BlockMask = 0xFFFF0000;
    public const uint BlockIdMask = 0x0000FF00;
    private const uint DoorRegularPixel = 0x404040FF;
    private const uint DoorPulsePixel = 0x41410000;
    private const uint BarsPixel = 0x808080FF;
    private const uint ChestPixel = 0xFFFF0000;
    private const uint BatPixel = 0xB6FF00FF;
    private readonly List<Bars> _bars = [];
    private readonly List<Chest> _chests = [];
    private readonly List<Door> _doors = [];
    private readonly List<Enemy> _enemies = [];
    private readonly List<Ladder> _ladders = [];
    private readonly List<IBlockLiquid> _liquidBlocks = [];
    [Export] private bool _hasCeiling = true;

    private Image _levelImage = null!;
    [Export] private Texture2D _levelTexture = null!;
    private Layer _liquidLayer = null!;
    private Timer _liquidTimer = null!;
    private Layer _mainLayer = null!;
    private Torch? _torch;
    private Timer _torchTimer = null!;
    public Layer WallKeyLayer { get; private set; } = null!;
    public Layer WallPulseLayer { get; private set; } = null!;

    [Export] public Color WallColor { get; private set; } = new(1, 1, 1);
    [Export] public Color WallGrassColor { get; private set; } = new(1, 1, 1);
    [Export] public Color FloorColor { get; private set; } = new(1, 1, 1);
    [Export] public Color FloorGrassColor { get; private set; } = new(1, 1, 1);
    [Export] public Color FloorWoodColor { get; private set; } = new(1, 1, 1);

    public Block[,,] Blocks { get; private set; } = null!;
    public Vector3I Size { get; private set; }

    public Vector3 StartPosition { get; private set; }

    public override void _Ready()
    {
        _mainLayer = GetNode<Layer>("MainLayer");
        WallKeyLayer = GetNode<Layer>("WallKeyLayer");
        _liquidLayer = GetNode<Layer>("LiquidLayer");
        WallPulseLayer = GetNode<Layer>("WallPulseLayer");
        _liquidTimer = GetNode<Timer>("LiquidTimer");
        _torchTimer = GetNode<Timer>("TorchTimer");

        _levelImage = _levelTexture.GetImage();
        Size = new Vector3I(_levelImage.GetWidth(), _hasCeiling ? 3 : 2, _levelImage.GetHeight());

        Scale = Vector3.One * ScaleFactor;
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
                Blocks[x, 2, z] = Block.GetCeiling(pixel);
            }

            if (y == 1 && pixel == 0x99C1F1FF) // Temp
                StartPosition = new Vector3(x + 0.5f, y, z + 0.5f) * Scale;
        }

        if (_liquidBlocks.Count > 0)
            _liquidTimer.Timeout += AnimateLiquid;

        GenerateItems();

        _mainLayer.UpdateMesh(this);
        _liquidLayer.UpdateMesh(this);
        WallPulseLayer.UpdateMesh(this);
        WallKeyLayer.UpdateMesh(this);
    }

    public void SetActive(bool state)
    {
        if (state)
            Show();
        else
            Hide();

        _mainLayer.SetActive(state);
        _liquidLayer.SetActive(state);
        WallPulseLayer.SetActive(state);
        WallKeyLayer.SetActive(state);

        if (state)
            _liquidTimer.Start();
        else
            _liquidTimer.Stop();

        if (state && _torch is not null)
            _torchTimer.Start();
        else
            _torchTimer.Stop();

        foreach (var ladder in _ladders)
            ladder.SetActive(state);
        foreach (var door in _doors)
            door.SetActive(state);
        foreach (var bars in _bars)
            bars.SetActive(state);
        foreach (var chest in _chests)
            chest.SetActive(state);
        foreach (var enemy in _enemies)
            enemy.SetActive(state);
    }

    public void SwitchDoor(int id)
    {
        foreach (var door in _doors.Where(x => x.Id == id))
        {
            door.Switch();
            break;
        }
    }

    public Color GetBlockColor(Block block)
    {
        if (block.Color is not null)
            return block.Color.Value;

        return block switch
        {
            BlockFloorGrass => FloorGrassColor,
            BlockWallGrass => WallGrassColor,
            BlockFloorWood => FloorWoodColor,
            BlockWall or BlockWallPulse or BlockWallKey => WallColor,
            BlockFloor or BlockHole => FloorColor,
            _ => Colors.White
        };
    }

    public void RemoveEnemy(Enemy enemy)
    {
        _enemies.Remove(enemy);
    }

    private void GenerateItems()
    {
        for (var x = 0; x < Size.X; x++)
        for (var z = 0; z < Size.Z; z++)
        {
            var pixel = _levelImage.GetPixel(x, z).ToRgba32();
            const int y = 1;

            if (pixel == TorchPixel)
                GenerateTorch(x, y, z);
            else if ((pixel & BlockMask) is LadderSmallPixel or LadderLargePixel)
                GenerateLadder(x, y, z, pixel);
            else if (pixel is DoorRegularPixel || (pixel & BlockMask) is DoorPulsePixel)
                GenerateDoor(x, y, z, pixel);
            else if (pixel == BarsPixel)
                GenerateBars(x, y, z);
            else if ((pixel & BlockMask) == ChestPixel)
                GenerateChest(x, y, z, pixel);
            else if (pixel == BatPixel)
                GenerateBat(x, y, z);
        }

        if (_torch is not null)
            _torchTimer.Timeout += AnimateTorch;
    }

    private void GenerateTorch(int x, int y, int z)
    {
        var torch = Game.NewTorch(x, y, z, Blocks);
        _torch ??= torch;
        AddChild(torch);
    }

    private void GenerateLadder(int x, int y, int z, uint pixel)
    {
        var ladderType = (pixel & BlockMask) switch
        {
            LadderSmallPixel => LadderType.Small,
            LadderLargePixel => LadderType.Large,
            _ => throw new ArgumentOutOfRangeException()
        };

        var id = (pixel & BlockIdMask) >> 8;
        var ladder = Game.NewLadder(x, y, z, ladderType, (int)id);
        _ladders.Add(ladder);
        AddChild(ladder);
    }

    private void GenerateDoor(int x, int y, int z, uint pixel)
    {
        var doorType = DoorType.Regular;
        if (pixel is DoorRegularPixel)
            doorType = DoorType.Regular;
        else if ((pixel & BlockMask) is DoorPulsePixel)
            doorType = DoorType.Pulse;

        var id = (pixel & BlockIdMask) >> 8;
        var door = Game.NewDoor(x, y, z, doorType, Blocks, doorType == DoorType.Pulse ? (int)id : null);
        _doors.Add(door);
        AddChild(door);
    }

    private void GenerateBars(int x, int y, int z)
    {
        var bars = Game.NewBars(x, y, z, Blocks);
        _bars.Add(bars);
        AddChild(bars);
    }

    private void GenerateChest(int x, int y, int z, uint pixel)
    {
        var id = (pixel & BlockIdMask) >> 8;
        var chest = Game.NewChest(x, y, z, (int)id);
        _chests.Add(chest);
        AddChild(chest);
    }

    private void GenerateBat(int x, int y, int z)
    {
        var bat = Game.NewBat(x, y, z);
        _enemies.Add(bat);
        AddChild(bat);
    }

    private void AnimateLiquid()
    {
        foreach (var block in _liquidBlocks)
            block.Animate();

        _liquidLayer.UpdateMesh(this);
    }

    private void AnimateTorch()
    {
        _torch?.Animate();
    }
}