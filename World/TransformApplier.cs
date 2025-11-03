using Godot;

namespace ObjectMorphing.World;

[GlobalClass]
internal sealed partial class TransformApplier : Node
{
  [Export] public MeshInstance3D? Mesh { get; private set; }
  
  public void ApplyTransform(Basis transform)
  {
    if (Mesh is null)
      return;

    Material material = Mesh.Mesh.SurfaceGetMaterial(0);

    for (; material is not null; material = material.NextPass)
    {
      if (material is not ShaderMaterial shader)
        continue;

      if (shader.Shader.ResourcePath != "res://Shaders/deformer.gdshader")
        continue;

      shader.SetShaderParameter("transform", transform);
    }
  }
}
