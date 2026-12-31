// Shader Built-in cho VfxSnowStream.
Shader "GameVfx/SnowStream"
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
            float _Intensity, _Progress, _Fade, _Seed, _Mode;

            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 viewWS : TEXCOORD1; };

            Varyings vert (appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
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

            float halo (float r, float k) { return exp(-r * r * k); }
            float spark4 (float2 p, float w) { return line_(p.y, w) * saturate(1 - abs(p.x)) + line_(p.x, w) * saturate(1 - abs(p.y)); }
            float bolt (float x, float s) { return (noise(float2(x * 7, s)) - 0.5) * 2 + (noise(float2(x * 17, s + 5)) - 0.5) * 0.7; }
            float star5 (float2 p, float k) { return length(p) - k * (0.68 + 0.32 * cos(atan2(p.x, p.y) * 5)); }

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y, hot = min(_Intensity, 3.5), u = i.uv.x;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5, y = p.y;
                float3 white = _Core.rgb * hot * 0.6, glow = _Glow.rgb * 1.35, pri = _Primary.rgb * 1.15;
                float3 acc = _Secondary.rgb * 1.3, dark = _Dark.rgb, smoke = _Smoke.rgb;

                if (_Mode > 4.5 && _Mode < 5.5) // lửa nòng
                {
                    float pr = _Progress, k = turn * 9;
                    float ray = line_((frac(k) - 0.5) * r, 0.025) * step(0.35, hash(float2(floor(k), 3))) * smoothstep(1, 0.1, r);
                    float s = (ray * 1.4 + spark4(p, 0.03) + halo(r, 18 + pr * 40) * 1.6 + line_(r - pr * 0.8, 0.03)) * (1 - pr) * step(r, 1);
                    return Add_(lerp(pri, white, saturate(s - 0.5)) * 1.4, s);
                }
                if (_Mode > 5.5 && _Mode < 6.5) // vệt sáng và vòng sóng dưới đất
                {
                    float pr = _Progress;
                    float ring = line_(r - (0.2 + pr * 0.7), 0.015) + line_(r - (0.1 + pr * 0.5), 0.008) * 0.6;
                    float s = (halo(r, 4) * 0.7 + ring * (1 - pr)) * (1 - pr) * step(r, 1);
                    return Add_(lerp(pri, glow, ring) * 1.2, s);
                }
                if (_Mode > 6.5) // khói
                {
                    float n = noise(p * 2.6 + float2(_Seed, -t)) * 0.65 + noise(p * 5.5 + float2(t * 0.6, _Seed)) * 0.35;
                    float a = smoothstep(1, 0.15, r + (n - 0.5) * 0.9) * smoothstep(0.25, 0.7, n) * (1 - _Progress);
                    return Out(lerp(dark, smoke * 1.9, n), a * 0.7);
                }
                if (_Mode < 0.5)
                {
float w = 0.3 * pow(saturate(1 - p.x * p.x), 1.4);
float core = smoothstep(w, w * 0.2, abs(p.y));
float s = core * 1.6 + line_(p.y, 0.3) * saturate(1 - abs(p.x)) * 0.55;
return Add_(lerp(pri, white, saturate(core * (p.x + 0.7) - 0.3)) * 1.4, s);
                }
                if (_Mode < 1.5)
                {
float s = 0;
for (int k = 0; k < 3; k++)
{
    float fk = k;
    float off = sin(u * (9 + fk * 3) - t * 9 + fk * 2) * 0.45 * (1 - u);
    float w = 0.05 + 0.12 * noise(float2(u * 6 - t * 5, fk));
    s += smoothstep(w, 0, abs(y - off)) * (0.35 + u * 0.5);
}
s = (s + line_(y, 0.2) * u * u * 0.4) * smoothstep(0, 0.3, u) * smoothstep(1, 0.93, u);
return Add_(lerp(lerp(acc, pri, u), white, saturate(s - 1)) * 1.3, s);
                }
                if (_Mode < 2.5)
                {
float a = atan2(p.y, p.x);
float sect = abs(frac(a / 1.0471976) - 0.5) * 1.0471976;
float2 m = float2(cos(0.5236 - sect), sin(0.5236 - sect)) * r;
float s = line_(m.y, 0.05) * step(r, 0.85) + line_((abs(m.y) - (m.x - 0.45)) * 0.7, 0.045) * step(0.45, m.x) * step(m.x, 0.65) + halo(r, 14);
return Add_(lerp(pri, white, 0.7) * 1.4, s * step(r, 1));
                }
                if (_Mode < 3.5)
                {
float a = atan2(p.y, p.x);
float sect = abs(frac(a / 1.0471976) - 0.5) * 1.0471976;
float2 m = float2(cos(0.5236 - sect), sin(0.5236 - sect)) * r;
float s = line_(m.y, 0.05) * step(r, 0.85) + line_((abs(m.y) - (m.x - 0.45)) * 0.7, 0.045) * step(0.45, m.x) * step(m.x, 0.65) + halo(r, 14);
return Add_(lerp(pri, white, 0.7) * 1.4, s * step(r, 1));
                }
                if (_Mode < 4.5)
                {
float pr = _Progress, grow = 1 - pow(1 - pr, 3), k = turn * 11;
float len = (0.45 + 0.55 * hash(float2(floor(k), 3))) * grow;
float spike = step(abs(frac(k) - 0.5), 0.22 * saturate(1 - r / max(len, 0.01))) * step(pr * 0.7, r);
float2 q = p * float2(1, 1.05);
float arc = line_(length(q) - grow * 0.6, 0.02) * step(-0.3, sin(turn * 12.566 + 2));
float n = noise(p * 4 + t * 2);
float cloud = smoothstep(grow * 0.62, 0, r) * (0.4 + n * 0.6);

float s = (spike * 1.3 + arc * 1.5 + cloud + halo(r, 120) * 0.83 * (1 - pr)) * (1 - smoothstep(0.5, 1, pr)) * step(r, 1);
return Add_(lerp(pri, white, saturate(arc + halo(r, 20) - 0.5)) * 1.35, s);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
