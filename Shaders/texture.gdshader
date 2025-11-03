shader_type spatial;

uniform float frequency = 5.;
uniform sampler2D albedo_texture : source_color;

void fragment()
{
  vec4 tex = texture(albedo_texture, UV * frequency);
  
  ALBEDO = tex.rgb;
  ALPHA = tex.a;
}