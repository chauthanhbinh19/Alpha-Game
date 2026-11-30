// Ice crystal shader for the Ice Summon VFX.
// Unlit (fake lighting), works in Built-in RP and URP.
Shader "IceSummonVFX/IceCrystal"
{
    Properties
    {
        _DeepColor ("Deep Color", Color) = (0.03, 0.18, 0.85, 1)
        _IceColor ("Ice Color", Color) = (0.45, 0.80, 1.0, 1)
        [HDR] _RimColor ("Rim Color", Color) = (1.0, 2.0, 4.0, 1)
        [HDR] _EdgeColor ("Facet Edge Color", Color) = (1.2, 2.2, 4.0, 1)
        _EdgePixels ("Facet Edge Width (px)", Range(0, 4)) = 1.3
        _NoiseTex ("Noise (R fbm, G fbm2, B streak)", 2D) = "gray" {}
        _Brightness ("Brightness", Range(0, 4)) = 1.35
        _Alpha ("Alpha", Range(0, 1)) = 0.82
        _FresnelPow ("Fresnel Power", Range(0.5, 8)) = 2.2
        _FrostBase ("Frost At Base", Range(0, 2)) = 0.8
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        [HDR] _DissolveEdgeColor ("Dissolve Edge Color", Color) = (2.0, 4.0, 8.0, 1)
        _DissolveEdge ("Dissolve Edge Width", Range(0, 0.3)) = 0.08
        _Flash ("Flash", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _NoiseTex;
            float4 _DeepColor, _IceColor, _RimColor, _EdgeColor, _DissolveEdgeColor;
            float _EdgePixels, _Brightness, _Alpha, _FresnelPow, _FrostBase;
            float _Dissolve, _DissolveEdge, _Flash;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv     : TEXCOORD0; // x around, y = height 0..1
                float3 bary   : TEXCOORD1; // barycentric (hidden edges have +1)
                float4 color  : COLOR;     // r = per-spike random
            };

            struct v2f
            {
                float4 pos      : SV_POSITION;
                float2 uv       : TEXCOORD0;
                float3 bary     : TEXCOORD1;
                float3 wNormal  : TEXCOORD2;
                float3 wPos     : TEXCOORD3;
                float  rnd      : TEXCOORD4;
                UNITY_FOG_COORDS(5)
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.bary = v.bary;
                o.wNormal = UnityObjectToWorldNormal(v.normal);
                o.wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.rnd = v.color.r;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = normalize(i.wNormal);
                float3 v = normalize(_WorldSpaceCameraPos - i.wPos);
                float h = saturate(i.uv.y);

                // Fake key light so facets read clearly without scene lights
                float3 L = normalize(float3(-0.35, 0.85, -0.4));
                float ndl = saturate(dot(n, L)) * 0.65 + 0.35;
                float spec = pow(saturate(dot(reflect(-v, n), L)), 20.0);
                float fres = pow(1.0 - saturate(abs(dot(n, v))), _FresnelPow);

                // Internal ice structure
                float2 nuv = float2(i.uv.x * 1.7 + i.rnd * 3.1, i.uv.y * 0.9 + i.rnd);
                float streak = tex2D(_NoiseTex, nuv).b;
                float cloud = tex2D(_NoiseTex, nuv * 2.3 + 0.37).r;

                float3 col = lerp(_DeepColor.rgb, _IceColor.rgb,
                                  saturate(ndl * 0.75 + h * 0.35 + streak * 0.45 - 0.25));
                col += _IceColor.rgb * cloud * cloud * 0.35;
                col *= _Brightness;
                col += _RimColor.rgb * fres;
                col += spec * float3(1.5, 2.0, 2.6);

                // Facet edges (constant pixel width using derivatives)
                float e = min(i.bary.x, min(i.bary.y, i.bary.z));
                float fw = max(fwidth(e), 1e-5);
                float edgeMask = 1.0 - saturate(e / fw - _EdgePixels * 0.5);
                col += _EdgeColor.rgb * edgeMask * 0.7;

                // Frosty white near the ground
                float frost = (1.0 - smoothstep(0.0, 0.18, h)) * _FrostBase;
                col += float3(0.6, 0.8, 1.0) * frost * (0.6 + cloud * 0.6);

                // Dissolve (tips go first, noisy)
                float dn = tex2D(_NoiseTex, i.uv * float2(2.0, 2.5) + i.rnd * 1.7).g * 0.7 + (1.0 - h) * 0.3;
                float dissolve = _Dissolve * 1.08;
                clip(dn - dissolve + (_Dissolve <= 0.0 ? 1.0 : 0.0));
                float de = 1.0 - saturate((dn - dissolve) / max(_DissolveEdge, 1e-4));
                col += _DissolveEdgeColor.rgb * de * step(0.001, _Dissolve);

                // Spawn flash
                col = lerp(col, float3(3.0, 4.5, 7.0), _Flash);

                float a = saturate(_Alpha + fres * 0.5 + edgeMask * 0.25 + frost * 0.3 + _Flash);
                fixed4 c = fixed4(col, a);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    FallBack Off
}
