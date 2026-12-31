// Shader Built-in cho VfxBloodBoil.
Shader "GameVfx/BloodBoil"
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
float sw = turn * 2 + r * 1.6 - t * 1.4;
float ring = line_(r - 0.82, 0.045) * (0.5 + pow(frac(sw), 2)) + line_(r - 0.66, 0.02) * step(0.45, frac(sw * 1.5));
float fill = smoothstep(0.85, 0, r) * (0.3 + noise(p * 4 + t) * 0.5);
float s = ring * 1.4 + fill;
return Out(lerp(pri, white, saturate(ring - 0.8)) * 1.3, saturate(s) * _Progress);
                }
                if (_Mode < 1.5)
                {
float n = noise(p * 3 + float2(t * 0.7, -t)) * 0.65 + noise(p * 7 - t) * 0.35;
float a = smoothstep(1, 0.1, r + (n - 0.5) * 0.7) * smoothstep(0.25, 0.75, n);
return Out(lerp(_Smoke.rgb * 1.6, pri, n), a * 0.8 * _Progress);
                }
                if (_Mode < 2.5)
                {
float rim_ = line_(r - 0.66, 0.07);
float shine = exp(-dot(p - float2(-0.22, 0.25), p - float2(-0.22, 0.25)) * 35);
float s = (rim_ + shine + step(r, 0.66) * 0.35) * step(r, 1);
return Out(lerp(pri, glow, saturate(shine + rim_ * 0.4)) * 1.3, saturate(s));
                }
                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
