using Godot;

public partial class Player : Character
{

    public override void _Ready()
    {
        base._Ready();
        RayCast2D.TargetPosition = ViewDirection * ViewDistance;
    }

    public override void _Process(double delta)
    {
        GetInput();
        if (CanMove)
        {
            Move();
            Animate(delta);
            UpdateViewDirection();
        }

    }

    public void GetInput()
    {
        this.Direction = Input.GetVector("left", "right", "up", "down");
    }

    public void UpdateViewDirection()
    {
        if (Direction != Vector2.Zero)
        {
            int y;
            if (Direction.X == 0)
            {
                y = Mathf.RoundToInt(Direction.Y);
            }
            else
            {
                y = 0;
            }
            ViewDirection = new Vector2I(Mathf.RoundToInt(Direction.X), y);
            RayCast2D.TargetPosition = ViewDirection * ViewDistance;
        }
    }
}