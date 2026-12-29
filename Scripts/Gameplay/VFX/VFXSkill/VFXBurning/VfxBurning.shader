// Shader Built-in cho VfxBurning.
Shader "GameVfx/Burning"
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

                if (_Mode < 0.5) // lưỡi lửa
                {
                    float x = p.x, y = i.uv.y;
                    float n = noise(float2(x * 2.5 + _Seed, y * 3 - t * 4)) * 0.65 + noise(float2(x * 6, y * 7 - t * 7 + _Seed)) * 0.35;
                    float bend = sin(y * 5 - t * 6 + _Seed) * 0.18 * y;
                    float body = (1 - y) * 1.15 - abs(x - bend) * (1.1 + y) + (n - 0.5) * 1.5 - (1 - _Progress);
                    clip(body - 0.05);
                    float3 col = body > 0.62 ? white * 1.2 : body > 0.38 ? glow * 1.2 : body > 0.16 ? pri : acc * 0.8;
                    if (body < 0.1) col = dark;
                    return Out(col, saturate(body * 4) * smoothstep(0, 0.12, y));
                }
                if (_Mode < 1.5) // đất cháy với than hồng
                {
                    clip(1 - r);
                    float n = noise(p * 4 + 3), vein = line_(noise(p * 6 + float2(0, t * 0.15)) - 0.5, 0.025);
                    float burn = smoothstep(1, 0.4, r + (n - 0.5) * 0.6) * _Progress;
                    float3 col = lerp(dark, lerp(pri, white, vein * (1 - r)), vein * (0.6 + 0.4 * sin(t * 5 + n * 20)));
                    return Out(col, burn * 0.9);
                }
                if (_Mode < 2.5) // khói đen
                {
                    float n = noise(p * 2.5 + float2(_Seed, -t * 1.2));
                    float a = smoothstep(1, 0.2, r + (n - 0.5) * 0.9);
                    return Out(lerp(dark, _Smoke.rgb, n), a * 0.6);
                }
                clip(1 - abs(p.x) - abs(p.y)); // tàn lửa
                return Out(lerp(glow, white, 1 - r), 1);
            }
            ENDCG
        }
    }
}
