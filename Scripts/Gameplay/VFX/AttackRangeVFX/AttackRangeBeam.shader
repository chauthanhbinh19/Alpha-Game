Shader "VFX/AttackRangeBeam"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0.45, 0.8, 1, 1)
        _Density ("Beam Density", Float) = 7
        _Speed ("Rise Speed", Float) = 0.9
        _Glow ("Glow Strength", Float) = 1
        _Fill ("Fill Strength", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Density, _Speed, _Glow, _Fill, _CellSize;
            float4 _Center;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float along : TEXCOORD1; float2 p : TEXCOORD2; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.along = v.vertex.x + v.vertex.z; // liền mạch qua các góc
                o.p = v.vertex.xz / max(_CellSize, 0.0001); // tọa độ theo đơn vị ô
                return o;
            }

            float hash (float n) { return frac(sin(n * 12.9898) * 43758.5453); }

            // Một lớp tia sáng bốc lên
            float beams (float along, float h, float density, float speed)
            {
                float x = along * density;
                float id = floor(x);
                float r = hash(id);
                float thin = pow(saturate(1.0 - abs(frac(x) - 0.5) * 2.0), 3.0);
                float phase = frac(h * 0.8 - _Time.y * speed * (0.6 + r) + r);
                float streak = smoothstep(0.0, 0.6, phase) * smoothstep(1.0, 0.85, phase);
                float maxHeight = lerp(0.45, 1.0, hash(id + 17.0));
                return thin * streak * saturate(1.0 - h / maxHeight);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y;
                float pulse = 0.85 + 0.15 * sin(t * 4.0);
                float2 d = i.p - _Center.xy;
                float angle = atan2(d.y, d.x + 0.0001) / 6.2831853;
                float comet = pow(frac(angle * 2.0 - t * 0.5), 8.0); // đốm sáng chạy quanh viền

                if (i.uv.x > 2.5) // quầng glow hai bên viền, uv.y = khoảng cách tới viền
                {
                    float halo = pow(saturate(1.0 - i.uv.y), 2.0) * (0.35 + comet * 0.5) * pulse;
                    return fixed4(_Color.rgb, saturate(halo * _Glow) * _Color.a);
                }
                if (i.uv.x > 1.5) // nền trong suốt của từng ô
                {
                    float2 q = abs(frac(i.p) - 0.5);
                    float tile = 1.0 - smoothstep(0.42, 0.45, max(q.x, q.y)); // chừa khe giữa các ô
                    return fixed4(_Color.rgb, saturate(0.25 * tile * _Fill) * _Color.a);
                }
                if (i.uv.x > 0.5) // đường viền dưới sàn
                    return fixed4(_Color.rgb * (1.5 + comet) + comet, _Color.a * pulse);

                float h = i.uv.y;
                float glow = pow(saturate(1.0 - h), 2.5) * 0.55 * pulse;
                float rays = beams(i.along, h, _Density, _Speed)
                           + beams(i.along + 3.17, h, _Density * 0.55, _Speed * 1.6) * 0.7;

                // Hạt sáng nhỏ bay lên
                float2 g = float2(i.along * 7.0, h * 5.0 - t * _Speed * 2.5);
                float spark = step(0.82, hash(dot(floor(g), float2(1.0, 57.0))))
                            * smoothstep(0.25, 0.0, length(frac(g) - 0.5))
                            * saturate(1.0 - h);

                float alpha = saturate((glow + rays * 1.4) * (0.6 + 0.4 * _Glow) + spark) * _Color.a;
                return fixed4(_Color.rgb * (1.0 + rays) + spark, alpha);
            }
            ENDCG
        }
    }
}
