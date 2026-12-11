using Godot;
using System;

public partial class Character : CharacterBody2D
{
    [Export] public GlobalData.CharacterStyle CharacterStyle { get; set; }
    [Export] public int ViewDistance { get; set; }

    public Vector2 Direction { get; set; }
    public Vector2I ViewDirection { get; set; }
    public RayCast2D RayCast2D { get { return _rayCast2D; } }
    public int Speed { get { return 60; } }
    public bool CanMove { get; set; }
    public Sprite2D Sprite { get { return _sprite; } }
    private Sprite2D _sprite;
    private float _currentHFrame;
    private RayCast2D _rayCast2D;

    public override void _Ready()
    {
        CanMove = true;
        _sprite = GetChild<Sprite2D>(0);
        _sprite.Texture = GD.Load<Texture2D>(GlobalData.CHARACTER_TEXTURE_DATA[CharacterStyle]);
        _rayCast2D = GetNode<RayCast2D>("RayCast2D");
    }

    public void Move()
    {
        Velocity = Direction * Speed;
        MoveAndSlide();
    }

    public void Animate(double delta)
    {
        var frameCoords = _sprite.FrameCoords;
        if (Direction != Vector2.Zero)
        {
            var facingDirection = new Vector2I(Mathf.RoundToInt(Direction.X), Mathf.RoundToInt(Direction.Y));
            frameCoords.Y = GlobalData.CHARACTER_VIEW_DIRECTIONS[facingDirection];
            _currentHFrame += GlobalData.ANIMATION_SPEED * (float)delta;
        }
        else
        {
            _currentHFrame = 0;
        }
        frameCoords.X = (int)_currentHFrame % _sprite.Hframes;
        _sprite.FrameCoords = frameCoords;
        return;
    }
}
