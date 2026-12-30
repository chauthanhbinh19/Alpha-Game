// Shader Built-in cho VfxLeafGale.
Shader "GameVfx/LeafGale"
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
float s = 0, hotc = 0;
for (int k = 0; k < 4; k++)
{
    float fk = k;
    float off = sin(p.x * (2.5 + fk * 0.7) - t * 7 + fk * 1.7) * 0.22 * (1 - p.x) * 0.7;
    float w = (0.02 + 0.03 * hash(float2(fk, 1))) * saturate(1 - p.x * p.x) + 0.002;
    float l = smoothstep(w, 0, abs(p.y - off)) * smoothstep(-1, -0.2, p.x);
    s += l * 1.2 + line_(p.y - off, 0.08) * saturate(1 - abs(p.x)) * 0.16;
    hotc += l * saturate(p.x + 0.3);
}
return Add_(lerp(pri, white * 1.2, saturate(hotc - 0.4)) * 1.4, s);
                }
                if (_Mode < 1.5)
                {
float w = 0.1 * u * u + 0.01;
float s = smoothstep(w, w * 0.2, abs(y)) * u + line_(y, 0.22) * u * u * 0.5 + line_(y, 0.025) * u;
s *= smoothstep(1, 0.95, u);
return Add_(lerp(pri, white, saturate(line_(y, w * 0.5) * u * u - 0.15)) * 1.3, s);
                }
                if (_Mode < 2.5)
                {
if (hash(float2(_Seed, 2)) > 0.7) { float s = (spark4(p, 0.04) + halo(r, 30)) * step(r, 1); return Add_(lerp(glow, white, halo(r, 20)) * 1.4, s); }
float body = step(abs(p.y), 0.42 * saturate(1 - p.x * p.x));
if (body <= 0) return float4(0, 0, 0, 0);
return Out(abs(p.y) < 0.04 ? white : p.y > 0 ? pri * 1.25 : pri * 0.7, 1);
                }
                if (_Mode < 3.5)
                {
float kind = hash(float2(_Seed, 6));
if (kind > 0.66)
{
    float ball = step(r, 0.55);
    float shine = halo(length(p - float2(-0.18, 0.2)), 45);
    float3 col = acc * (0.55 + 0.7 * saturate(1 - length(p - float2(-0.15, 0.15)))) + white * shine;
    if (ball > 0) return Out(col, 1);
    return Add_(acc, halo(r, 4) * 0.35 * step(r, 1));
}
if (kind > 0.33)
{
    float body = step(abs(p.y), 0.4 * saturate(1 - p.x * p.x));
    if (body <= 0) return float4(0, 0, 0, 0);
    return Out(abs(p.y) < 0.04 ? white : p.y > 0 ? pri * 1.25 : pri * 0.7, 1);
}
float s = (spark4(p, 0.035) + halo(r, 30) * 1.4) * step(r, 1);
return Add_(lerp(glow, white, halo(r, 20)) * 1.45, s);
                }
                if (_Mode < 4.5)
                {
float pr = _Progress, grow = 1 - pow(1 - pr, 3);
float ang = atan2(p.y, p.x);
float shape = grow * (0.55 + 0.17 * sin(ang * 3 + 1.2) + 0.06 * sin(ang * 5 + t * 6));
float ring = line_(r - shape, 0.035 * (1 - pr) + 0.006);
float s = (ring * 1.6 + spark4(p, 0.02) * 1.4 + halo(r, 66) * 0.99) * (1 - smoothstep(0.45, 1, pr)) * step(r, 1);
return Add_(lerp(pri, white * 1.3, saturate(halo(r, 42) * 0.83 - 0.2)) * 1.4, s);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
