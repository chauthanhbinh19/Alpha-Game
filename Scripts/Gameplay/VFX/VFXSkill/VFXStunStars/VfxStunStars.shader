// Shader Built-in cho VfxStunStars.
Shader "GameVfx/StunStars"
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
float d = r - 0.78 * (0.72 + 0.28 * cos(atan2(p.x, p.y) * 5));
float halo_ = exp(-max(d, 0) * 9) * (1 - r);
if (d < 0) return Out(d > -0.11 ? pri * 1.3 : lerp(glow, white, saturate(0.5 + p.y)), 1);
return Out(pri * 1.3, saturate(halo_));
                }
                if (_Mode < 1.5)
                {
float d = r - 0.68 * (0.72 + 0.28 * cos(atan2(p.x, p.y) * 5));
float halo_ = exp(-max(d, 0) * 9) * (1 - r);
if (d < 0) return Out(d > -0.11 ? pri * 1.3 : lerp(glow, white, saturate(0.5 + p.y)), 1);
return Out(pri * 1.3, saturate(halo_));
                }
                if (_Mode < 2.5)
                {
if (r > 1) return float4(0, 0, 0, 0);
float comet = pow(frac(turn * 3 - t * 1.5), 2);
float s = line_(r - 0.82, 0.025) * (0.25 + comet) + line_(r - 0.72, 0.012) * comet * 0.6;
return Out(lerp(pri, white, saturate(s - 0.7)) * 1.4, saturate(s) * _Progress);
                }
                if (_Mode < 3.5)
                {
float s = (line_(p.y, 0.045) * saturate(1 - abs(p.x)) + line_(p.x, 0.045) * saturate(1 - abs(p.y)) + exp(-r * r * 28) * 1.5) * step(r, 1);
return Out(lerp(pri, white, saturate(s - 0.4)) * 1.35, s);
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
