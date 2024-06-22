using Godot;

namespace Escape;

[Tool]
[GlobalClass]
public partial class Block : Resource
{
    [Export] public Texture2D? Texture { get; private set; }
}