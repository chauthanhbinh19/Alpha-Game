// Shader Built-in cho VfxPoison.
Shader "GameVfx/Poison"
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
                if (_Mode > 3.5 && _Mode < 4.5) // cụm sương mềm
                {
                    float2 w = float2(noise(p * 1.8 + float2(_Seed, t * 0.4)), noise(p * 1.8 + float2(-t * 0.35, _Seed + 9))) - 0.5;
                    float2 q = p + w * 0.8;
                    float n = noise(q * 2 + float2(_Seed, -t * 0.7)) * 0.65 + noise(q * 4 + float2(t * 0.2, -t * 1.1)) * 0.35;
                    float a = smoothstep(1, 0.05, length(q)) * smoothstep(0.15, 0.75, n) * smoothstep(1, 0.55, r) * _Progress;
                    float3 col = lerp(_Smoke.rgb, pri * 0.75, smoothstep(0.3, 0.6, n));
                    col = lerp(col, glow * 0.8, smoothstep(0.62, 0.85, n));
                    return Out(col, a * 1.55);
                }
                if (_Mode < 0.5) // sương độc là là mặt đất
                {
                    float2 q = p + float2(noise(p * 2 + t * 0.3), noise(p * 2 - t * 0.25)) * 0.6 - 0.3;
                    float n = noise(q * 2.5 + float2(t * 0.35, -t * 0.2));
                    float a = smoothstep(1, 0.25, r + (n - 0.5) * 0.5) * smoothstep(1, 0.8, r) * _Progress;
                    return Out(lerp(_Smoke.rgb, pri * 0.7, smoothstep(0.35, 0.75, n)), a * 0.75);
                }
                // đầu lâu báo trạng thái
                float head = length((p - float2(0, 0.15)) * float2(1, 1.1)) - 0.62;
                float jaw = max(abs(p.x) - 0.34, abs(p.y + 0.48) - 0.24);
                float sk = min(head, jaw);
                float eyes = length(float2(abs(p.x) - 0.26, p.y - 0.1)) - 0.17;
                float hole = min(eyes, length(p + float2(0, 0.2)) - 0.08);
                float3 col = hole < 0 ? dark : sk < -0.08 ? glow : dark;
                return Out(col, sk < 0 ? 1 : exp(-sk * 9) * 0.6);
            }
            ENDCG
        }
    }
}
