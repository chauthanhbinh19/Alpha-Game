Shader "VFX/DamageWall"
{
    Properties
    {
        [HDR] _Color ("Main Color", Color) = (1, 0.12, 0.4, 1)
        [HDR] _Accent ("Accent Color", Color) = (0, 0.9, 1, 1)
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

            fixed4 _Color, _Accent;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv; // x = vị trí dọc theo viền (đơn vị ô), y = độ cao 0..1
                return o;
            }

            float hash (float n) { return frac(sin(n * 12.9898) * 43758.5453); }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y;
                float along = i.uv.x, h = i.uv.y;

                // Cột LED nhiều đoạn, cao thấp khác nhau
                float id = floor(along * 8.0);
                float top = 0.3 + 0.5 * hash(id) + 0.12 * sin(t * 3.0 + hash(id + 5.0) * 6.28);
                float column = step(abs(frac(along * 8.0) - 0.5), 0.32);
                float bar = column * step(h, top) * step(0.3, frac(h * 11.0)) * (1.0 - h * 0.7);
                float cap = column * step(abs(h - top - 0.04), 0.025);

                float glow = pow(saturate(1.0 - h), 3.0) * 0.6;
                float baseLine = step(h, 0.06);
                float scan = smoothstep(0.05, 0.0, abs(h - frac(t * 0.7))) * 0.5;
                // Thanh trên cùng đứt đoạn, chạy dọc viền
                float rail = step(abs(h - 0.95), 0.025) * step(0.35, frac(along * 3.0 - t * 0.8));
                // Trụ ở ranh giới giữa các ô
                float post = step(0.47, abs(frac(along) - 0.5));

                float3 col = _Color.rgb * (glow + bar * 0.9 + scan) + lerp(_Color.rgb, float3(1.0, 1.0, 1.0), 0.75) * baseLine
                           + _Accent.rgb * (cap + rail + post * (1.0 - h * 0.5));
                return fixed4(col, _Color.a);
            }
            ENDCG
        }
    }
}
