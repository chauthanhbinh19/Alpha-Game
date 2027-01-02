Shader "VFX/DamageTile"
{
    Properties
    {
        _MainTex ("Tile Texture", 2D) = "white" {}
        _Opacity ("Opacity", Range(0, 1)) = 0.9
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

            sampler2D _MainTex;
            float _Opacity;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float2 mark : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float mark : TEXCOORD1; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.mark = v.mark.x;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col.a *= _Opacity;

                if (i.mark > 0.5) // dấu ngắm ở ô chính
                {
                    float2 l = i.uv - 0.5;
                    float2 a = abs(l);
                    float box = max(a.x, a.y);
                    float bracket = step(0.27, box) * step(box, 0.33) * step(0.14, min(a.x, a.y));
                    float dotMark = 1.0 - smoothstep(0.06, 0.08, length(l));
                    col = lerp(col, fixed4(1, 1, 1, 1), max(bracket, dotMark));
                }
                return col;
            }
            ENDCG
        }
    }
}
