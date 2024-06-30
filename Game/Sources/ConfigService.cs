using System.IO;
using Godot;

public partial class ConfigService : Node
{
    private const string FileName = "settings.ini";
    private const string GameSectionName = "game";
    private static readonly ConfigFile ConfigFile = new();

    public static float MouseSensitivity { get; private set; } = 0.3f;
    public static bool Headbob { get; private set; } = true;
    public static bool AutoSwitchChestItem { get; private set; } = true;
    public static float Volume { get; private set; } = 0.5f;

    public override void _Ready()
    {
        var ret = ConfigFile.Load(Path.Combine(OS.GetExecutablePath().GetBaseDir(), FileName));
        if (ret != Error.Ok) return;

        MouseSensitivity = (float)ConfigFile.GetValue(GameSectionName, "mouse_sensitivity", 0.3f);
        Headbob = (bool)ConfigFile.GetValue(GameSectionName, "headbob", true);
        AutoSwitchChestItem = (bool)ConfigFile.GetValue(GameSectionName, "auto_switch_chest_item", true);
        Volume = (float)ConfigFile.GetValue(GameSectionName, "volume", 0.5f);
    }
}