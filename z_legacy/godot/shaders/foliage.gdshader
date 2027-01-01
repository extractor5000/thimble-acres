shader_type spatial;
render_mode cull_disabled;

uniform float u_wind_strength : hint_range(0.0, 2.0) = 0.4;
uniform float u_snow : hint_range(0.0, 1.0) = 0.0;
uniform vec3 snow_color : source_color = vec3(0.92, 0.95, 0.98);

void vertex() {
    float sway = sin(TIME * 2.0 + VERTEX.x * 3.0 + VERTEX.z * 2.5) * 0.05 * u_wind_strength;
    VERTEX.x += sway * max(0.0, VERTEX.y);
}

void fragment() {
    float top_mask = clamp(NORMAL.y, 0.0, 1.0);
    vec3 base_col = COLOR.rgb;
    ALBEDO = mix(base_col, snow_color, u_snow * top_mask * 0.85);
    ROUGHNESS = 0.9;
}
