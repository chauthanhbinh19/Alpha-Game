// Shader Built-in cho thân kunai: kim loại kiểu toon, viền sáng theo theme.
Shader "GameVfx/Kunai"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Primary ("Primary", Color) = (0.5,0.6,0.7,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.2,0.25,1)
        _Dark ("Dark", Color) = (0.02,0.02,0.04,1)
        _Heat ("Heat", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Core, _Primary, _Secondary, _Smoke, _Dark;
            float _Heat;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 pos : SV_POSITION; float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1; float3 viewWS : TEXCOORD2;
            };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(i.positionOS);
                o.uv = i.uv;
                o.normalWS = UnityObjectToWorldNormal(i.normalOS);
                o.viewWS = _WorldSpaceCameraPos - mul(unity_ObjectToWorld, i.positionOS).xyz;
                return o;
            }

            float4 frag (Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS), v = normalize(i.viewWS);
                if (dot(n, v) < 0) n = -n;
                float light = dot(n, normalize(float3(0.3, 0.9, -0.3)));

                float3 steel = light > 0.55 ? float3(0.82, 0.86, 0.92) : light > 0.1 ? float3(0.42, 0.46, 0.54) : float3(0.13, 0.14, 0.19);
                float3 col = steel;
                if (i.uv.x > 0.5 && i.uv.x < 1.5) // cán quấn dây
                    col = frac(i.uv.y * 9) > 0.5 ? _Smoke.rgb : _Dark.rgb;

                float rim = pow(1 - saturate(dot(n, v)), 2);
                col = lerp(col, _Secondary.rgb * 1.6, step(0.45, rim) * _Heat);
                if (i.uv.x < 0.5) col += _Core.rgb * _Heat * smoothstep(0.35, 0.5, i.uv.y) * 1.2; // mũi nóng sáng
                return float4(col, 1);
            }
            ENDCG
        }
    }
}
