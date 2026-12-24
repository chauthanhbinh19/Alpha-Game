Shader "VFX/WarningBand"
{
    Properties
    {
        _Color ("Line Color", Color) = (1,0.88,0,1)
        _BackAlpha ("Back Alpha", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Back
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            float4 _Color;
            float _BackAlpha, _Offset, _Total, _Pitch, _Duty, _Slant, _Glow;
            float _Flicker, _Sweep, _Rainbow, _Intensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float hash (float n) { return frac(sin(n * 127.1) * 43758.5453); }

            float4 frag (v2f IN) : SV_Target
            {
                float u = IN.uv.x, y = IN.uv.y;
                float rel = u - _Offset;
                rel -= _Total * floor(rel / _Total);
                float index = floor(rel / _Pitch);

                // Mũi tên ">" (khoảng cách có dấu)
                float thick = _Duty * _Pitch;
                float x = rel - index * _Pitch + (abs(y) - 0.5) * _Slant;
                x -= _Pitch * floor(x / _Pitch);
                float c = x - thick * 0.5;
                c -= _Pitch * floor(c / _Pitch + 0.5);
                float dx = (abs(c) - thick * 0.5) / sqrt(1 + _Slant * _Slant);
                float dy = abs(y) - 0.5;
                float sd = length(max(float2(dx, dy), 0)) + min(max(dx, dy), 0);

                float aa = max(fwidth(y), 0.001);
                float core = smoothstep(aa, -aa, sd);
                float edgeFade = smoothstep(1.8, 0.9, abs(y));
                float halo = (exp(-max(sd, 0) / _Glow) * 0.4 + exp(-max(dy, 0) / (_Glow * 2)) * 0.18) * edgeFade;

                float3 col = _Color.rgb;
                float3 rain = saturate(0.5 + 0.5 * cos(6.2831853 * (u / _Total + _Time.y * 0.15 + float3(0, 0.667, 0.333)))) * 1.25;
                col = lerp(col, rain, _Rainbow);

                float flicker = 1 - _Flicker * 0.6 * hash(index + floor(_Time.y * 12) * 7);
                float ray = frac((_Time.y * 0.35 - u / _Total) * 2);
                float sweep = pow(saturate(1 - ray * 3), 2) * _Sweep;

                // Ruột mũi tên trắng nóng, mép giữ màu theme
                float hot = smoothstep(0.0, -0.16, sd);
                float3 body = lerp(col, float3(1, 1, 1), saturate(hot * 0.72 + sweep * 0.5));

                float3 light = (body * core + col * halo * (1 - core) * (1 + sweep)) * flicker;
                float back = _BackAlpha * smoothstep(0.62 + aa, 0.62 - aa, abs(y));
                return float4(light * _Intensity, saturate(back + core));
            }
            ENDCG
        }
    }
}
