// Shader Built-in cho VfxFreeze.
Shader "GameVfx/Freeze"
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

                if (_Mode < 0.5) // sương giá lan trên đất
                {
                    float n = noise(p * 5);
                    float reach = _Progress * 0.95 - r + (n - 0.5) * 0.35;
                    clip(reach);
                    float k = turn * 12, branch = line_(frac(k) - 0.5, 0.035);
                    float side = line_(frac((r - abs(frac(k) - 0.5) * 0.35) * 7) - 0.5, 0.06) * step(abs(frac(k) - 0.5), 0.3);
                    float s = branch + side * 0.7 + noise(p * 14) * 0.25;
                    float3 col = lerp(_Smoke.rgb, lerp(pri, white, saturate(s - 0.5)), saturate(s));
                    return Out(col, saturate(0.35 + s * 0.6) * saturate(reach * 6));
                }
                if (_Mode < 1.5) // tinh thể băng nhiều mặt
                {
                    float3 n = normalize(cross(ddy(i.viewWS), ddx(i.viewWS)));
                    float l = abs(dot(n, normalize(float3(0.4, 0.8, -0.45))));
                    float3 col = l > 0.75 ? white : l > 0.45 ? glow : l > 0.2 ? pri : _Smoke.rgb;
                    float edge = step(abs(frac(i.uv.x * 5) - 0.5), 0.46);
                    col = lerp(white * 1.3, col, edge);
                    return Out(col, 0.85);
                }
                if (_Mode < 2.5) // khối băng bọc mục tiêu
                {
                    float2 g = float2(i.uv.x * 9, i.uv.y * 5);
                    float crackle = line_(noise(g) - noise(g * 1.7 + 4), 0.03);
                    float glint = line_(frac(i.uv.x + i.uv.y * 0.6 - t * 0.25) - 0.5, 0.025);
                    float build = step(i.uv.y, _Progress);
                    float s = rim * 1.1 + crackle * 0.5 + glint;
                    return Out(lerp(pri, white, saturate(s - 0.3)), (0.22 + s * 0.6) * build);
                }
                // bông tuyết
                float spoke = abs(frac(turn * 6) - 0.5) * r;
                float twig = line_(abs(spoke) , 0.035) + line_(frac(r * 3) - 0.5, 0.09) * step(spoke, 0.17);
                return Out(white, twig * step(r, 0.95));
            }
            ENDCG
        }
    }
}
