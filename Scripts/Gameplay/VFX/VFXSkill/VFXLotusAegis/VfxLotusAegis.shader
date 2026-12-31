// Shader Built-in cho VfxLotusAegis.
Shader "GameVfx/LotusAegis"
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
float w = noise3(n * 2.5 + t * 0.3);
s = smoothstep(0.6, 0.85, noise3(n * 4 + float3(w * 2, -t * 0.5, 0))) * 0.25;
tint = w * 0.25;
                    float base_ = smoothstep(-0.25, -1, n.y);
                    float shield = pow(edge, 2) * 1.1 + line_(edge - 0.97, 0.06) * 0.8;
                    float dist = distance(n, _Hit.xyz);
                    float wave = line_(dist - _Hit.w * 2.5, 0.1) * saturate(1 - _Hit.w * 1.4);
                    float3 col = lerp(pri * 0.75, acc * 0.8, saturate(tint));
                    col = lerp(col, glow, saturate(shield + base_ * 0.6 + s * 0.4));
                    col = lerp(col, white, saturate(shield - 0.75 + hotc + wave));
                    float al = 0.17 + shield * 0.75 + base_ * 0.28 + s * (0.3 + edge * 0.5) + hotc * 0.6 + wave;
                    return Out(col * 1.15, al);
                }
                if (_Mode < 1.5) // hào quang và phụ kiện quanh khiên
                {
                    float d = r / 0.667, ang = turn * 6.2831853, s = 0, hotc = 0;
                    float soft = exp(-abs(d - 1.02) * 9) * 0.55 * step(0.93, d) + exp(-max(d - 1, 0) * 4) * 0.12 * step(1, d);
float petals = 0, inner = 0;
for (int k = 0; k < 5; k++)
{
    float fk = k;
    float a = (fk - 2) * 0.95;
    float2 q = p - float2(0, -0.12);
    q = float2(q.x * cos(a) - q.y * sin(a), q.x * sin(a) + q.y * cos(a));
    float len = 0.86 - abs(fk - 2) * 0.05;
    float y = q.y / len;
    float w = 0.2 * sin(saturate(y) * 3.14159) * (1 - saturate(y) * 0.35);
    float dd = abs(q.x) - w;
    float inside = step(0, y) * step(y, 1);
    petals += line_(dd, 0.008) * inside + line_(abs(q.x) - w * 0.72, 0.005) * inside * 0.45;
    inner += step(dd, 0) * inside;
}
s = petals * 0.6 * step(1, d);
hotc = petals * 0.25 * step(1, d);
                    float3 col = lerp(lerp(pri, glow, soft), white, saturate(hotc));
                    return Out(col * 1.2, saturate(soft + s) * smoothstep(1.5, 1.3, d) * _Progress);
                }
                if (_Mode < 2.5) // vòng sáng dưới chân
                {
                    if (r > 1) return float4(0, 0, 0, 0);
                    float sw = turn * 6.2831853 + r * 7 - t * 1.6;
                    float cloud = noise(float2(cos(sw), sin(sw)) * 2 + r * 3);
                    float s = line_(r - 0.95, 0.02) + line_(r - 0.72, 0.015) * 0.8 + smoothstep(0.55, 0.9, cloud) * 0.45 * (1 - r * 0.5) + (1 - r) * 0.3;
float lotus = line_(r - 0.45 - 0.2 * abs(sin(turn * 25.1327 + t * 0.5)), 0.015);
s += lotus * 0.9;
                    return Out(lerp(pri, white, saturate(s - 0.8)) * 1.2, saturate(s * 0.75) * _Progress);
                }
                if (_Mode < 3.5) // đốm sáng
                {
                    float s = exp(-r * r * 16) * 1.4 + exp(-r * r * 4) * 0.35;
                    return Out(lerp(glow, white, saturate(s - 0.5)) * 1.2, saturate(s * step(r, 1)));
                }
                if (_Mode < 4.5)
                {
                // cánh sen phía trước
                float breathe = 1 + 0.03 * sin(t * 3);
                p /= breathe;
float petals = 0, inner = 0;
for (int k = 0; k < 5; k++)
{
    float fk = k;
    float a = (fk - 2) * 0.52;
    float2 q = p - float2(0, -0.55);
    q = float2(q.x * cos(a) - q.y * sin(a), q.x * sin(a) + q.y * cos(a));
    float len = 1.28 - abs(fk - 2) * 0.16;
    float y = q.y / len;
    float w = 0.19 * sin(saturate(y) * 3.14159) * (1 - saturate(y) * 0.35);
    float dd = abs(q.x) - w;
    float inside = step(0, y) * step(y, 1);
    petals += line_(dd, 0.008) * inside + line_(abs(q.x) - w * 0.72, 0.005) * inside * 0.45;
    inner += step(dd, 0) * inside;
}
                return Out(lerp(glow, white, saturate(petals - 0.4)) * 1.2, saturate(petals * 0.8 + inner * 0.07) * _Progress);
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
