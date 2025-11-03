using Godot;

namespace ObjectMorphing.World;

[GlobalClass]
internal sealed partial class SusceptibleRigidBody : RigidBody3D, ISusceptible
{
  [Export] public TransformApplier? TransformApplier { get; private set; }
}
