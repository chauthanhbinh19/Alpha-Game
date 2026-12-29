// Shader Built-in cho cổng dịch chuyển.
Shader "GameVfx/Portal"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.7,0.4,1)
        _Primary ("Primary", Color) = (1,0.1,0.4,1)
        _Secondary ("Accent", Color) = (0.6,0.1,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.02,0.2,1)
        _Dark ("Dark", Color) = (0.02,0,0.03,1)
        _Intensity ("Intensity", Float) = 3
        _Fade ("Fade", Range(0,1)) = 1
        _Seed ("Seed", Float) = 0
        _Mode ("Mode", Float) = 0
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
            float _Intensity, _Fade, _Seed, _Mode;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 pos : SV_POSITION; float2 uv : TEXCOORD0;
                float3 viewOS : TEXCOORD1; float3 normalWS : TEXCOORD2;
            };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(i.positionOS);
                o.uv = i.uv;
                o.viewOS = ObjSpaceViewDir(i.positionOS);
                o.normalWS = UnityObjectToWorldNormal(i.normalOS);
                return o;
            }

            float hash (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vnoise (float2 x)
            {
                float2 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x),
                            lerp(hash(i + float2(0,1)), hash(i + float2(1,1)), f.x), f.y);
            }

            float3 Ramp (float x)
            {
                float hot = min(_Intensity, 3.5);
                float3 c = _Dark.rgb;
                c = lerp(c, _Smoke.rgb, smoothstep(0.10, 0.26, x));
                c = lerp(c, _Primary.rgb * 1.15, smoothstep(0.30, 0.48, x));
                c = lerp(c, _Glow.rgb * (0.6 + hot * 0.25), smoothstep(0.62, 0.74, x));
                c = lerp(c, _Core.rgb * hot * 0.7, smoothstep(0.82, 0.94, x));
                return c;
            }

            float4 Out (float3 c, float a) { a = saturate(a * _Fade); return float4(c * a, a); }

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);
                float2 p = i.uv * 2 - 1;
                float r = length(p);

                if (_Mode < 0.5) // lòng xoáy, giả chiều sâu bằng parallax
                {
                    clip(1 - r);
                    float3 v = normalize(i.viewOS);
                    float2 shift = v.xz / max(v.y, 0.3);
                    float2 q = p + shift * 0.28 * (1 - r);
                    float qr = length(q);
                    float a = atan2(q.y, q.x) / 6.2831853;
                    float s = a * 3 + 0.55 / (qr + 0.18) - t * 0.55;
                    float n = vnoise(float2(cos(s * 6.2831853), sin(s * 6.2831853)) * 1.8 + float2(qr * 5 - t, 0));
                    float arm = sin(s * 6.2831853 + n * 3.5) * 0.5 + 0.5;
                    float heat = (arm * 0.7 + n * 0.5) * smoothstep(0.3, 0.82, qr) + smoothstep(0.82, 0.98, r) * 0.45;
                    float3 col = Ramp(heat);
                    // sao ở tầng sâu
                    float2 deep = (p + shift * 0.6) * 11 + float2(t * 0.25, -t * 0.15);
                    float star = step(0.94, hash(floor(deep))) * smoothstep(0.28, 0.05, length(frac(deep) - 0.5));
                    col += lerp(accent, _Core.rgb, hash(floor(deep) + 7)) * star * smoothstep(0.65, 0.25, qr) * 1.5;
                    return Out(col, smoothstep(1.0, 0.93, r));
                }
                if (_Mode < 1.5) // vành lửa: uv.x vòng quanh, uv.y trong -> ngoài
                {
                    float ang = i.uv.x * 6.2831853, y = i.uv.y;
                    float2 ring = float2(cos(ang + y * 2.2 - t * 2.4), sin(ang + y * 2.2 - t * 2.4));
                    float n = vnoise(ring * 4 + float2(y * 2 - t * 3, _Seed));
                    float body = n * 1.2 - abs(y - 0.3) * 1.5;
                    clip(body - 0.08);
                    float3 col = Ramp(0.45 + body * 0.8);
                    if (body < 0.2) col = accent;
                    return Out(col, saturate(body * 4));
                }
                if (_Mode < 2.5) // dải khói quấn quanh: uv.x dọc, uv.y ngang
                {
                    float u = i.uv.x, across = abs(i.uv.y * 2 - 1);
                    float n = vnoise(float2(u * 9 - t * 3.5, i.uv.y * 3 + _Seed));
                    float body = sin(u * 3.14159) * 1.2 - across + (n - 0.5) * 1.2;
                    clip(body - 0.05);
                    float3 col = lerp(_Smoke.rgb, accent, saturate(body * 1.6));
                    col = lerp(col, _Core.rgb * 1.4, smoothstep(0.75, 1.0, body));
                    return Out(col, saturate(body * 1.4) * 0.85);
                }
                if (_Mode < 3.5) // tinh thể
                {
                    float light = dot(normalize(i.normalWS), normalize(float3(0.3, 0.9, -0.3)));
                    float3 col = light > 0.5 ? _Glow.rgb * 1.3 : light > 0.05 ? _Primary.rgb : _Dark.rgb;
                    if (i.uv.y > 0.85) col = _Core.rgb * 2;
                    return Out(col, 1);
                }
                if (_Mode < 4.5) // bong bóng tối trong lòng cổng
                {
                    clip(1 - r);
                    float3 col = lerp(_Dark.rgb, _Primary.rgb * 1.3, smoothstep(0.55, 0.92, r));
                    col += _Core.rgb * smoothstep(0.28, 0.0, length(p - float2(-0.35, 0.4)));
                    return Out(col, 0.92);
                }
                if (_Mode < 5.5) // hạt bị hút vào
                {
                    float d = abs(p.x) + abs(p.y);
                    clip(1 - d);
                    return Out(lerp(accent, _Core.rgb * 2.2, smoothstep(0.6, 0.0, d)), 1);
                }
                // quầng dưới đất
                float n = vnoise(p * 4 + float2(t * 0.5, _Seed));
                float halo = smoothstep(1, 0.45, r + (n - 0.5) * 0.3);
                return Out(lerp(_Dark.rgb, _Smoke.rgb, smoothstep(0.55, 0.85, r)), halo * 0.8);
            }
            ENDCG
        }
    }
}
