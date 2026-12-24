Shader "VFX/WarningBandText"
{
    Properties
    {
        _MainTex ("Font Atlas", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent+1" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Back
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            sampler2D _MainTex;
            float _Intensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            float4 frag (v2f IN) : SV_Target
            {
                // uv.x âm: vùng sáng mờ phía sau chữ
                if (IN.uv.x < -0.5)
                {
                    float2 q = float2(-IN.uv.x - 1, IN.uv.y) * 2 - 1;
                    float g = exp(-q.y * q.y * 3.5) * smoothstep(1, 0.35, abs(q.x)) * smoothstep(1, 0.7, abs(q.y));
                    return float4(IN.color.rgb * g * IN.color.a * _Intensity, 0);
                }
                float a = tex2D(_MainTex, IN.uv).a * IN.color.a;
                // alpha đỉnh = 1 là chữ chính (che nền), nhỏ hơn là quầng sáng (cộng màu)
                return float4(IN.color.rgb * a * _Intensity, a * step(0.5, IN.color.a));
            }
            ENDCG
        }
    }
}
