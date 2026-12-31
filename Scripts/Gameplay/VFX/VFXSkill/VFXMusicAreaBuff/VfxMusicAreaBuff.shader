// Shader Built-in cho VfxMusicAreaBuff.
Shader "GameVfx/MusicAreaBuff"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.8,0.5,1)
        _Primary ("Primary", Color) = (1,0.3,0.1,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.1,0.15,1)
        _Dark ("Dark", Color) = (0.02,0,0.02,1)
        _Intensity ("Intensity", Float) = 3
        _Fade ("Fade", Range(0,1)) = 1
        _ZWrite ("ZWrite", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite [_ZWrite]
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary, _Smoke, _Dark;
            float _Intensity, _Progress, _Fade, _Seed, _Mode, _Glyph;
            sampler2D _Atlas;

            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 viewWS : TEXCOORD1; float3 localN : TEXCOORD2; };

            Varyings vert (appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.localN = UnityObjectToWorldNormal(v.normal);
                o.viewWS = _WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float hash (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float noise (float2 x)
            {
                float2 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + float2(1,1)), f.x), f.y);
            }
            float line_ (float d, float w) { return exp(-abs(d) / w); }
            float4 Out (float3 c, float a) { a = saturate(a * _Fade); return float4(c * a, a); }
            float4 Add_ (float3 c, float s) { s = saturate(s * _Fade); return float4(c * s, s * 0.45); } // phát sáng cộng dồn

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y, hot = min(_Intensity, 3.5), u = i.uv.x;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5, y = p.y;
                float3 white = _Core.rgb * hot * 0.6, glow = _Glow.rgb * 1.35, pri = _Primary.rgb * 1.15;
                float3 acc = _Secondary.rgb * 1.3, dark = _Dark.rgb, smoke = _Smoke.rgb;

                if (_Mode > -0.5 && _Mode < 0.5)
                {
float v = y, env = smoothstep(0, 0.22, u) * smoothstep(1, 0.97, u);
float grain = 0.6 + 0.8 * noise(float2(u * 90 - t * 14 + _Seed, floor((v + 1) * 3)));
float lines = 0, soft = 0;
for (int k = 0; k < 5; k++)
{
    float fk = k;
    float d = v - (fk - 2) * 0.3 - (noise(float2(u * 14 - t * 5, fk)) - 0.5) * 0.05;
    lines += line_(d, 0.028);
    soft += line_(d, 0.11);
}
float tick = step(0.93, noise(float2(u * 60 + _Seed, 3))) * step(abs(v), 0.62) * 0.5;
float spark = step(0.965, hash(floor(float2(u * 120 - t * 30, v * 9)))) * step(abs(v), 0.85) * 1.5;
float s = (lines * grain + soft * 0.16 + tick + spark) * env * (0.35 + u * 0.75);
return Add_(lerp(pri, white, saturate(lines * u - 0.45)) * 1.35, s);
                }
                if (_Mode > 0.5 && _Mode < 1.5)
                {
float g = floor(_Progress + 0.5);
float2 cell = float2(g - floor(g / 4) * 4, floor(g / 4));
float4 tex = tex2D(_Atlas, (cell + i.uv) / float2(4, 3));
float3 tint = _Seed > 1.5 ? acc : _Seed > 0.5 ? glow : pri * 1.15;
float s = tex.r * 1.2 + tex.g * 0.42;
return Add_(lerp(tint, white, saturate(tex.r * (0.1 + i.uv.y * 0.45))) * 1.2, s);
                }
                if (_Mode > 2.5 && _Mode < 3.5)
                {
if (r > 1) return float4(0, 0, 0, 0);
float s = 0;
for (int k = 0; k < 3; k++)
{
    float fk = k;
    float rad = k == 0 ? 0.92 : k == 1 ? 0.68 : 0.3;
    float d = r - rad;
    float staff = line_(d, 0.004) + line_(d - 0.022, 0.004) + line_(d + 0.022, 0.004) + line_(d - 0.044, 0.004) + line_(d + 0.044, 0.004);
    float spin = turn + t * (0.05 + fk * 0.04);
    float marks = step(0.72, noise(float2(spin * (70 - fk * 18), fk * 7))) * step(abs(d), 0.055);
    s += staff * 0.55 + marks * 0.9 + line_(d, 0.05) * 0.25;
}
float n = noise(float2(turn * 14 + r * 9 - t * 1.2, r * 6 - t * 0.4));
float galaxy = smoothstep(0.4, 0.8, n) * smoothstep(0.9, 0.1, r);
float core = exp(-r * r * 22) * 1.4;
float3 col = lerp(lerp(acc * 0.6, pri, saturate(r * 1.4)), white, saturate(s - 1 + core * 0.5));
return Add_(col * 1.3, s + galaxy * 0.45 + core);
                }
                if (_Mode > 5.5 && _Mode < 6.5)
                {
float s = exp(-r * r * 7) * 0.45 + exp(-r * r * 60) * 0.9 + (line_(y, 0.012) * saturate(1 - abs(p.x)) + line_(p.x, 0.012) * saturate(1 - abs(y))) * 0.7;
return Add_(pri, s * step(r, 1) * 0.4);
                }
                if (_Mode > 6.5 && _Mode < 7.5)
                {
float2 g = float2(i.uv.x * 190, i.uv.y * 62);
float dots = smoothstep(0.42, 0.1, length(frac(g) - 0.5));
float2 q = float2(i.uv.x * 22, i.uv.y * 8);
float n = noise(q + float2(t * 0.6, 0)) * 0.65 + noise(q * 2.7 - t) * 0.35;
float edge = 0.16 + (noise(float2(i.uv.x * 34, t * 1.5)) - 0.5) * 0.12;
float hem = line_(i.uv.y - edge, 0.04) + line_(i.uv.y - 0.55 - (n - 0.5) * 0.25, 0.05) * 0.8;
float body = step(edge - 0.03, i.uv.y) * (0.2 + hem * 1.5) * step(n, 0.68) + line_(n - 0.68, 0.025) * step(edge, i.uv.y);
float s = body * (0.12 + dots * 0.75) * smoothstep(1, 0.6, i.uv.y);
return Add_(lerp(pri, white, saturate(hem - 0.8)) * 0.95, s);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
