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

                if (_Mode < 0.5) // vũng độc sủi bọt
                {
                    float n = noise(p * 3 + float2(t * 0.3, -t * 0.2));
                    float edge = 0.9 * _Progress - r + (n - 0.5) * 0.45;
                    clip(edge);
                    float2 g = p * 4.5, c = floor(g);
                    float life = frac(t * 0.8 + hash(c));
                    float d = length(frac(g) - 0.5);
                    float bub = line_(d - life * 0.38, 0.03) * step(0.45, hash(c + 7)) * (1 - life);
                    float3 col = lerp(dark, pri * 0.8, smoothstep(0.35, 0.75, noise(p * 5 - t * 0.5)));
                    col = lerp(col, glow, saturate(bub * 2));
                    if (edge < 0.07) col = acc;
                    return Out(col, 0.92);
                }
                if (_Mode < 1.5) // bong bóng bay lên
                {
                    clip(1 - r);
                    float shine = step(length(p - float2(-0.35, 0.38)), 0.18);
                    float3 col = lerp(pri * 0.6, glow, smoothstep(0.6, 0.9, r)) + white * shine;
                    return Out(col, r > 0.72 ? 1 : 0.35 + shine);
                }
                if (_Mode < 2.5) // khí độc
                {
                    float n = noise(p * 2.2 + float2(_Seed + t * 0.5, -t * 0.7));
                    float a = smoothstep(1, 0.1, r + (n - 0.5) * 1.2);
                    return Out(lerp(_Smoke.rgb, pri, smoothstep(0.45, 0.8, n)), a * 0.55);
                }
                // đầu lâu báo trạng thái
                float head = length((p - float2(0, 0.15)) * float2(1, 1.1)) - 0.62;
                float jaw = max(abs(p.x) - 0.34, abs(p.y + 0.48) - 0.24);
                float sk = min(head, jaw);
                float eyes = length(float2(abs(p.x) - 0.26, p.y - 0.1)) - 0.17;
                float teeth = max(abs(frac(p.x * 4.5) - 0.5) - 0.1, abs(p.y + 0.54) - 0.14);
                float hole = min(min(eyes, teeth), length(p + float2(0, 0.2)) - 0.08);
                float3 col = hole < 0 ? dark : sk < -0.08 ? glow : dark;
                return Out(col, sk < 0 ? 1 : exp(-sk * 9) * 0.6);
            }
            ENDCG
        }
    }
}
