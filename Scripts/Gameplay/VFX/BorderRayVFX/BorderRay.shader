Shader "VFX/BorderRay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _HeadColor ("Head Color", Color) = (1,0.97,0.86,1)
        _MidColor ("Mid Color", Color) = (1,0.76,0.2,1)
        _TailColor ("Tail Color", Color) = (0.7,0.35,0,1)
        _Speed ("Speed (loops/s)", Float) = 0.45
        _Count ("Ray Count", Float) = 2
        _Length ("Tail Length (0-1)", Range(0.02,1)) = 0.34
        _GlowWidth ("Glow Width", Range(0.004,0.06)) = 0.02
        _Jitter ("Jitter", Range(0,0.03)) = 0
        _Flicker ("Flicker", Range(0,1)) = 0
        _Sparkle ("Sparkle", Range(0,1)) = 0.5
        _Rainbow ("Rainbow", Range(0,1)) = 0
        _Counter ("Counter Ray (0/1)", Float) = 0
        _BaseAlpha ("Base Ring", Range(0,1)) = 0.35
        _Intensity ("Intensity", Range(0,3)) = 1

        _Margin ("Ring Margin (UV)", Float) = 0.11328125
        _Radius ("Corner Radius (UV)", Float) = 0.130859375
        _Thickness ("Thickness (UV)", Float) = 0.0234375
        _Aspect ("Aspect (x,y)", Vector) = (1,1,0,0)

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="False" }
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
        Blend One OneMinusSrcAlpha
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
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 world : TEXCOORD1; };

            float4 _Color, _HeadColor, _MidColor, _TailColor, _Aspect, _ClipRect;
            float _Speed, _Count, _Length, _GlowWidth, _Jitter, _Flicker, _Sparkle, _Rainbow, _Counter;
            float _BaseAlpha, _Intensity, _Margin, _Radius, _Thickness;

            v2f vert (appdata v)
            {
                v2f o;
                o.world = v.vertex;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            float hash (float n) { return frac(sin(n * 127.1) * 43758.5453); }

            // Noise tuần hoàn để không bị đứt ở điểm nối của vòng
            float loopNoise (float x, float period)
            {
                float i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                float a = i - period * floor(i / period);
                float b = (i + 1) - period * floor((i + 1) / period);
                return lerp(hash(a), hash(b), f);
            }

            void addRay (float dir, float offset, float t, float perimeter, float2 p, float sd,
                         float core, float halo, float dist0, inout float3 col, inout float energy)
            {
                float time = _Time.y;
                float count = max(1, floor(_Count + 0.5));
                float seg = 1.0 / count;
                float d = frac((dir * (time * _Speed - t)) * count + offset) * seg;
                float len = min(_Length, seg);
                float tail = pow(saturate(1 - d / len), 1.6);
                float front = exp(-(seg - d) * perimeter / 0.012);
                float k = saturate(d / len);

                float3 c = k < 0.5 ? lerp(_HeadColor.rgb, _MidColor.rgb, k * 2)
                                   : lerp(_MidColor.rgb, _TailColor.rgb, k * 2 - 1);
                if (front > tail) c = _HeadColor.rgb;
                float3 rain = saturate(0.5 + 0.5 * cos(6.2831853 * (frac(t + time * 0.15) + float3(0, 0.667, 0.333)))) * 1.25;
                c = lerp(c, rain, _Rainbow * saturate(k * 4));

                float flicker = 1 - _Flicker * loopNoise(t * 64 + time * 17 * dir, 64);
                float e = max(tail, front) * flicker;

                float ds = min(d, seg - d) * perimeter;
                float g = _GlowWidth * 1.3;
                float flare = exp(-(ds * ds + dist0 * dist0) / (g * g));
                col += c * (e * (core * 1.25 + halo * 0.9)) + _HeadColor.rgb * (flare * 0.9);

                // Hạt lấp lánh quanh đuôi tia
                float cell = floor(t * 90), across = floor((sd + 0.5) * 70);
                float r1 = hash(cell + across * 57.3);
                float tw = pow(saturate(sin(time * (6 + r1 * 9) + r1 * 40)), 6);
                float lx = frac(t * 90) - 0.5, ly = frac((sd + 0.5) * 70) - 0.5;
                float dotMask = exp(-(lx * lx + ly * ly) * 22) * step(0.72, r1) * tw;
                float sp = dotMask * saturate(tail * 1.4) * exp(-dist0 / (_GlowWidth * 1.5)) * _Sparkle * 1.6;
                col += lerp(_MidColor.rgb, _HeadColor.rgb, 0.6) * sp;

                energy = max(energy, e * max(core, halo * 0.8) + flare + sp);
            }

            float4 frag (v2f IN) : SV_Target
            {
                float time = _Time.y;
                float2 p = (IN.uv - 0.5) * _Aspect.xy;
                float2 b = 0.5 * _Aspect.xy - _Margin;
                float r = min(_Radius, min(b.x, b.y));
                float2 s = b - r;
                float2 ap = abs(p);
                float2 q = ap - s;

                // Khoảng cách có dấu tới đường giữa viền
                float sd = length(max(q, 0)) + min(max(q.x, q.y), 0) - r;

                // Toạ độ chạy dọc viền t: 0..1, theo chiều kim đồng hồ từ giữa cạnh trên
                float arcCorner = 1.5707963 * r;
                float quarter = s.x + s.y + arcCorner;
                float perimeter = 4 * quarter;
                float a;
                if (q.x > 0 && q.y > 0) a = s.x + atan2(q.x, q.y) * r;
                else if (q.y > q.x)     a = min(ap.x, s.x);
                else                    a = s.x + arcCorner + s.y - min(ap.y, s.y);
                float arc = p.x >= 0 ? (p.y >= 0 ? a : 2 * quarter - a)
                                     : (p.y >= 0 ? 4 * quarter - a : 2 * quarter + a);
                float t = arc / perimeter;

                float n = loopNoise(t * 48 + time * 9, 48) + loopNoise(t * 96 - time * 13, 96) - 1;
                float d = abs(sd + n * _Jitter);
                float dist0 = abs(sd);
                float aa = max(fwidth(sd), 0.0005);
                float core = smoothstep(_Thickness * 0.5 + aa, _Thickness * 0.5 - aa, d);
                float halo = exp(-d / _GlowWidth) * smoothstep(_Margin, _Margin * 0.45, dist0);

                float3 col = 0;
                float energy = 0;
                addRay(1, 0, t, perimeter, p, sd, core, halo, dist0, col, energy);
                if (_Counter > 0.5) addRay(-1, 0.5, t, perimeter, p, sd, core, halo, dist0, col, energy);

                col *= _Intensity;
                float ring = core * _BaseAlpha;
                col += _MidColor.rgb * ring + _TailColor.rgb * (halo * _BaseAlpha * 0.35);
                float alpha = saturate(ring + energy * 0.85 * _Intensity);

                // Cạnh quad luôn trong suốt
                float2 edge = min(IN.uv, 1 - IN.uv) * _Aspect.xy;
                float fade = saturate(min(edge.x, edge.y) / 0.02);
                float4 result = float4(col * IN.color.rgb, alpha) * IN.color.a * fade;

                #ifdef UNITY_UI_CLIP_RECT
                result *= UnityGet2DClipping(IN.world.xy, _ClipRect);
                #endif
                return result;
            }
            ENDCG
        }
    }
}
