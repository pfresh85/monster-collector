using Godot;

public partial class Trainer : Character
{
    [Export] public Timer WatchTimer;

    public override void _Ready()
    {
        base._Ready();
        WatchTimer.Timeout += OnWatchTimerTimeout;
    }
    public void OnWatchTimerTimeout()
    {
        var rng = new Godot.RandomNumberGenerator();
        rng.Randomize();
        var randomValue = rng.RandiRange(0, 3);
        switch (randomValue)
        {
            case 0:
                ViewDirection = Vector2I.Left;
                break;
            case 1:
                ViewDirection = Vector2I.Right;
                break;
            case 2:
                ViewDirection = Vector2I.Up;
                break;
            case 3:
                ViewDirection = Vector2I.Down;
                break;
        }
        var frameCoords = Sprite.FrameCoords;
        frameCoords.Y = GlobalData.CHARACTER_VIEW_DIRECTIONS[ViewDirection];
        Sprite.FrameCoords = frameCoords;
        RayCast2D.TargetPosition = ViewDirection * ViewDistance;
    }
}