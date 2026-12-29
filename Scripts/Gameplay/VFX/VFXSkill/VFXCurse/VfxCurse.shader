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

                if (_Mode < 0.5) // ấn chú bảy cánh
                {
                    clip(1 - r);
                    float a = atan2(p.y, p.x) - t * 0.5, step_ = 6.2831853 / 7;
                    float star = 0;
                    for (int k = 0; k < 7; k++)
                    {
                        float q = k * step_ + t * 0.5;
                        float d = dot(p, float2(cos(q), sin(q))) - 0.2;
                        star += line_(d, 0.008) * step(r, 0.72);
                    }
                    float rune = step(0.55, hash(floor(float2(a * 8, r * 26)))) * step(abs(r - 0.83), 0.07);
                    float s = star + rune + line_(r - 0.95, 0.015) + line_(r - 0.72, 0.01);
                    float3 col = lerp(dark, lerp(pri, acc, saturate(s - 0.6)), saturate(s));
                    return Out(col, saturate(0.6 * (1 - r) + s) * step(r, _Progress));
                }
                if (_Mode < 1.5) // xích quấn quanh
                {
                    float u = i.uv.x * 16 - t * 1.4, v = i.uv.y * 2 - 1;
                    float2 q = float2(frac(u) - 0.5, v * 0.5);
                    float linkA = abs(length(float2(max(abs(q.x) - 0.2, 0), q.y)) - 0.28) - 0.085;
                    float2 q2 = float2(frac(u + 0.5) - 0.5, v * 0.5);
                    float linkB = max(abs(q2.x) - 0.34, abs(q2.y) - 0.07);
                    float d = min(linkA, linkB);
                    clip(0.07 - d);
                    float3 col = d < -0.035 ? _Smoke.rgb * 1.6 : d < 0 ? dark : acc;
                    return Out(col, 1);
                }
                if (_Mode < 2.5) // con mắt nguyền rủa
                {
                    float blink = 1 - smoothstep(0.9, 0.97, frac(t * 0.4)) * 0.9;
                    float lid = (1 - p.x * p.x) * 0.55 * blink * _Progress - abs(p.y);
                    float iris = length(p);
                    float halo = exp(-max(-lid, 0) * 8) * (1 - r);
                    if (lid < 0) return Out(lid > -0.08 ? acc : pri, lid > -0.08 ? 1 : halo);
                    float3 col = iris < 0.34 ? (abs(p.x) < 0.06 ? dark : lerp(white, acc, iris * 3)) : _Smoke.rgb;
                    return Out(lid < 0.06 ? dark : col, 1);
                }
                // xúc tu bóng tối
                float y = i.uv.y, bend = sin(y * 7 - t * 3 + _Seed) * 0.35 * y;
                float body = (1 - y) * 0.55 - abs(p.x - bend) + (noise(float2(p.x * 3, y * 6 - t * 2 + _Seed)) - 0.5) * 0.3;
                clip(min(body, _Progress - y));
                return Out(body < 0.07 ? pri : dark, 0.92);
            }
            ENDCG
        }
    }
}
