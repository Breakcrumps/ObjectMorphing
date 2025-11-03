using Godot;
using ObjectMorphing.World;

namespace ObjectMorphing.UI;

[GlobalClass]
internal sealed partial class MatrixEdit : TextEdit
{
  [Export] private SusceptibleGroup? _susceptibleGroup;
  
  public override void _Input(InputEvent @event)
  {
    if (@event is not InputEventKey eventKey)
      return;

    if (eventKey.IsActionPressed("MatrixEdit"))
    {
      if (!HasFocus())
        GrabFocus();
      else
        ReleaseFocus();

      AcceptEvent();
    }

    if (!HasFocus())
      return;

    if (eventKey.Keycode == Key.Enter && eventKey.ShiftPressed)
    {
      SubmitMatrix();
      AcceptEvent();
    }
  }

  private void SubmitMatrix()
  {
    string[] elems = Text.StripEdges().Replace('\n', ' ').Split(' ');

    if (elems.Length != 9)
      return;

    float[] nums = new float[9];

    for (int i = 0; i < 9; i++)
    {
      if (!float.TryParse(elems[i], out float num))
        return;

      nums[i] = num;
    }

    Basis mat3 = new(
      new Vector3(nums[0], nums[3], nums[6]),
      new Vector3(nums[1], nums[4], nums[7]),
      new Vector3(nums[2], nums[5], nums[8])
    );

    _susceptibleGroup?.ApplyTransform(mat3);

    Clear();
    ReleaseFocus();
  }
}
