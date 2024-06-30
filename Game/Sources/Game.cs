using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Game : Node3D
{
    private const int LevelCount = 8;
    private static Game _instance = null!;

    private readonly List<Ladder> _ladders = [];
    [Export] private PackedScene _barsScene = null!;
    [Export] private PackedScene _batScene = null!;
    [Export] private PackedScene _bulletScene = null!;
    private Timer _changeLevelTimer = null!;
    [Export] private PackedScene _chestScene = null!;

    private Level _currentLevel = null!;
    [Export] private PackedScene _doorScene = null!;
    [Export] private PackedScene _eyeScene = null!;
    [Export] private PackedScene _ghostScene = null!;
    [Export] private PackedScene _itemDropScene = null!;
    [Export] private PackedScene _ladderScene = null!;
    private int _lastHealth;
    private List<ItemData> _lastItemData = [];
    private Vector3 _lastLadderPosition;
    private Vector3 _lastLadderRotation;
    private int _lastLevelNum;
    private Level[] _levels = null!;
    private Menu _menu = null!;
    [Export] private PackedScene _ogreScene = null!;
    [Export] private PackedScene _particleDeadScene = null!;
    [Export] private PackedScene _particleScene = null!;
    [Export] private PackedScene _torchScene = null!;

    public static Player Player { get; private set; } = null!;

    public static bool HasCheckpoint => _instance._lastLevelNum != 0;

    public override void _Ready()
    {
        _instance = this;

        DisplayServer.WindowSetMinSize(new Vector2I(800, 600));

        Player = GetNode<Player>("Player");
        _changeLevelTimer = GetNode<Timer>("ChangeLevelTimer");
        _menu = GetNode<Menu>("Menu");

        _levels = new Level[LevelCount];

        for (var i = 0; i < _levels.Length; i++)
        {
            _levels[i] = GetNode<Level>("Levels/Level" + (i + 1));
            _levels[i].Generate();

            if (_levels[i].IsVisibleInTree())
            {
                _currentLevel = _levels[i];
                _currentLevel.SetActive(true);
            }
            else
            {
                _levels[i].SetActive(false);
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
        return door;
    }

    public static Bars NewBars(int x, int y, int z, Block[,,] blocks)
    {
        var bars = _instance._barsScene.Instantiate<Bars>();
        bars.Init(x, y, z, blocks);
        return bars;
    }

    public static Chest NewChest(int x, int y, int z, int id)
    {
        var chest = _instance._chestScene.Instantiate<Chest>();
        chest.Init(x, y, z, id);
        return chest;
    }

    public static Particle NewParticle(Vector3 position, Vector3 rotation, Color color)
    {
        var particle = _instance._particleScene.Instantiate<Particle>();
        particle.Init(position, rotation, color);
        _instance.AddChild(particle);
        return particle;
    }

    public static EnemyBat NewBat(int x, int y, int z, string levelName)
    {
        var bat = _instance._batScene.Instantiate<EnemyBat>();
        bat.Init(x, y, z, levelName);
        return bat;
    }

    public static EnemyEye NewEye(int x, int y, int z, string levelName)
    {
        var eye = _instance._eyeScene.Instantiate<EnemyEye>();
        eye.Init(x, y, z, levelName);
        return eye;
    }

    public static EnemyOgre NewOgre(int x, int y, int z, string levelName)
    {
        var ogre = _instance._ogreScene.Instantiate<EnemyOgre>();
        ogre.Init(x, y, z, levelName);
        return ogre;
    }

    public static EnemyGhost NewGhost(int x, int y, int z, string levelName)
    {
        var ghost = _instance._ghostScene.Instantiate<EnemyGhost>();
        ghost.Init(x, y, z, levelName);
        return ghost;
    }

    public static Bullet NewBullet(Vector3 position, Vector3 rotation, Vector3 direction, Color color)
    {
        var bullet = _instance._bulletScene.Instantiate<Bullet>();
        bullet.Init(position, rotation, direction, color);
        _instance.AddChild(bullet);
        return bullet;
    }

    public static ParticleDead NewParticleDead(Vector3 position, Vector3 rotation, Color color)
    {
        var particle = _instance._particleDeadScene.Instantiate<ParticleDead>();
        particle.Init(position, rotation, color);
        _instance.AddChild(particle);
        return particle;
    }

    public static ItemDrop NewItemDrop(Vector3 position, Vector3 rotation, ItemId id)
    {
        var itemDrop = _instance._itemDropScene.Instantiate<ItemDrop>();
        itemDrop.Init(position, rotation, id);
        AddGameObject(itemDrop);
        _instance.AddChild(itemDrop);
        return itemDrop;
    }

    public static void RemoveGameObject(IGameObject gameObject)
    {
        _instance._currentLevel.RemoveGameObject(gameObject);
    }

    public static Color GetBlockColor(Block block)
    {
        return _instance._currentLevel.GetBlockColor(block);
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

        if (id == 8)
        {
            _instance._menu.Active(MenuState.Win);
        }
        else
        {
            var ladder = _instance._ladders.Where(x => x.Id == id).First(x => x.GetParent() != _instance._currentLevel);
            var level = (Level)ladder.GetParent();
            _instance.CallDeferred(nameof(ChangeLevel), level, ladder.GlobalPosition + new Vector3(0, -0.5f, 0) * 3,
                id);
        }
    }

    public static void UpdateLayer(LayerType type)
    {
        switch (type)
        {
            case LayerType.WallPulse:
                _instance._currentLevel.WallPulseLayer.UpdateMesh(_instance._currentLevel);
                break;
            case LayerType.WallKey:
                _instance._currentLevel.WallKeyLayer.UpdateMesh(_instance._currentLevel);
                break;
        }
    }

    public static void SwitchPulseDoor(int id)
    {
        _instance._currentLevel.SwitchDoor(id);
    }

    public static void ShowMenu()
    {
        _instance._menu.Active(MenuState.Normal);
    }

    public static void RemoveLadder(Ladder ladder)
    {
        _instance._ladders.Remove(ladder);
    }

    public static void GoToLastCheckpoint()
    {
        _instance._GoToLastCheckpoint();
    }

    private void ChangeLevel(Level level, Vector3 position, int ladderId)
    {
        level.SetActive(true);
        _instance._currentLevel.SetActive(false);
        _instance._currentLevel = level;
        Player.GlobalPosition = position;
        Player.Velocity = Vector3.Zero;

        var rotation = 0f;

        var levelNum = level.Num;
        rotation = levelNum switch
        {
            2 when ladderId == 1 => -45,
            1 when ladderId == 1 => 180,
            3 when ladderId == 2 => -150,
            1 when ladderId == 2 => -89,
            4 when ladderId == 3 => -180,
            3 when ladderId == 3 => 0,
            5 when ladderId == 4 => -180,
            3 when ladderId == 4 => 0,
            6 when ladderId == 5 => -180,
            5 when ladderId == 5 => 0,
            7 when ladderId == 6 => 28,
            6 when ladderId == 6 => 0,
            8 when ladderId == 7 => -90,
            7 when ladderId == 7 => 0,
            _ => rotation
        };

        var currentRot = Player.GlobalRotation;
        currentRot.Y = Mathf.DegToRad(rotation);
        Player.GlobalRotation = currentRot;

        if (levelNum is 5 or 7 or 8)
            SaveCheckpoint(levelNum, position, currentRot);

        Audio.Play(AudioType.Ladder);
    }

    private static void AddGameObject(IGameObject gameObject)
    {
        _instance._currentLevel.AddGameObject(gameObject);
    }

    private void SaveCheckpoint(int levelNum, Vector3 position, Vector3 rotation)
    {
        if (_lastLevelNum >= levelNum) return;

        _lastLevelNum = levelNum;
        _lastLadderPosition = position;
        _lastLadderRotation = rotation;
        _lastItemData = Inventory.Save();
        _lastHealth = Player.Health;
        Player.Checkpoint();
    }

    private void _GoToLastCheckpoint()
    {
        if (_lastLevelNum == 0) return;

        _currentLevel.SetActive(false);
        Player.SetHealth(_lastHealth);

        Inventory.Reset();
        foreach (var data in _lastItemData)
            Inventory.NewItem(data.Id, data.Count);
        Inventory.SetIndex(0);

        for (var i = _lastLevelNum - 1; i < _levels.Length; i++)
        {
            _levels[i].Reset();
            _levels[i].SetActive(false);
        }

        _changeLevelTimer.Start();
        Player.GlobalPosition = _lastLadderPosition;
        Player.GlobalRotation = _lastLadderRotation;
        _currentLevel = _levels[_lastLevelNum - 1];
        _currentLevel.SetActive(true);
    }
}