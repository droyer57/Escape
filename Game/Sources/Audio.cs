using System.Collections.Generic;
using System.Threading.Tasks;
using Escape;
using Godot;

public partial class Audio : Node3D
{
    private static Audio _instance = null!;
    [Export] private AudioStreamWav _altar = null!;

    private Dictionary<AudioType, AudioStreamWav> _audioStreamMap = null!;
    [Export] private AudioStreamWav _chest = null!;
    [Export] private AudioStreamWav _click = null!;
    [Export] private AudioStreamWav _click2 = null!;
    [Export] private AudioStreamWav _cut = null!;

    [Export] private AudioStreamWav _death = null!;
    [Export] private AudioStreamWav _hurt = null!;
    [Export] private AudioStreamWav _hurt2 = null!;
    [Export] private AudioStreamWav _key = null!;
    [Export] private AudioStreamWav _kill = null!;
    [Export] private AudioStreamWav _kill2 = null!;
    [Export] private AudioStreamWav _ladder = null!;
    [Export] private AudioStreamWav _potion = null!;
    [Export] private AudioStreamWav _shoot = null!;
    [Export] private AudioStreamWav _splash = null!;

    public override void _Ready()
    {
        _instance = this;

        _audioStreamMap = new Dictionary<AudioType, AudioStreamWav>
        {
            { AudioType.Splash, _splash },
            { AudioType.Death, _death },
            { AudioType.Ladder, _ladder },
            { AudioType.Click, _click },
            { AudioType.Click2, _click2 },
            { AudioType.Cut, _cut },
            { AudioType.Chest, _chest },
            { AudioType.Potion, _potion },
            { AudioType.Shoot, _shoot },
            { AudioType.Hurt, _hurt },
            { AudioType.Hurt2, _hurt2 },
            { AudioType.Kill, _kill },
            { AudioType.Kill2, _kill2 },
            { AudioType.Key, _key },
            { AudioType.Altar, _altar }
        };

        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb(ConfigService.Volume));
    }

    public static void Play(AudioType type)
    {
        var player = new AudioStreamPlayer();
        _instance.AddChild(player);
        player.Stream = _instance._audioStreamMap[type];
        player.Play();

        Task.Run(async () =>
        {
            while (player.Playing)
                await Task.Delay(1000);

            player.QueueFree();
        });
    }
}