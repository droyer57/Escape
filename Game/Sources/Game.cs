using System;
using System.Collections.Generic;
using System.Linq;
using Escape;
using Escape.Blocks;
using Godot;

public partial class Game : Node3D
{
    private static Game _instance = null!;
    private readonly List<Door> _doors = [];

    private readonly List<Ladder> _ladders = [];
    [Export] private PackedScene _barsScene = null!;
    private Timer _changeLevelTimer = null!;

    private Level _currentLevel = null!;
    [Export] private PackedScene _doorScene = null!;
    [Export] private PackedScene _ladderScene = null!;
    private Level _level1 = null!;
    private Level _level2 = null!;
    [Export] private PackedScene _torchScene = null!;

    public static Player Player { get; private set; } = null!;

    public override void _Ready()
    {
        _instance = this;

        Player = GetNode<Player>("Player");
        _changeLevelTimer = GetNode<Timer>("ChangeLevelTimer");

        _level1 = GetNode<Level>("Level1");
        _level2 = GetNode<Level>("Level2");

        _level1.Generate();
        _level2.Generate();

        for (var i = 1; i <= 2; i++)
        {
            var level = GetLevel(i);

            if (level.IsVisibleInTree())
            {
                _currentLevel = level;
                _currentLevel.SetActive(true);
            }
            else
            {
                level.SetActive(false);
            }
        }

        Player.GlobalPosition = _currentLevel.StartPosition;
    }

    public static Torch NewTorch(int x, int y, int z, Block[,,] blocks)
    {
        var torch = _instance._torchScene.Instantiate<Torch>();
        torch.Init(blocks, x, y, z);
        return torch;
    }

    public static Ladder NewLadder(int x, int y, int z, LadderType type, int id)
    {
        var ladder = _instance._ladderScene.Instantiate<Ladder>();
        _instance._ladders.Add(ladder);
        ladder.Init(new Vector3(x, y, z), type, id);
        return ladder;
    }

    public static Door NewDoor(int x, int y, int z, DoorType type, Block[,,] blocks, int? id)
    {
        var door = _instance._doorScene.Instantiate<Door>();
        door.Init(x, y, z, type, blocks, id);
        if (type == DoorType.Pulse)
            _instance._doors.Add(door);
        return door;
    }

    public static Bars NewBars(int x, int y, int z, Block[,,] blocks)
    {
        var bars = _instance._barsScene.Instantiate<Bars>();
        bars.Init(x, y, z, blocks);
        return bars;
    }

    public static Block GetBlock(int x, int y, int z)
    {
        if (x < 0 || x >= _instance._currentLevel.Size.X) return new BlockAir();
        if (y < 0 || y >= _instance._currentLevel.Size.Y) return new BlockAir();
        if (z < 0 || z >= _instance._currentLevel.Size.Z) return new BlockAir();

        return _instance._currentLevel.Blocks[x, y, z];
    }

    public static void ChangeLevel(int id)
    {
        if (!_instance._changeLevelTimer.IsStopped()) return;
        _instance._changeLevelTimer.Start();

        var ladder = _instance._ladders.Where(x => x.Id == id).First(x => x.GetParent() != _instance._currentLevel);
        var level = (Level)ladder.GetParent();
        _instance.CallDeferred(nameof(ChangeLevel), level, ladder.GlobalPosition + new Vector3(0.5f, 0, 0.5f) * 3, id);
    }

    public static void UpdateLayer(LayerType type)
    {
        if (type is LayerType.WallPulse)
            _instance._currentLevel.WallPulseLayer.UpdateMesh(_instance._currentLevel);
    }

    public static void SwitchPulseDoor(int id)
    {
        foreach (var door in _instance._doors.Where(door => door.Id == id))
        {
            door.Switch();
            break;
        }
    }

    private Level GetLevel(int num)
    {
        return num switch
        {
            1 => _level1!,
            2 => _level2!,
            _ => throw new ArgumentOutOfRangeException(nameof(num), num, null)
        };
    }

    private void ChangeLevel(Level level, Vector3 position, int ladderId)
    {
        level.SetActive(true);
        _instance._currentLevel.SetActive(false);
        _instance._currentLevel = level;
        Player.GlobalPosition = position;

        var rotation = 0f;
        var name = (string)_instance._currentLevel.Name;
        var levelNum = name[^1] - '0';

        rotation = levelNum switch
        {
            2 when ladderId == 1 => -45,
            1 when ladderId == 1 => 180,
            _ => rotation
        };

        var currentRot = Player.GlobalRotation;
        currentRot.Y = Mathf.DegToRad(rotation);
        Player.GlobalRotation = currentRot;

        Audio.Play(AudioType.Ladder);
    }
}