shader_type spatial;

uniform float u_fade : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    int x = int(FRAGCOORD.x) % 4;
    int y = int(FRAGCOORD.y) % 4;
    float bayer[16] = float[16](
        0.0625, 0.5625, 0.1875, 0.6875,
        0.8125, 0.3125, 0.9375, 0.4375,
        0.2500, 0.7500, 0.1250, 0.6250,
        1.0000, 0.5000, 0.8750, 0.3750
    );
    if (u_fade < bayer[y * 4 + x]) {
        discard;
    }
    ALBEDO = COLOR.rgb;
    ROUGHNESS = 0.88;
}
