using Godot;

namespace ObjectMorphing.World;

[GlobalClass]
internal sealed partial class SusceptibleGroup : Node
{
  internal void ApplyTransform(Basis transform)
  {
    foreach (Node node in GetChildren())
    {
      if (node is not ISusceptible susceptible)
        continue;

      susceptible.TransformApplier?.ApplyTransform(transform);
    }
  }
}
