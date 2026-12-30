// Shader Built-in cho VfxSonicMoonPray.
Shader "GameVfx/SonicMoonPray"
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

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y, hot = min(_Intensity, 3.5), u = i.uv.x;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5, y = p.y;
                float3 white = _Core.rgb * hot * 0.6, glow = _Glow.rgb * 1.35, pri = _Primary.rgb * 1.15;
                float3 acc = _Secondary.rgb * 1.3, dark = _Dark.rgb, smoke = _Smoke.rgb;

                if (_Mode > 8.5) // va chạm
                {
                    float k = turn * 13, pr = _Progress;
                    float ray = line_(frac(k) - 0.5, 0.09) * step(0.3, hash(float2(floor(k), 1))) * line_(r - (0.2 + pr * 0.65), 0.17);
                    float ring = line_(r - (0.1 + pr * 0.8), 0.03);
                    float ball = exp(-r * r * (10 + pr * 50));
                    float s = (ray * 1.6 + ring + ball * 1.7) * (1 - pr) * smoothstep(1, 0.85, r);
                    return Add_(lerp(pri, white, saturate(s - 0.5)) * 1.5, s);
                }
                if (_Mode < 0.5)
                {
float ay = abs(y), env = smoothstep(0, 0.45, u) * smoothstep(1, 0.88, u);
float rail = line_(ay - 0.5 * smoothstep(1, 0.7, u) - 0.05, 0.045);
float lane = y * 8, id = floor(lane);
float dash = line_(frac(lane) - 0.5, 0.1) * step(0.55, noise(float2(u * 8 + t * (11 + hash(float2(id, 9)) * 8), id * 4.1))) * step(ay, 0.55);
float fill = smoothstep(0.6, 0, ay) * u * u * 0.5;
float s = (rail + dash * 1.3 + fill) * env;
return Add_(lerp(pri, white * 1.3, saturate(dash * u + rail * u - 0.5)) * 1.3, s);
                }
                if (_Mode < 1.5)
                {
float2 q = float2(p.x * 1.05, y);
float outer = length(q), inner = length(q - float2(-0.42, 0));
float moon = min(0.95 - outer, inner - 0.82);
float s = smoothstep(-0.02, 0.06, moon) * 0.75 + line_(min(moon, 0), 0.07) * 0.55 * step(-0.2, p.x);
float n = noise(float2(y * 7, t * 9));
return Add_(lerp(pri * 0.8, white * 0.8, saturate(moon * 7 - 0.4 + n * 0.3)), s * smoothstep(1, 0.93, outer));
                }
                if (_Mode < 2.5)
                {
float n = noise(p * 2.4 + float2(_Seed, -t * 1.3)) * 0.65 + noise(p * 5 + float2(t, _Seed)) * 0.35;
float a = smoothstep(1, 0.1, r + (n - 0.5) * 0.9) * smoothstep(0.2, 0.7, n);
return Out(lerp(smoke, pri * 0.7, n), a * 0.45);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
