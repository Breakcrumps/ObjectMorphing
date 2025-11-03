shader_type spatial;

uniform mat3 transform = mat3(
  vec3(1, 0, 0),
  vec3(0, 1, 0),
  vec3(0, 0, 1)
);

void vertex()
{
  vec3 vert_coords = (MODEL_MATRIX * vec4(VERTEX, 0.)).xyz;
  vert_coords *= transform;
  VERTEX = (inverse(MODEL_MATRIX) * vec4(vert_coords, 0.)).xyz;
}
