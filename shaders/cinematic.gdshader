shader_type canvas_item;

// Mipmapped screen texture: higher LOD = free blur
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;

group_uniforms chromatic;
uniform float aberration : hint_range(0.0, 0.02) = 0.004;

group_uniforms anamorphic;
uniform float streak_threshold : hint_range(0.0, 1.0) = 0.85;
uniform float streak_intensity : hint_range(0.0, 3.0) = 0.8;
uniform float streak_length : hint_range(0.05, 1.0) = 0.35;   // fraction of screen width
uniform vec3 streak_tint : source_color = vec3(0.35, 0.55, 1.0);

group_uniforms flare;
uniform float flare_threshold : hint_range(0.0, 1.0) = 0.95;
uniform float flare_intensity : hint_range(0.0, 2.0) = 0.1;
uniform int ghost_count : hint_range(0, 8) = 3;
uniform float ghost_dispersal : hint_range(0.0, 1.0) = 0.3;
uniform float flare_chroma : hint_range(0.0, 0.05) = 0.008;

vec3 bright(vec2 uv, float lod, float threshold) {
	vec3 c = textureLod(screen_tex, uv, lod).rgb;
	float peak = max(c.r, max(c.g, c.b));
	return c * smoothstep(threshold, 1.0, peak);
}

// Flare sample with a little color fringing per ghost
vec3 flare_tap(vec2 uv, float weight) {
	vec2 dir = normalize(vec2(0.5) - uv + vec2(0.0001));
	float r = bright(uv + dir * flare_chroma, 4.0, flare_threshold).r;
	float g = bright(uv, 4.0, flare_threshold).g;
	float b = bright(uv - dir * flare_chroma, 4.0, flare_threshold).b;
	return vec3(r, g, b) * weight;
}

void fragment() {
	vec2 uv = SCREEN_UV;
	vec2 centered = uv - vec2(0.5);

	// --- Chromatic aberration: zero at the center, stronger at the edges ---
	vec2 shift = centered * dot(centered, centered) * aberration * 8.0;
	vec3 base;
	base.r = textureLod(screen_tex, uv + shift, 0.0).r;
	base.g = textureLod(screen_tex, uv, 0.0).g;
	base.b = textureLod(screen_tex, uv - shift, 0.0).b;

	// --- Anamorphic streak: thin horizontal line, bright core, long soft tail ---
	vec3 streak = vec3(0.0);
	float total = 0.0;
	const int TAPS = 40;

	float spacing_px = streak_length * float(textureSize(screen_tex, 0).x) / float(TAPS);
	float streak_lod = clamp(log2(max(spacing_px, 1.0)) - 1.0, 0.0, 4.0);   // small blur = thin line

	for (int i = -TAPS; i <= TAPS; i++) {
		float t = float(i) / float(TAPS);
		float w = exp(-abs(t) * 5.0);                 // sharp peak, long faint tail
		vec2 p = uv + vec2(t * streak_length, 0.0);
		streak += bright(p, streak_lod, streak_threshold) * w;
		total += w;
	}
	streak = streak / total * streak_intensity * 5.0;
	streak *= mix(vec3(1.0), streak_tint, 0.5);       // keep half the light's own color

	// --- Pseudo lens flare: ghosts mirrored through the screen center ---
	vec2 flipped = vec2(1.0) - uv;
	vec2 ghost_vec = (vec2(0.5) - flipped) * ghost_dispersal;
	vec3 flare = vec3(0.0);
	for (int i = 0; i < ghost_count; i++) {
		vec2 p = fract(flipped + ghost_vec * float(i));
		float falloff = pow(1.0 - length(vec2(0.5) - p) / 0.7071, 3.0);
		flare += flare_tap(p, falloff);
	}
	flare *= flare_intensity;

	// --- Screen-blend the additions so bright areas never clip harshly ---
	vec3 add = streak + flare;
	vec3 col = vec3(1.0) - (vec3(1.0) - base) * (vec3(1.0) - clamp(add, 0.0, 1.0));

	COLOR = vec4(col, 1.0);
}
