// Frozen ground with glowing cracks for the Ice Summon VFX.
// Texture: R = cracks, G = ice sheet mask, B = crack area mask.
Shader "IceSummonVFX/IceGround"
{
    Properties
    {
        _MainTex ("Ground Ice (R cracks, G sheet, B area)", 2D) = "black" {}
        _NoiseTex ("Noise", 2D) = "gray" {}
        _SheetColor ("Sheet Color", Color) = (0.06, 0.25, 0.95, 1)
        _SheetAlpha ("Sheet Alpha", Range(0, 1)) = 0.6
        [HDR] _CrackColor ("Crack Color", Color) = (0.6, 1.4, 3.2, 1)
        _CrackGlow ("Crack Glow", Range(0, 10)) = 1
        _Reveal ("Reveal (0..1 along length)", Range(0, 1.2)) = 1.2
        _Fade ("Fade Out", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _MainTex, _NoiseTex;
            float4 _SheetColor, _CrackColor;
            float _SheetAlpha, _CrackGlow, _Reveal, _Fade;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 t = tex2D(_MainTex, i.uv);
                float n = tex2D(_NoiseTex, i.uv * float2(2.0, 4.0)).r;
                float n2 = tex2D(_NoiseTex, i.uv * float2(5.0, 10.0) + 0.3).g;

                // Reveal front travelling along the length
                float reveal = saturate((_Reveal - i.uv.y) / 0.06 + (n - 0.5) * 1.5);
                // Noisy dissolve on fade out
                float fade = saturate((n * 0.8 + n2 * 0.2 - _Fade * 1.1 + 0.08) / 0.08);
                float m = reveal * fade;

                float sheet = t.g * (0.75 + n2 * 0.5);
                float crack = t.r;
                // Cracks glow brighter right behind the reveal front
                float front = saturate(1.0 - abs(_Reveal - i.uv.y) / 0.12) * step(i.uv.y, _Reveal + 0.05);

                float3 col = _SheetColor.rgb * sheet * 1.4
                           + _CrackColor.rgb * crack * (_CrackGlow + front * 3.0);
                float a = saturate(sheet * _SheetAlpha + crack * 0.9) * m;
                fixed4 c = fixed4(col, a);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    FallBack Off
}
