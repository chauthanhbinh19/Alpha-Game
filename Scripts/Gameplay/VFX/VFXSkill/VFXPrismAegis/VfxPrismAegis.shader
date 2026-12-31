// Shader Built-in cho VfxPrismAegis.
Shader "GameVfx/PrismAegis"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.8,0.5,1)
        _Primary ("Primary", Color) = (1,0.3,0.1,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.1,0.15,1)
        _Dark ("Dark", Color) = (0.02,0,0.02,1)
        _Hit ("Hit", Vector) = (0,0,1,9)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary, _Smoke, _Dark, _Hit;
            float _Intensity, _Progress, _Fade, _Seed, _Mode;

            struct Varyings
            {
                float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 local : TEXCOORD1;
                float3 normalWS : TEXCOORD2; float3 viewWS : TEXCOORD3;
            };

            Varyings vert (appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.local = v.vertex.xyz;
                o.normalWS = UnityObjectToWorldNormal(v.normal);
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

            float noise3 (float3 x)
            {
                float k = floor(x.z), f = frac(x.z);
                f = f * f * (3 - 2 * f);
                return lerp(noise(x.xy + k * float2(17.3, 9.1)), noise(x.xy + (k + 1) * float2(17.3, 9.1)), f);
            }

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y, hot = min(_Intensity, 3.5);
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;
                float2 ring = float2(cos(i.uv.x * 6.2831853), sin(i.uv.x * 6.2831853));
                float rim = pow(saturate(1 - abs(dot(normalize(i.normalWS + 1e-5), normalize(i.viewWS)))), 2);
                float3 white = _Core.rgb * hot * 0.65, glow = _Glow.rgb * 1.4, pri = _Primary.rgb * 1.15;
                float3 acc = _Secondary.rgb * 1.3, dark = _Dark.rgb;
                if (_Mode < 0.5) // mặt cầu
                {
                    float3 n = normalize(i.local);
                    float ang = atan2(n.z, n.x), edge = pow(saturate(1 - abs(dot(normalize(i.normalWS), normalize(i.viewWS)))), 2.2);
                    float s = 0, hotc = 0, tint = 0;
float2 g = float2(ang * 2.5465 + t * 0.15, n.y * 5.5);
g.x += g.y * 0.5;
float2 c = floor(g), f = frac(g);
float upper = step(f.y, f.x);
float h = hash(c * 2 + upper);
float e = min(min(upper > 0 ? f.y : f.x, abs(f.x - f.y)), upper > 0 ? 1 - f.x : 1 - f.y);
float blink = 0.6 + 0.4 * sin(t * 2 + h * 30);
s = (step(0.45, h) * (h - 0.35) * 1.3 * blink + line_(e, 0.02) * 0.25) * smoothstep(-0.9, 0.2, n.y);
tint = step(0.72, h);
hotc = step(0.92, h) * blink * 0.45;
                    float base_ = smoothstep(-0.25, -1, n.y);
                    float shield = pow(edge, 2) * 1.1 + line_(edge - 0.97, 0.06) * 0.8;
                    float dist = distance(n, _Hit.xyz);
                    float wave = line_(dist - _Hit.w * 2.5, 0.1) * saturate(1 - _Hit.w * 1.4);
                    float3 col = lerp(pri * 0.75, acc * 0.8, saturate(tint));
                    col = lerp(col, glow, saturate(shield + base_ * 0.6 + s * 0.4));
                    col = lerp(col, white, saturate(shield - 0.75 + hotc + wave));
                    float al = 0.16 + shield * 0.75 + base_ * 0.28 + s * (0.3 + edge * 0.5) + hotc * 0.6 + wave;
                    return Out(col * 1.15, al);
                }
                if (_Mode < 1.5) // hào quang và phụ kiện quanh khiên
                {
                    float d = r / 0.667, ang = turn * 6.2831853, s = 0, hotc = 0;
                    float soft = exp(-abs(d - 1.02) * 9) * 0.55 * step(0.93, d) + exp(-max(d - 1, 0) * 4) * 0.12 * step(1, d);
float k = turn * 34 + t * 0.4;
float h = hash(float2(floor(fmod(k, 34)), 5));
float2 q = float2(frac(k) - 0.5, (d - 1.04 - h * 0.14) * 7);
float tri = max(abs(q.x) * 1.7 + q.y * 0.9, -q.y * 1.6);
s = step(tri, 0.55) * step(0.35, h) * (0.45 + h * 0.6);
hotc = step(tri, 0.25) * step(0.75, h) * 0.6;
                    float3 col = lerp(lerp(pri, glow, soft), white, saturate(hotc));
                    return Out(col * 1.2, saturate(soft + s) * smoothstep(1.5, 1.3, d) * _Progress);
                }
                if (_Mode < 2.5) // vòng sáng dưới chân
                {
                    if (r > 1) return float4(0, 0, 0, 0);
                    float sw = turn * 6.2831853 + r * 7 - t * 1.6;
                    float cloud = noise(float2(cos(sw), sin(sw)) * 2 + r * 3);
                    float s = line_(r - 0.95, 0.02) + line_(r - 0.72, 0.015) * 0.8 + smoothstep(0.55, 0.9, cloud) * 0.45 * (1 - r * 0.5) + (1 - r) * 0.3;

                    return Out(lerp(pri, white, saturate(s - 0.8)) * 1.2, saturate(s * 0.75) * _Progress);
                }
                if (_Mode < 3.5) // đốm sáng
                {
                    float s = exp(-r * r * 16) * 1.4 + exp(-r * r * 4) * 0.35;
                    return Out(lerp(glow, white, saturate(s - 0.5)) * 1.2, saturate(s * step(r, 1)));
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
