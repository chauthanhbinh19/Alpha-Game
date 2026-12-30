// Shader Built-in cho VfxComet.
Shader "GameVfx/Comet"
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
float w = u < 0.82 ? pow(u / 0.82, 0.6) * 0.62 : sqrt(saturate(1 - pow((u - 0.82) / 0.18, 2))) * 0.62;
float ay = abs(y);
float shell = line_(ay - w, 0.04) * smoothstep(0.35, 0.8, u);
float lane = y * 11, id = floor(lane);
float dash = line_(frac(lane) - 0.5, 0.12) * step(0.48, noise(float2(u * 7 + t * (9 + hash(float2(id, 4)) * 7), id * 2.7))) * step(ay, w);
float headc = exp(-dot(float2((u - 0.86) * 8, y * 2.6), float2((u - 0.86) * 8, y * 2.6)));
float s = (shell + dash * u * 1.4 + headc * 1.8 + line_(y, 0.05) * u) * smoothstep(0, 0.2, u);
float3 col = lerp(hash(float2(id, 7)) > 0.6 ? acc : pri, white * 1.3, saturate(headc + line_(y, 0.08) * u - 0.3));
return Add_(col * 1.3, s);
                }
                if (_Mode < 1.5)
                {
float s = exp(-r * r * 9) * 0.6 + exp(-r * r * 40) * 0.8;
return Add_(lerp(pri, white * 0.8, saturate(s - 0.7)), s * step(r, 1));
                }
                if (_Mode < 2.5)
                {
float star = line_(y, 0.035) * saturate(1 - abs(p.x)) + line_(p.x, 0.035) * saturate(1 - abs(y));
float s = (star + exp(-r * r * 28)) * step(r, 1);
return Add_(lerp(hash(float2(_Seed, 3)) > 0.5 ? acc : pri, white, saturate(s - 0.8)) * 1.3, s);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
