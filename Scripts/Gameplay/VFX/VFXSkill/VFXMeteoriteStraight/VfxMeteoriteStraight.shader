// Shader Built-in cho VfxMeteoriteStraight.
Shader "GameVfx/MeteoriteStraight"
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
float3 n = normalize(cross(ddy(i.viewWS), ddx(i.viewWS)));
float l = abs(dot(n, normalize(float3(0.3, 0.8, -0.4))));
float3 rockc = l > 0.7 ? smoke * 1.9 : l > 0.35 ? smoke : dark;
float c = noise(i.uv * float2(14, 9)) * 0.65 + noise(i.uv * float2(31, 19)) * 0.35;
float crack = line_(c - 0.5, 0.085);
rockc = lerp(rockc, lerp(pri, white, saturate(crack * 1.6 - 0.7)), saturate(crack * 1.5));
return float4(rockc, 1);
                }
                if (_Mode < 1.5)
                {
float w = 0.22 + 0.55 * smoothstep(0, 0.9, u) * sqrt(saturate(1 - pow(saturate((u - 0.86) / 0.14), 2)));
float n = noise(float2(u * 4 + t * 6, y * 2.5)) * 0.6 + noise(float2(u * 9 + t * 11, y * 6)) * 0.4;
float body = w - abs(y + (n - 0.5) * 0.7 * (1 - u)) + (n - 0.55) * 0.8;
if (body <= 0.02) return float4(0, 0, 0, 0);
float heat = u * u * 0.9 + body * 0.7 + (n - 0.5);
float3 col = heat > 1.1 ? white * 1.2 : heat > 0.75 ? glow : heat > 0.4 ? pri : heat > 0.15 ? smoke * 1.7 : dark;
return Out(col, saturate(body * 4) * smoothstep(0, 0.3, u));
                }
                if (_Mode < 2.5)
                {
float s = exp(-r * r * 9) * 1.4 + exp(-r * r * 2.5) * 0.35;
return Add_(lerp(glow, white, saturate(s - 0.6)), s * step(r, 1));
                }
                if (_Mode < 3.5)
                {
float n = noise(p * 2.4 + float2(_Seed, -t * 1.3)) * 0.65 + noise(p * 5 + float2(t, _Seed)) * 0.35;
float a = smoothstep(1, 0.1, r + (n - 0.5) * 0.9) * smoothstep(0.2, 0.7, n);
return Out(lerp(dark, smoke * 1.5, n), a * 0.75);
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
