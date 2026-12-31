// Shader Built-in cho VfxMusicRain.
Shader "GameVfx/MusicRain"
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
            float _Intensity, _Progress, _Fade, _Seed, _Mode, _Glyph;
            sampler2D _Atlas;

            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 viewWS : TEXCOORD1; float3 localN : TEXCOORD2; };

            Varyings vert (appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.localN = UnityObjectToWorldNormal(v.normal);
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

                if (_Mode > 0.5 && _Mode < 1.5)
                {
float g = floor(_Progress + 0.5);
float2 cell = float2(g - floor(g / 4) * 4, floor(g / 4));
float4 tex = tex2D(_Atlas, (cell + i.uv) / float2(4, 3));
float3 tint = _Seed > 1.5 ? acc : _Seed > 0.5 ? glow : pri * 1.15;
float s = tex.r * 1.2 + tex.g * 0.42;
return Add_(lerp(tint, white, saturate(tex.r * (0.1 + i.uv.y * 0.45))) * 1.2, s);
                }
                if (_Mode > 4.5 && _Mode < 5.5)
                {
float s = 0;
for (int k = 0; k < 8; k++)
{
    float fk = k;
    float2 c = float2(cos(fk * 2.4), sin(fk * 2.4)) * (0.12 + 0.6 * hash(float2(fk, 3)));
    float life = frac(t * 0.55 + fk * 0.131);
    float d = length(p - c);
    float ring = line_(d - life * 0.24, 0.008) + line_(d - life * 0.16, 0.007) * 0.7 + line_(d - life * 0.08, 0.006) * 0.5;
    s += ring * (1 - life) + exp(-d * d * 900) * (1 - life);
}
return Add_(lerp(pri, glow, noise(p * 3)) * 1.3, s * step(r, 1));
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
