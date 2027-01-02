// Shader Built-in cho tường hệ Disco (dùng chung cho 3 kiểu Square / Rocky / Hex).
Shader "GameVfx/WallDisco"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.8,0.5,1)
        _Primary ("Primary", Color) = (0.6,0.4,0.2,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.15,0.12,1)
        _Dark ("Dark", Color) = (0.02,0.01,0.01,1)
        [HideInInspector] _Src ("Src", Float) = 1
        [HideInInspector] _Dst ("Dst", Float) = 10
        [HideInInspector] _ZW ("ZWrite", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend [_Src] [_Dst]
            ZWrite [_ZW]
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary, _Smoke, _Dark;
            float _Mode, _Seed, _Fade, _Kind, _Tone;

            float4x4 _ToWall;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; };

            Varyings vert (appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.world = mul(_ToWall, mul(unity_ObjectToWorld, v.vertex)).xyz;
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

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;
                float3 glow = _Glow.rgb, pri = _Primary.rgb, acc = _Secondary.rgb, smoke = _Smoke.rgb, dark = _Dark.rgb;
                float3 white = lerp(_Core.rgb, float3(1, 1, 1), 0.35);
                float3 w = i.world;

                if (_Mode < 0.5) // thân tường: tô 3 bậc sáng + hoa văn theo hệ
                {
                    float3 view = normalize(mul(_ToWall, float4(_WorldSpaceCameraPos, 1)).xyz - w);
                    float3 n = normalize(cross(ddy(w), ddx(w)));
                    if (dot(n, view) < 0) n = -n;
                    float l = dot(n, normalize(float3(-0.45, 0.8, -0.4)));
                    float stone = step(0.5, i.uv.x);
                    float id = frac(i.uv.x * 7.31);
                    float3 base_ = _Tone > 0.5 ? lerp(smoke, pri * 0.55, 0.5) : lerp(pri, glow, 0.35);
                    float3 rock = _Tone > 0.5 ? lerp(dark, smoke * 1.7, 0.55 + id * 0.35) : lerp(smoke * 1.5, pri, 0.35 + id * 0.3);
                    float3 col = lerp(base_, rock, stone);
                    float tone = l > 0.62 ? 1.22 : l > 0.2 ? 0.95 : l > -0.15 ? 0.7 : 0.5;
                    col *= tone * (0.75 + 0.3 * saturate(i.uv.y));
                    if (l > 0.62) col = lerp(col, white, _Tone > 0.5 ? 0.08 : 0.22);
                    col += glow * pow(1 - saturate(dot(n, view)), 3) * 0.45;
                    float2 q = w.xz * 1.3 + w.y * float2(0.9, 1.4);
                    // hoa văn riêng của hệ
                    {
                        float2 g = float2((w.x + w.z) * 9, w.y * 9);
                        float h = hash(floor(g) + floor(t * 3));
                        float grout = step(0.1, frac(g.x)) * step(0.1, frac(g.y));
                        col = lerp(col, h > 0.66 ? white : h > 0.33 ? acc : pri, 0.45 * grout);
                    }
                    return float4(col, 1);
                }
                if (_Mode < 1.5) // đất nứt phát sáng (toạ độ world nên các ô liền nhau)
                {
                    float2 q = w.xz * 2.2;
                    q += float2(noise(q * 1.7), noise(q * 1.7 + 9)) * 0.7;
                    float2 c = floor(q);
                    float f1 = 8, f2 = 8;
                    for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                    {
                        float2 cell = c + float2(x, y);
                        float d = length(cell + float2(hash(cell), hash(cell + 17)) - q);
                        if (d < f1) { f2 = f1; f1 = d; }
                        else if (d < f2) f2 = d;
                    }
                    float edge = f2 - f1;
                    float mask = smoothstep(1, 0.45, r + (noise(q * 2) - 0.5) * 0.5);
                    float crack = smoothstep(0.09, 0.02, edge) * mask;
                    float s = crack + line_(edge, 0.09) * mask * 0.5 + exp(-r * r * 3) * 0.35;
                    return Out(lerp(pri, white, crack * 0.75) * 1.25, saturate(s));
                }
                if (_Mode < 2.5) // cụm khói kiểu hoạt hình: viền cong, hai tông
                {
                    float d = 9;
                    for (int k = 0; k < 6; k++)
                    {
                        float fk = k;
                        float a = fk * 1.047 + _Seed;
                        float2 c = float2(cos(a), sin(a)) * (0.38 + 0.12 * hash(float2(fk, _Seed)));
                        d = min(d, length(p - c) - (0.34 + 0.12 * hash(float2(_Seed, fk)) + 0.04 * sin(t * 2 + fk)));
                    }
                    d = min(d, r - 0.55) + (noise(p * 5 + float2(_Seed, -t * 0.8)) - 0.5) * 0.16;
                    float body = smoothstep(0.02, -0.02, d);
                    float lit = smoothstep(-0.03, 0.03, noise(p * 2.3 + float2(_Seed, -t * 0.4)) - 0.52 + p.y * 0.3);
                    float3 col = _Tone > 0.5 ? lerp(dark, pri * 0.45, lit) : lerp(lerp(smoke, pri, 0.65), lerp(pri, white, 0.55), lit);
                    if (d > -0.07) col = _Tone > 0.5 ? dark * 0.5 : lerp(smoke, pri, 0.4);
                    return Out(col, body * (_Tone > 0.5 ? 0.93 : 0.72));
                }
                if (_Mode < 3.5) // luồng khí bốc lên. _Kind: 0 bụi, 1 lửa, 2 điện, 3 cực quang, 4 tia nước
                {
                    float x = p.x, y = i.uv.y;
                    float side = smoothstep(1, 0.4, abs(x)), up = smoothstep(0, 0.2, y) * (1 - y);
                    float n = noise(float2(x * 2.5 + _Seed, y * 3 - t * 1.6)) * 0.65 + noise(float2(x * 6, y * 7 - t * 3 + _Seed)) * 0.35;
                    float3 col = _Tone > 0.5 ? lerp(dark, pri * 0.8, n) : lerp(pri, glow, n);
                    float a = smoothstep(0.35, 0.75, n) * side * up * 1.2;
                    a = max(a, step(0.72, noise(float2(x * 17 + _Seed, y * 26 - t * 4))) * side * up * step(0.45, n));
                    {
                        float h = noise(float2(x * 2 + _Seed + t * 0.2, 1));
                        col = lerp(lerp(pri, acc, smoothstep(0.3, 0.55, h)), glow, smoothstep(0.55, 0.8, h));
                        a = noise(float2(x * 5 + _Seed, y * 0.8 - t * 0.5)) * side * up * 1.3;
                    }
                    return Out(col, a * 0.85);
                }
                if (_Mode < 4.5) // hạt riêng của hệ
                {
                    {
                        float d = min(length((p - float2(-0.25, -0.5)) * float2(1, 1.4)) - 0.32, max(abs(p.x - 0.03) - 0.07, abs(p.y - 0.15) - 0.65));
                        d = min(d, max(abs(p.y - 0.75 + (p.x - 0.03) * 0.5) - 0.12, abs(p.x - 0.33) - 0.3));
                        return Out(lerp(glow, white, 0.3), smoothstep(0.03, -0.03, d) + exp(-max(d, 0) * 9) * 0.4 * step(r, 1));
                    }
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
