using Godot;

namespace ObjectMorphing;

[GlobalClass]
internal sealed partial class Character : CharacterBody3D
{
  [Export] private Camera? _camera;
  
  [Export] private float _moveSpeed = 10f;
  [Export] private float _runSpeed = 15f;
  [Export] private float _g = 9.8f;

  public override void _Ready()
    => _g /= Engine.PhysicsTicksPerSecond;

  public override void _PhysicsProcess(double delta)
  {
    if (_camera is null)
      return;
    
    float speed = Input.IsActionPressed("Run") ? _runSpeed : _moveSpeed;

    Vector2 horizontalVelocity = (
      Input.GetVector("Left", "Right", "Up", "Down")
        .Normalized()
        .Rotated(-_camera.GlobalRotation.Y)
    ) * speed;

    float verticalVelocity = (
      IsOnFloor()
      ? Input.IsActionJustPressed("Jump")
      ? 5f : 0f
      : Velocity.Y - _g
    );

    Velocity = new Vector3(horizontalVelocity.X, verticalVelocity, horizontalVelocity.Y);

    MoveAndSlide();
  }
}
