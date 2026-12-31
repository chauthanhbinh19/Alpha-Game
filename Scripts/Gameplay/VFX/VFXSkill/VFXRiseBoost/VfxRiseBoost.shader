// Shader Built-in cho VfxRiseBoost.
Shader "GameVfx/RiseBoost"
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
                if (_Mode < 0.5)
                {
if (r > 1) return float4(0, 0, 0, 0);
float s = line_(r - 0.93, 0.03) + 0.5 * line_(r - 0.72, 0.02) + 0.45 * smoothstep(0.2, 0.95, r);
float3 col = lerp(pri, white, saturate(s - 0.9));
return Out(col * min(s + 0.3, 1.25), saturate(s * 0.85) * _Progress);
                }
                if (_Mode < 1.5)
                {
float n = noise(float2(i.uv.x * 26, i.uv.y * 1.5 - t * 2.6)) * 0.7 + noise(float2(i.uv.x * 60, i.uv.y * 4 - t * 2.6 * 2)) * 0.3;
float streak = smoothstep(0.55, 0.85, n);
float fall = pow(1 - i.uv.y, 1.4);
float s = fall * 0.5 + streak * (1 - i.uv.y) * 0.8 + line_(i.uv.y - 0.02, 0.025) * 1.4 + rim * fall * 0.6;
return Out(lerp(pri, white, saturate(s - 0.95)) * 1.3, saturate(s * 0.75));
                }
                if (_Mode < 2.5)
                {
float x = abs(p.x);
float head = max(x - (0.9 - p.y) * 0.75, -(p.y - 0.05));
float shaft = max(x - 0.2, max(p.y - 0.1, -0.85 - p.y));
float d = min(head, shaft);
float glow_ = exp(-max(d, 0) * 8) * (1 - smoothstep(0.7, 1, r)) * 0.6;
if (d < 0) return Out(d > -0.07 ? acc : lerp(pri, white, saturate(p.y * 0.8 + 0.3)), 0.95);
return Out(pri, glow_);
                }
                if (_Mode < 3.5)
                {
if (r > 1) return float4(0, 0, 0, 0);
float s = line_(r - 0.9, 0.015) * step(0.25, noise(float2(turn * 14 + t, 1)));
return Out(pri * 1.3, s);
                }
                if (_Mode < 4.5)
                {
float s = exp(-abs(p.x) * 9) * saturate(1 - abs(p.y));
return Out(lerp(pri, white, saturate(s - 0.4)) * 1.4, s);
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
