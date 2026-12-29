// Shader Built-in cho VfxShield.
Shader "GameVfx/Shield"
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

                float2 hp = float2(i.uv.x * 16, i.uv.y * 9);
                if (_Mode < 0.5) // vỏ lục giác + sóng khi bị đánh
                {
                    float2 s = float2(1, 1.732);
                    float2 a = hp - s * floor(hp / s) - s * 0.5, b = (hp - s * 0.5) - s * floor((hp - s * 0.5) / s) - s * 0.5;
                    float2 g = dot(a, a) < dot(b, b) ? a : b;
                    float edge = 0.5 - max(abs(g.x), dot(abs(g), float2(0.5, 0.866)));
                    float cellId = hash(floor((hp - g) * 2));
                    float scan = line_(i.local.y - (frac(t * 0.6) * 2.4 - 1.2), 0.08);
                    float build = step((i.local.y + 1) * 0.5, _Progress * 1.05);
                    float dist = distance(normalize(i.local), _Hit.xyz);
                    float wave = line_(dist - _Hit.w * 2.5, 0.12) * saturate(1 - _Hit.w * 1.4);
                    float grid = smoothstep(0.07, 0.02, edge);
                    float s2 = grid * (0.25 + rim + scan + wave * 3) + rim * 0.9 + step(0.93, frac(cellId + t * 0.3)) * 0.35 + wave;
                    float3 col = lerp(pri, glow, saturate(rim + scan));
                    col = lerp(col, white, saturate(s2 - 0.9) + wave);
                    return Out(col, (0.06 + s2 * 0.75) * build);
                }
                if (_Mode < 1.5) // vành quỹ đạo
                {
                    float dash = step(0.3, frac(i.uv.x * 14 - t * 1.5));
                    float a = line_(i.uv.y - 0.5, 0.18) * (0.35 + dash * 0.65);
                    return Out(lerp(acc, white, dash * step(abs(i.uv.y - 0.5), 0.12)), a);
                }
                clip(1 - r);
                float m = line_(r - 0.9, 0.015) + 0.6 * line_(r - 0.74, 0.008) + step(0.5, frac(turn * 30 + t * 0.4)) * step(abs(r - 0.82), 0.035) + exp(-r * r * 3) * 0.25;
                return Out(lerp(pri, acc, saturate(m - 0.4)), m * 0.8);
            }
            ENDCG
        }
    }
}
