Shader "VFX/MovePath"
{
    Properties
    {
        _MainTex ("Icon Atlas", 2D) = "white" {}
        _TileTex ("Path Tile", 2D) = "white" {}
        _TileOpacity ("Tile Opacity", Range(0, 1)) = 0.9
        [HDR] _Color ("Path Color", Color) = (1, 0.9, 0.35, 1)
        _Speed ("Arrow Speed", Float) = 1.2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _TileTex;
            float _TileOpacity;
            fixed4 _Color;
            float _Speed;

            // uv: đường đi (x = chiều dài, y = -1..1) hoặc tọa độ atlas của icon
            // info: x = 0 đường đi, 1 icon phẳng, 2 icon đứng quay về camera, 3 viền ô trên đường
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float2 info : TEXCOORD1; float2 offset : TEXCOORD2; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float kind : TEXCOORD1; };

            v2f vert (appdata v)
            {
                v2f o;
                if (v.info.x > 1.5 && v.info.x < 2.5) // billboard, nhấp nhô nhẹ
                {
                    float4 view = float4(UnityObjectToViewPos(v.vertex.xyz), 1.0);
                    view.xy += v.offset + float2(0.0, sin(_Time.y * 3.0) * 0.08);
                    o.pos = mul(UNITY_MATRIX_P, view);
                }
                else o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.kind = v.info.x;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                if (i.kind > 2.5) // texture của từng ô đường đi qua
                {
                    fixed4 tile = tex2D(_TileTex, i.uv);
                    tile.a *= _TileOpacity;
                    return tile;
                }
                if (i.kind > 0.5) return tex2D(_MainTex, i.uv);

                float a = abs(i.uv.y);
                float body = 1.0 - smoothstep(0.55, 1.0, a);   // mép glow mềm
                float core = 1.0 - smoothstep(0.1, 0.45, a);   // lõi sáng
                float arrow = step(frac(i.uv.x * 2.2 + a * 0.45 - _Time.y * _Speed), 0.22) * step(a, 0.7);
                float3 col = _Color.rgb * 1.1 + core * 0.45 + arrow * 0.5;
                return fixed4(col, body * 0.95 * _Color.a);
            }
            ENDCG
        }
    }
}
