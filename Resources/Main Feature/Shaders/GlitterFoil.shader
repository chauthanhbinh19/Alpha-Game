Shader "Custom/GlitterFoil"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _DarkColor ("Dark", Color) = (0.45,0.28,0.03,1)
        _BaseColor ("Base", Color) = (0.95,0.72,0.18,1)
        _LightColor ("Light", Color) = (1,0.97,0.70,1)
        _OutlineColor ("Outline", Color) = (0.22,0.10,0,0.9)
        _Rainbow ("Rainbow", Range(0,1)) = 0
        _OutlineWidth ("Outline Width", Range(0,6)) = 2
        _Bevel ("Bevel", Range(0,2)) = 0.8
        _GrainSize ("Grain Size", Range(1,12)) = 3.5
        _GrainAmount ("Grain Amount", Range(0,1.5)) = 0.9
        _SparkleSize ("Sparkle Spacing", Range(15,150)) = 42
        _SparkleAmount ("Sparkle Amount", Range(0,3)) = 1.3
        _Speed ("Speed", Range(0,3)) = 1

        [HideInInspector] _SDF ("SDF (TextMeshPro)", Float) = 0
        [HideInInspector] _PixelScale ("Pixel Scale", Float) = 1
        [HideInInspector] _Tilt ("Tilt", Vector) = (0,0,0,0)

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

            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _ClipRect;
            float4 _DarkColor, _BaseColor, _LightColor, _OutlineColor, _Tilt;
            float _Rainbow, _OutlineWidth, _Bevel, _GrainSize, _GrainAmount;
            float _SparkleSize, _SparkleAmount, _Speed, _SDF, _PixelScale;

            v2f vert (appdata v)
            {
                v2f o;
                o.local = v.vertex;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            //BEGIN_CORE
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

            // Ảnh thường: lấy alpha. TextMeshPro: alpha là khoảng cách (SDF)
            float shapeAt (float2 uv, float grow)
            {
                float a = tex2D(_MainTex, uv).a;
                if (_SDF > 0.5) return smoothstep(0.45 - grow, 0.55 - grow, a);
                return a;
            }

            // Hạt kim tuyến: mỗi mảnh nhỏ có một góc phản xạ riêng
            float2 flake (float2 p)
            {
                float2 cell = floor(p);
                float best = 9.0;
                float2 id = cell;
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 c = cell + float2(x, y);
                    float d = length(c + hash22(c) - p);
                    if (d < best) { best = d; id = c; }
                }
                return hash22(id + 41.7);
            }

            float star (float2 p, float2 tilt)
            {
                float2 id = floor(p);
                float2 r = hash22(id);
                float2 r2 = hash22(id + 17.3);
                float2 d = frac(p) - 0.5 - (r - 0.5) * 0.4;
                float tw = pow(saturate(sin(_Time.y * _Speed * (1.5 + 2.0 * r2.x) + r.x * 6.2831 + dot(tilt, r2 - 0.5) * 12.0)), 6.0);
                float core = pow(saturate(1.0 - length(d) * 7.0), 2.0);
                float rayH = saturate(1.0 - abs(d.y) * 24.0) * saturate(1.0 - abs(d.x) * 3.3);
                float rayV = saturate(1.0 - abs(d.x) * 24.0) * saturate(1.0 - abs(d.y) * 3.3);
                return (core + rayH * rayH + rayV * rayV) * tw;
            }

            float4 glitter (float2 uv, float2 pix, float4 vcol)
            {
                float2 tilt = _Tilt.xy;
                float2 e = _MainTex_TexelSize.xy * 1.5;
                float grow = _OutlineWidth * 0.05;

                float a = shapeAt(uv, 0.0);

                // Viền ngoài
                float2 o = _MainTex_TexelSize.xy * _OutlineWidth;
                float outer = a;
                if (_OutlineWidth > 0.0)
                {
                    if (_SDF > 0.5) outer = shapeAt(uv, grow);
                    else
                    {
                        for (int k = 0; k < 8; k++)
                        {
                            float ang = k * 0.785398;
                            outer = max(outer, shapeAt(uv + float2(cos(ang), sin(ang)) * o, 0.0));
                        }
                    }
                }

                // Nổi khối (bevel) từ độ dốc của alpha
                float2 grad = float2(shapeAt(uv - float2(e.x, 0), 0.0) - shapeAt(uv + float2(e.x, 0), 0.0),
                                     shapeAt(uv - float2(0, e.y), 0.0) - shapeAt(uv + float2(0, e.y), 0.0));
                float bevel = dot(grad, float2(-0.6, 0.8)) * _Bevel;

                // Dải phản quang kim loại
                float wave = sin((pix.x + pix.y * 0.6) * 0.035 + (tilt.x + tilt.y) * 4.0 + _Time.y * _Speed * 1.2);
                float m = saturate(0.5 + 0.35 * wave + 0.15 * sin(pix.y * 0.09 - pix.x * 0.02 + tilt.y * 6.0) + bevel);

                float3 dark = _DarkColor.rgb, base = _BaseColor.rgb, light = _LightColor.rgb;
                if (_Rainbow > 0.001)
                {
                    float3 hue = rainbow(pix.x * 0.004 + pix.y * 0.002 + tilt.x + _Time.y * _Speed * 0.12);
                    dark  = lerp(dark,  hue * 0.45, _Rainbow);
                    base  = lerp(base,  hue * 0.85 + 0.1, _Rainbow);
                    light = lerp(light, hue * 0.35 + 0.65, _Rainbow);
                }
                float3 rgb = m < 0.5 ? lerp(dark, base, m * 2.0) : lerp(base, light, m * 2.0 - 1.0);

                // Kim tuyến
                float2 f = flake(pix / _GrainSize);
                float glint = sin(f.x * 6.2831 + (tilt.x - tilt.y) * 9.0 + _Time.y * _Speed * (1.0 + 2.0 * f.y));
                rgb = lerp(rgb, dark, saturate(-glint) * 0.45 * _GrainAmount);
                rgb = lerp(rgb, light, saturate(pow(saturate(glint), 3.0) * _GrainAmount));
                rgb += pow(saturate(glint), 14.0) * step(0.75, f.y) * _GrainAmount * 0.8;

                // Ghép viền + chữ
                float outlineA = saturate(outer - a) * _OutlineColor.a;
                float alpha = a + outlineA * (1.0 - a);
                float3 col = (rgb * a + _OutlineColor.rgb * outlineA * (1.0 - a)) / max(alpha, 0.0001);

                // Sao lấp lánh, được phép toả nhẹ ra ngoài nét chữ
                float near = a;
                float2 h = _MainTex_TexelSize.xy * (_OutlineWidth + 4.0);
                if (_SDF < 0.5)
                {
                    near = max(near, max(shapeAt(uv + float2(h.x, 0), 0.0), shapeAt(uv - float2(h.x, 0), 0.0)));
                    near = max(near, max(shapeAt(uv + float2(0, h.y), 0.0), shapeAt(uv - float2(0, h.y), 0.0)));
                }
                else near = shapeAt(uv, 0.3);
                float s = saturate(star(pix / _SparkleSize, tilt) * _SparkleAmount) * near;
                col = lerp(col, lerp(light, float3(1, 1, 1), 0.7), s);
                alpha = max(alpha, s);

                return float4(saturate(col), alpha * vcol.a);
            }
            //END_CORE

            float4 frag (v2f i) : SV_Target
            {
                float4 col = glitter(i.uv, i.local.xy * _PixelScale, i.color);
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.local.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
