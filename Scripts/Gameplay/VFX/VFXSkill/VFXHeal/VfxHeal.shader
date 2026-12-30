// Shader Built-in cho VfxHeal.
Shader "GameVfx/Heal"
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

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y, hot = min(_Intensity, 3.5);
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;
                float2 ring = float2(cos(i.uv.x * 6.2831853), sin(i.uv.x * 6.2831853));
                float rim = pow(saturate(1 - abs(dot(normalize(i.normalWS + 1e-5), normalize(i.viewWS)))), 2);
                float3 white = _Core.rgb * hot * 0.65, glow = _Glow.rgb * 1.4, pri = _Primary.rgb * 1.15;
                float3 acc = _Secondary.rgb * 1.3, dark = _Dark.rgb;
                if (_Mode > 3.5 && _Mode < 4.5) // khối năng lượng lớn bốc lên
                {
                    float x = p.x, y = i.uv.y;
                    float n = noise(float2(x * 2.5 + _Seed, y * 3 - t * 2.4)) * 0.65 + noise(float2(x * 6, y * 7 - t * 2.4 * 1.8 + _Seed)) * 0.35;
                    float bend = sin(y * 5 - t * 4 + _Seed) * 0.22 * y;
                    float body = (1 - y) * 1.15 - abs(x - bend) * (1.1 + y) + (n - 0.5) * 0.9 - (1 - _Progress);
                    clip(body - 0.05);
                    float streak = line_(frac(x * 3.5 + noise(float2(x * 3, y - t)) + _Seed) - 0.5, 0.07);
                    float a = saturate(body * 4) * smoothstep(0, 0.1, y);
                    float3 col = body > 0.92 ? white * 0.7 : body > 0.55 ? glow * 0.65 : pri * 0.6;
                    col = lerp(col, white * 0.75, streak * 0.7);
                    if (body < 0.13) col = acc;
                    return Out(col, a * (0.3 + streak * 0.45));
                }
                if (_Mode < 0.5) // hoa sinh khí dưới đất
                {
                    clip(1 - r);
                    float petal = 0.55 + 0.3 * abs(sin(turn * 18.85 + t * 0.6));
                    float s = line_(r - petal * _Progress, 0.02) + line_(r - 0.95, 0.012) + 0.6 * line_(r - 0.4, 0.01)
                            + pow(frac(r * 2 - t * 0.9), 5) * 0.6 + exp(-r * r * 5) * 0.7;
                    return Out(lerp(pri, white, saturate(s - 0.8)), s * 0.7);
                }
                if (_Mode < 1.5) // dải xoắn ốc đi lên
                {
                    float w = frac(i.uv.x * 2 + i.uv.y * 1.6 - t * 0.8 + _Seed);
                    float band = smoothstep(0.16, 0.0, abs(w - 0.5));
                    float a = band * (1 - i.uv.y) * step(i.uv.y, _Progress);
                    return Out(lerp(glow, white, smoothstep(0.6, 1, band)), a * 1.4);
                }
                if (_Mode < 2.5) // dấu cộng
                {
                    float d = min(max(abs(p.x) - 0.22, abs(p.y) - 0.72), max(abs(p.x) - 0.72, abs(p.y) - 0.22));
                    float soft = exp(-max(d, 0) * 7);
                    float3 col = d < -0.08 ? white * 1.3 : d < 0 ? glow : pri;
                    return Out(col, d < 0 ? 1 : soft * 0.6);
                }
                // cột sáng mềm
                float n = noise(float2(i.uv.x * 24, i.uv.y * 2 - t * 2));
                return Out(lerp(pri, white, n * 0.4), pow(1 - i.uv.y, 2) * (0.2 + n * 0.45));
            }
            ENDCG
        }
    }
}
