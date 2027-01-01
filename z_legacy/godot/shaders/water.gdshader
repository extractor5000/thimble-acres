shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back;

uniform vec4 water_color : source_color = vec4(0.18, 0.50, 0.66, 0.84);
uniform vec4 ice_color : source_color = vec4(0.78, 0.88, 0.95, 0.94);
uniform float u_ice : hint_range(0.0, 1.0) = 0.0;
uniform float wave_speed = 1.4;
uniform float wave_scale = 2.6;

varying vec3 v_world_pos;

void vertex() {
    v_world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
    float w = sin(v_world_pos.x * wave_scale + TIME * wave_speed) *
              cos(v_world_pos.z * wave_scale - TIME * wave_speed * 0.8);
    VERTEX.y += w * 0.025 * (1.0 - u_ice);
}

void fragment() {
    float ripple = sin(v_world_pos.x * 4.5 + TIME * 2.1) * cos(v_world_pos.z * 4.5 - TIME * 1.7);
    float fresnel = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
    vec3 col = mix(water_color.rgb, ice_color.rgb, u_ice);
    col += vec3(0.12, 0.16, 0.20) * fresnel + vec3(0.03) * ripple * (1.0 - u_ice);

    ALBEDO = col;
    ALPHA = mix(water_color.a, ice_color.a, u_ice);
    ROUGHNESS = mix(0.12, 0.30, u_ice);
    METALLIC = 0.06;
}
