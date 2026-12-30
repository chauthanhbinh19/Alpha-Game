// Shader Built-in cho VfxCurse.
Shader "GameVfx/Curse"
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
                    float3 col = lerp(dark, _Smoke.rgb * 1.2, smoothstep(0.3, 0.6, n));
                    col = lerp(col, pri * 0.8, smoothstep(0.58, 0.82, n));
                    col = lerp(col, acc, line_(n - 0.62, 0.035) * 0.8);
                    return Out(col, a * 1.25);
                }
                if (_Mode > 4.5) // linh hồn sương
                {
                    float wig = sin(p.x * 5 - t * 7 + _Seed) * 0.12 * (0.5 - p.x);
                    float head = exp(-dot(p - float2(0.5, 0), p - float2(0.5, 0)) * 9);
                    float tail = exp(-abs(p.y - wig) * 7) * smoothstep(-1, 0.5, p.x) * step(p.x, 0.5);
                    float s = max(head, tail * 0.8) * smoothstep(1, 0.7, abs(p.y));
                    return Out(lerp(acc, white, saturate(s * 2 - 1.2)), s);
                }
                if (_Mode < 0.5) // vòng ấn mờ trong sương
                {
                    clip(1 - r);
                    float n = noise(p * 3 + float2(t * 0.3, -t * 0.2));
                    float s = line_(r - 0.9, 0.02) + line_(r - 0.66, 0.012) * 0.7;
                    float3 col = lerp(lerp(dark, _Smoke.rgb, n), acc, saturate(s));
                    return Out(col, saturate(smoothstep(1, 0.2, r) * (0.45 + n * 0.5) + s) * _Progress);
                }
                if (_Mode < 1.5) // dải khói xoáy
                {
                    float2 q = ring * 2 + float2(i.uv.y * 1.5 - t * 1.2, i.uv.y * 2 + _Seed);
                    float n = noise(q) * 0.65 + noise(q * 2.3 + t) * 0.35;
                    float a = sin(i.uv.y * 3.14159) * smoothstep(0.3, 0.75, n);
                    return Out(lerp(dark, lerp(pri, acc, smoothstep(0.55, 0.8, n)), smoothstep(0.4, 0.7, n)), a);
                }
                // con mắt nguyền rủa
                float blink = 1 - smoothstep(0.9, 0.97, frac(t * 0.4)) * 0.9;
                float lid = (1 - p.x * p.x) * 0.55 * blink * _Progress - abs(p.y);
                float iris = length(p);
                float halo = exp(-max(-lid, 0) * 8) * (1 - r);
                if (lid < 0) return Out(lid > -0.08 ? acc : pri, lid > -0.08 ? 1 : halo);
                float3 col = iris < 0.34 ? (abs(p.x) < 0.06 ? dark : lerp(white, acc, iris * 3)) : _Smoke.rgb;
                return Out(lid < 0.06 ? dark : col, 1);
            }
            ENDCG
        }
    }
}
