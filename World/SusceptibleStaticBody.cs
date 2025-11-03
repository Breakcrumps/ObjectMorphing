using Godot;

namespace ObjectMorphing.World;

[GlobalClass]
internal sealed partial class SusceptibleStaticBody : StaticBody3D, ISusceptible
{
  [Export] public TransformApplier? TransformApplier { get; private set; }
}
