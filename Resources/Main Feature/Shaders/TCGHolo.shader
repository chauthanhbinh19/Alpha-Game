Shader "Custom/TCGHolo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _MaskTex ("Foil Mask (trắng = có hiệu ứng)", 2D) = "white" {}

        [Header(Rainbow Foil)]
        _FoilIntensity ("Intensity", Range(0,1)) = 0.35
        _RainbowScale ("Scale", Range(0.2,5)) = 1.2
        _RainbowSpeed ("Speed", Range(-1,1)) = 0.05
        _TiltStrength ("Tilt Strength", Range(0,3)) = 1

        [Header(Sparkle)]
        _SparkleIntensity ("Intensity", Range(0,3)) = 1.3
        _SparkleDensity ("Density", Range(3,40)) = 12
        _SparkleSpeed ("Speed", Range(0,8)) = 2.5

        [Header(Glare)]
        _GlareIntensity ("Intensity", Range(0,1)) = 0.45
        _GlareWidth ("Width", Range(0.02,0.6)) = 0.18
        _GlareSpeed ("Speed", Range(0,2)) = 0.35

        [HideInInspector] _Flash ("Flash", Float) = 0
        [HideInInspector] _Tilt ("Tilt", Vector) = (0,0,0,0)
        [HideInInspector] _UVRect ("UV Rect", Vector) = (0,0,1,1)
        [HideInInspector] _Aspect ("Aspect", Float) = 0.714

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; float4 local : TEXCOORD1; };

            sampler2D _MainTex, _MaskTex;
            fixed4 _Color;
            float4 _Tilt, _UVRect, _ClipRect;
            float _Aspect, _Flash;
            float _FoilIntensity, _RainbowScale, _RainbowSpeed, _TiltStrength;
            float _SparkleIntensity, _SparkleDensity, _SparkleSpeed;
            float _GlareIntensity, _GlareWidth, _GlareSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.local = v.vertex;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            float2 hash22 (float2 p)
            {
                float3 p3 = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float3 rainbow (float h)
            {
                return saturate(abs(frac(h + float3(0.0, 0.6667, 0.3333)) * 6.0 - 3.0) - 1.0);
            }

            // Một lớp hạt sao 4 cánh, mỗi ô lưới một hạt
            float sparkleLayer (float2 p, float2 tilt)
            {
                float2 id = floor(p);
                float2 r = hash22(id);
                float2 r2 = hash22(id + 17.3);
                float2 d = frac(p) - 0.5 - (r - 0.5) * 0.2;

                float phase = _Time.y * _SparkleSpeed * (0.5 + r2.x) + r.x * 6.2831 + dot(tilt, r2 - 0.5) * 14.0;
                float twinkle = pow(saturate(sin(phase)), 8.0);

                float core = pow(saturate(1.0 - length(d) * 6.0), 2.0);
                float rayH = saturate(1.0 - abs(d.y) * 22.0) * saturate(1.0 - abs(d.x) * 2.5);
                float rayV = saturate(1.0 - abs(d.x) * 22.0) * saturate(1.0 - abs(d.y) * 2.5);

                return (core + (rayH * rayH + rayV * rayV) * 0.8) * twinkle * step(0.45, r2.y);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;

                float2 uv = (i.uv - _UVRect.xy) / _UVRect.zw;
                float2 p = uv * float2(_Aspect, 1.0);
                float2 tilt = _Tilt.xy;
                float mask = tex2D(_MaskTex, uv).r;

                // 1. Ánh cầu vồng
                float phase = (p.x + p.y) * _RainbowScale
                            + sin(p.y * 7.0 + p.x * 3.0) * 0.08
                            + (tilt.x + tilt.y) * _TiltStrength
                            + _Time.y * _RainbowSpeed;
                float band = 0.55 + 0.45 * sin((p.x - p.y * 0.6) * 9.0 + tilt.x * 5.0);
                float lum = dot(col.rgb, float3(0.299, 0.587, 0.114));
                float3 foil = rainbow(phase) * _FoilIntensity * band * (0.4 + 0.6 * lum) * mask;
                col.rgb = 1.0 - (1.0 - col.rgb) * (1.0 - foil);

                // 2. Hạt lấp lánh (2 lớp to nhỏ)
                float s = sparkleLayer(p * _SparkleDensity, tilt)
                        + sparkleLayer(p * _SparkleDensity * 1.9 + 5.7, tilt) * 0.6;
                float burst = sin(saturate(_Flash) * 3.14159);
                col.rgb += lerp(float3(1,1,1), rainbow(phase + 0.25), 0.35) * s * _SparkleIntensity * (1.0 + burst * 1.5) * mask;

                // 3. Vệt sáng quét chéo
                float x = p.x + p.y * 0.5;
                float center = lerp(-0.6, (_Aspect + 0.5) * 2.0, frac(_Time.y * _GlareSpeed)) + tilt.x * 0.3;
                float glare = smoothstep(_GlareWidth, 0.0, abs(x - center));
                col.rgb += glare * glare * _GlareIntensity * mask;

                // 4. Luồng sáng lớn khi khoe thẻ (script điều khiển _Flash từ 0 đến 1)
                float flashCenter = lerp(-0.6, _Aspect + 1.1, _Flash);
                float wide = smoothstep(0.55, 0.0, abs(x - flashCenter));
                col.rgb += (wide * wide * 0.8 * float3(1,1,1) + wide * rainbow(phase) * 0.35) * burst * mask;

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.local.xy, _ClipRect);
                #endif

                return col;
            }
            ENDCG
        }
    }
}
