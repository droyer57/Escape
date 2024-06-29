using Escape;
using Escape.Extensions;
using Escape.Items;
using Godot;

public partial class ItemDrop : Area3D, IGameObject
{
    private CollisionShape3D _collider = null!;
    private ItemId _id;
    private Sprite3D _sprite = null!;
    private Vector3 _velocity;

    private bool IsOnFloor => Position.Y < 3.3f;

    public void SetActive(bool state)
    {
        _collider.Disabled = !state;
        SetProcess(state);
        if (state)
            Show();
        else
            Hide();
    }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double deltaTime)
    {
        this.LookToPlayer();

        if (!IsOnFloor)
            _velocity.Y -= 10 * (float)deltaTime;
        else
            _velocity.Y = 0;

        Position += _velocity * (float)deltaTime;
    }

    public void Init(Vector3 position, ItemId id)
    {
        Position = position;
        _id = id;

        _sprite = GetNode<Sprite3D>("Sprite");
        _collider = GetNode<CollisionShape3D>("Collider");

        _sprite.Texture = Inventory.GetItemTexture(id);
        _sprite.Modulate = Item.Get(id).Color;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is not Player) return;

        Inventory.NewItem(_id);
        Audio.Play(AudioType.Key);
        Game.RemoveGameObject(this);
        QueueFree();
    }
}