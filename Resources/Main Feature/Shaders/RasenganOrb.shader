Shader "Custom/RasenganOrb"
{
    Properties
    {
        [HideInInspector] _Part ("Part", Float) = 0
        [HideInInspector] _ColorA ("A", Color) = (0,0.2,0.8,1)
        [HideInInspector] _ColorB ("B", Color) = (0.3,0.8,1,1)
        [HideInInspector] _ColorC ("C", Color) = (1,1,1,1)
        [HideInInspector] _Style ("Style", Float) = 0
        [HideInInspector] _Pattern ("Pattern", Float) = 0
        [HideInInspector] _PatternDark ("Pattern Dark", Float) = 0
        [HideInInspector] _Speed ("Speed", Float) = 1
        [HideInInspector] _Alpha ("Alpha", Float) = 1
        [HideInInspector] _Tilt ("Tilt", Float) = 0
        [HideInInspector] _Spin ("Spin", Float) = 0.8
        [HideInInspector] _Inner ("Inner", Float) = 0.357
        [HideInInspector] _White ("White", Float) = 0.85
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 obj : TEXCOORD1; float3 wn : TEXCOORD2; float3 wp : TEXCOORD3; };

            float4 _ColorA, _ColorB, _ColorC;
            float _Part, _Style, _Pattern, _PatternDark, _Speed, _Alpha, _Tilt, _Spin, _Inner, _White;

            v2f vert (appdata v)
            {
                v2f o;
                o.uv = v.uv * 2.0 - 1.0;
                o.obj = v.vertex.xyz;
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                if (_Part < 1.5)
                {
                    o.pos = UnityObjectToClipPos(v.vertex);
                }
                else
                {
                    // Shuriken và aura luôn quay về camera (nghiêng theo _Tilt)
                    float3 center = mul(UNITY_MATRIX_MV, float4(0, 0, 0, 1)).xyz;
                    float size = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                    float3 offset = float3(v.vertex.x, v.vertex.y * cos(_Tilt), v.vertex.y * sin(_Tilt)) * size;
                    o.pos = mul(UNITY_MATRIX_P, float4(center + offset, 1));
                }
                return o;
            }

            //BEGIN_CORE
            float hash31 (float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float noise3 (float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = lerp(hash31(i), hash31(i + float3(1, 0, 0)), f.x);
                float b = lerp(hash31(i + float3(0, 1, 0)), hash31(i + float3(1, 1, 0)), f.x);
                float c = lerp(hash31(i + float3(0, 0, 1)), hash31(i + float3(1, 0, 1)), f.x);
                float d = lerp(hash31(i + float3(0, 1, 1)), hash31(i + float3(1, 1, 1)), f.x);
                return lerp(lerp(a, b, f.y), lerp(c, d, f.y), f.z);
            }

            float fbm3 (float3 p)
            {
                return noise3(p) * 0.55 + noise3(p * 2.1 + 3.7) * 0.3 + noise3(p * 4.3 + 9.2) * 0.15;
            }

            float2 voro3 (float3 p)
            {
                float3 c = floor(p);
                float2 best = float2(8.0, 8.0);
                for (int z = -1; z <= 1; z++)
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float3 id = c + float3(x, y, z);
                    float3 h = float3(hash31(id), hash31(id + 17.1), hash31(id + 41.3));
                    float d = length(id + h - p);
                    if (d < best.x) best = float2(d, best.x);
                    else if (d < best.y) best.y = d;
                }
                return best;
            }

            float3 spin (float3 n, float a, float tilt)
            {
                float s = sin(a);
                float c = cos(a);
                n = float3(c * n.x + s * n.z, n.y, -s * n.x + c * n.z);
                s = sin(tilt);
                c = cos(tilt);
                return float3(n.x, c * n.y - s * n.z, s * n.y + c * n.z);
            }

            float lineAt (float x, float w)
            {
                return smoothstep(w, w * 0.35, abs(x));
            }

            // ---------- LÕI: 6 kiểu ----------
            float4 corePart (float3 n, float ndv, float t)
            {
                float v = 0.0;
                if (_Style < 0.5)        // Pulse
                    v = 0.55 + 0.25 * sin(t * 6.0) + 0.4 * noise3(n * 3.0 + t);
                else if (_Style < 1.5)   // Vortex
                {
                    float3 q = spin(n, t * 3.0 + n.y * 4.0, 0.4);
                    v = pow(0.5 + 0.5 * sin(atan2(q.z, q.x) * 5.0 + q.y * 9.0), 2.0) * 1.2;
                }
                else if (_Style < 2.5)   // Turbulent
                    v = smoothstep(0.3, 0.75, fbm3(spin(n, t * 2.0, 0.6) * 4.0 + t * 1.3)) * 1.3;
                else if (_Style < 3.5)   // Crystal
                {
                    float2 c = voro3(spin(n, t * 1.5, 0.3) * 3.2);
                    v = (1.0 - smoothstep(0.02, 0.18, c.y - c.x)) + c.x * 0.5;
                }
                else if (_Style < 4.5)   // Orbits
                {
                    float3 a = spin(n, t * 4.0, 0.9);
                    float3 b = spin(n, -t * 3.0, 2.2);
                    float3 c = spin(n, t * 2.5, -0.7);
                    v = lineAt(a.y, 0.12) + lineAt(b.x, 0.12) + lineAt(c.z, 0.12) + 0.2;
                }
                else                     // Starburst
                    v = pow(noise3(spin(n, t, 0.5) * 7.0 + t * 3.0), 4.0) * 3.0 + 0.25;

                float3 col = lerp(_ColorA.rgb, _ColorB.rgb, saturate(v));
                col = lerp(col, _ColorC.rgb, saturate(pow(ndv, 3.0) * 0.85 + max(v - 1.0, 0.0)));
                float a2 = saturate(pow(ndv, 0.6) * 1.15);
                return float4(col * a2 + _ColorB.rgb * pow(1.0 - ndv, 2.0) * 0.35, a2 * 0.95);
            }

            // ---------- HOA VĂN: 10 loại ----------
            float pattern (float3 n, float t)
            {
                float3 q = spin(n, t * 1.2, 0.35);
                float3 an = abs(q);
                // chiếu lên 6 mặt khối lập phương để hoa văn không bị méo ở cực
                float2 f = an.x > an.y && an.x > an.z ? q.yz / an.x : (an.y > an.z ? q.xz / an.y : q.xy / an.z);
                float lon = atan2(q.z, q.x);
                float r = length(f);
                float a = atan2(f.y, f.x);

                if (_Pattern < 0.5)          // Swirl: xoáy trên mỗi mặt
                    return lineAt(sin(a * 2.0 + r * 9.0 - t * 2.0), 0.45) * smoothstep(0.85, 0.65, r) + lineAt(r - 0.85, 0.05);
                if (_Pattern < 1.5)          // Rings
                    return lineAt(sin(r * 16.0 - t * 3.0), 0.35) * smoothstep(1.05, 0.9, r);
                if (_Pattern < 2.5)          // Hexagon
                {
                    float2 h = f * 3.0;
                    float2 s = float2(1.0, 1.732);
                    float2 g1 = frac(h / s) * s - s * 0.5;
                    float2 g2 = frac((h - s * 0.5) / s) * s - s * 0.5;
                    float2 g = dot(g1, g1) < dot(g2, g2) ? g1 : g2;
                    float2 ag = abs(g);
                    return smoothstep(0.42, 0.49, max(dot(ag, float2(0.5, 0.866)), ag.x));
                }
                if (_Pattern < 3.5)          // Cracks
                {
                    float2 c = voro3(q * 3.0);
                    return 1.0 - smoothstep(0.02, 0.14, c.y - c.x);
                }
                if (_Pattern < 4.5)          // Runes
                {
                    float2 cell = floor(f * 9.0);
                    float2 in9 = frac(f * 9.0);
                    float on = step(0.52, hash31(float3(cell, floor(t * 0.7))));
                    return on * step(0.15, in9.x) * step(in9.x, 0.85) * step(0.15, in9.y) * step(in9.y, 0.85) * lineAt(frac(r * 2.2) - 0.5, 0.3);
                }
                if (_Pattern < 5.5)          // Waves
                    return lineAt(sin(q.y * 16.0 + sin(lon * 6.0 + t * 3.0) * 1.6), 0.4);
                if (_Pattern < 6.5)          // Dots
                {
                    float2 d = frac(f * 3.0) - 0.5;
                    float l = length(d);
                    return lineAt(l - 0.3, 0.07) + smoothstep(0.14, 0.08, l);
                }
                if (_Pattern < 7.5)          // Helix
                    return lineAt(sin(lon * 6.0 + q.y * 11.0 - t * 2.0), 0.35);
                if (_Pattern < 8.5)          // Stars
                {
                    float2 d = abs(frac(f * 2.5) - 0.5);
                    return smoothstep(0.34, 0.24, sqrt(d.x) + sqrt(d.y) - 0.36);
                }
                return lineAt(sin(lon * 10.0 + sin(q.y * 7.0 + t * 2.0) * 3.0), 0.3) * smoothstep(0.95, 0.7, abs(q.y));   // Veins
            }

            // ---------- VỎ: 16 nguyên tố ----------
            float4 shellPart (float3 n, float ndv, float t)
            {
                float3 q = spin(n, t * 1.6, 0.35);
                float v = 0.0;
                float op = 0.0;
                if (_Style < 0.5)        // Lava
                {
                    float2 c = voro3(q * 3.0 + fbm3(q * 4.0 + t * 0.5));
                    v = pow(saturate(1.0 - (c.y - c.x) * 2.2), 3.0) * 1.3;
                    op = v + 0.35 * step(0.15, c.y - c.x);
                }
                else if (_Style < 1.5)   // Leaf
                {
                    float2 c = voro3(q * 5.0);
                    float leaf = smoothstep(0.62, 0.45, c.x) * step(0.35, noise3(q * 3.0));
                    v = leaf * (0.45 + 0.6 * noise3(q * 12.0));
                    op = leaf * 0.9;
                }
                else if (_Style < 2.5)   // Wind
                {
                    float3 w = spin(n, t * 4.0 + n.y * 3.0, 0.5);
                    v = pow(fbm3(float3(w.x * 2.0, w.y * 11.0, w.z * 2.0)), 2.0) * 2.8;
                    op = saturate(v) * 0.8;
                }
                else if (_Style < 3.5)   // Water
                {
                    float2 c = voro3(q * 3.5 + fbm3(q * 3.0 + t));
                    v = pow(saturate(1.0 - (c.y - c.x)), 4.0) * 1.2;
                    op = v * 0.8 + 0.15;
                }
                else if (_Style < 4.5)   // Lightning
                {
                    float m = fbm3(q * 4.0 + floor(t * 10.0) * 1.37);
                    v = pow(saturate(1.0 - abs(m - 0.5) * 14.0), 2.0) * 1.6;
                    op = v;
                }
                else if (_Style < 5.5)   // Ice
                {
                    float2 c = voro3(q * 4.0);
                    v = pow(saturate(1.0 - (c.y - c.x) * 4.0), 2.0) + c.x * 0.45;
                    op = v * 0.7 + 0.12;
                }
                else if (_Style < 6.5)   // Rock
                {
                    float2 c = voro3(q * 2.6 + noise3(q * 7.0) * 0.35);
                    float plate = smoothstep(0.08, 0.2, c.y - c.x);
                    v = plate * (0.2 + 0.55 * fbm3(q * 9.0));
                    op = plate * step(0.3, noise3(q * 2.0 + t * 0.2));
                }
                else if (_Style < 7.5)   // Sand
                {
                    float3 w = spin(n, t * 3.0, 0.2);
                    float g = noise3(w * 28.0);
                    v = fbm3(float3(w.x * 3.0, w.y * 8.0, w.z * 3.0)) * 0.9 + pow(g, 5.0) * 2.0;
                    op = saturate(v * 1.1 - 0.15);
                }
                else if (_Style < 8.5)   // Shadow
                {
                    float m = fbm3(q * 3.0 + fbm3(q * 5.0 - t) * 2.0);
                    v = pow(saturate(1.0 - abs(m - 0.5) * 6.0), 2.0) * 0.9;
                    op = smoothstep(0.35, 0.65, m) * 0.9 + v;
                }
                else if (_Style < 9.5)   // Holy
                {
                    float m = noise3(float3(n.x * 5.0, n.y * 5.0, n.z * 5.0) + float3(0.0, -t * 3.0, 0.0));
                    v = pow(m, 3.0) * 2.0 + pow(1.0 - ndv, 2.0);
                    op = v * 0.6;
                }
                else if (_Style < 10.5)  // Poison
                {
                    float2 c = voro3(q * 4.5 + float3(0.0, -t * 1.5, 0.0));
                    v = lineAt(c.x - 0.38, 0.09) + smoothstep(0.4, 0.1, c.x) * 0.35 + fbm3(q * 4.0 + t) * 0.35;
                    op = saturate(v);
                }
                else if (_Style < 11.5)  // Crystal
                {
                    float2 c = voro3(q * 2.4);
                    float facet = frac(c.x * 3.0 + c.y * 2.0 + t * 0.3);
                    v = facet * 0.7 + (1.0 - smoothstep(0.01, 0.06, c.y - c.x));
                    op = 0.2 + v * 0.55;
                }
                else if (_Style < 12.5)  // Magnet (cát từ)
                {
                    float m = sin(q.y * 14.0 + fbm3(q * 4.0 + t * 0.4) * 9.0);
                    v = smoothstep(0.2, 0.9, m) * 0.75 + pow(noise3(q * 25.0), 6.0) * 3.0;
                    op = saturate(v);
                }
                else if (_Style < 13.5)  // Scorch (lửa cuộn)
                {
                    float m = fbm3(q * 4.0 + float3(0.0, -t * 3.0, 0.0));
                    v = smoothstep(0.4, 0.78, m) * 1.5;
                    op = saturate(v);
                }
                else if (_Style < 14.5)  // Plasma
                {
                    float m = sin(q.x * 6.0 + t * 3.0) + sin(q.y * 7.0 - t * 4.0) + sin(q.z * 5.0 + t * 2.0) + fbm3(q * 4.0) * 3.0;
                    v = pow(0.5 + 0.5 * sin(m * 2.5), 3.0) * 1.3;
                    op = v * 0.85;
                }
                else                     // Galaxy
                {
                    float neb = pow(fbm3(q * 3.0 + fbm3(q * 2.0 + t * 0.3) * 2.0), 2.0) * 1.8;
                    v = neb + pow(noise3(q * 22.0), 9.0) * 5.0;
                    op = saturate(v) * 0.9 + 0.1;
                }

                float rim = pow(1.0 - ndv, 2.5);
                float3 col = lerp(_ColorA.rgb, _ColorB.rgb, saturate(v));
                col = lerp(col, float3(1, 1, 1), saturate(v - 1.0));
                float alpha = saturate(op) * (0.6 + 0.35 * (1.0 - ndv));

                float pat = saturate(pattern(n, t)) * (0.35 + 0.65 * ndv);
                float3 patCol = _PatternDark > 0.5 ? _ColorA.rgb * 0.15 : lerp(_ColorB.rgb, float3(1, 1, 1), 0.55);
                col = lerp(col, patCol, pat);
                alpha = saturate(alpha + pat * 0.75);

                float3 glow = _ColorB.rgb * rim * 0.9 + float3(1, 1, 1) * pow(saturate(dot(n, float3(-0.45, 0.6, -0.66))), 24.0) * 0.5;
                return float4(col * alpha + glow, saturate(alpha + rim * 0.3));
            }

            // ---------- SHURIKEN: ngôi sao 4 cánh ôm quanh quả cầu, 6 dáng ----------
            float4 bladePart (float2 p, float t)
            {
                float r = length(p);
                if (r > 1.0) return float4(0, 0, 0, 0);

                float sharp = 2.4;                               // Classic
                float hook = 0.22;
                if (_Style > 0.5) { sharp = 4.0; hook = 0.1; }   // Slim
                if (_Style > 1.5) { sharp = 1.6; hook = 0.18; }  // Wide
                if (_Style > 2.5) { sharp = 2.6; hook = 0.65; }  // Hooked
                if (_Style > 3.5) { sharp = 2.2; hook = 0.22; }  // Saw, Flame

                // hook chỉ uốn nhẹ phần mũi, gốc cánh vẫn ôm thẳng vào cầu
                float a = atan2(p.y, p.x) + hook * r * r * r - t * _Spin;
                float k = frac(a / 1.5707963) - 0.5;
                float x = saturate(1.0 - abs(k) * 2.0);          // 1 = trục cánh, 0 = khe giữa hai cánh

                float valley = _Inner * 1.22;
                float edgeR = valley + (0.95 - valley) * pow(x, sharp);
                if (_Style > 3.5 && _Style < 4.5) edgeR -= 0.055 * frac(edgeR * 11.0) * step(valley + 0.04, edgeR);
                if (_Style > 4.5) edgeR += (noise3(float3(cos(a) * 9.0, sin(a) * 9.0, r * 6.0 - t * 5.0)) - 0.5) * 0.16 * saturate(x * 2.0);

                float d = r - edgeR;                             // < 0 là bên trong lưỡi
                float hole = smoothstep(_Inner * 0.9, _Inner * 1.08, r);   // chừa chỗ cho quả cầu
                float body = smoothstep(0.014, -0.014, d) * hole;
                float edge = lineAt(d, 0.02) * hole;
                float halo = exp(-max(d, 0.0) * 16.0) * smoothstep(1.0, 0.82, r) * hole;
                float ring = exp(-abs(r - _Inner * 1.04) * 28.0);          // vầng sáng viền cầu

                // vệt năng lượng chảy từ quả cầu ra mũi cánh
                float streak = pow(noise3(float3(k * 38.0, r * 4.0 - t * 5.0, floor(a / 1.5707963))), 3.0) * body;

                float3 bodyCol = lerp(_ColorB.rgb, float3(1, 1, 1), _White);
                float3 col = lerp(bodyCol, _ColorB.rgb, saturate(smoothstep(-0.11, 0.0, d) * 0.7 + streak));
                col = lerp(col, float3(1, 1, 1), edge);
                float alpha = saturate(body * 0.93 + edge);
                float3 glow = _ColorB.rgb * (halo * (1.0 - body) * 0.55) + lerp(_ColorB.rgb, float3(1, 1, 1), 0.6) * ring * 0.8;
                return float4(col * alpha + glow, saturate(alpha + ring * 0.3));
            }

            // ---------- AURA: 0 tắt, 1..5 ----------
            float4 auraPart (float2 p, float t)
            {
                float r = length(p);
                if (_Style < 0.5 || r > 1.0) return float4(0, 0, 0, 0);
                float a = atan2(p.y, p.x);
                float3 dir = float3(cos(a), sin(a), 0.0);
                float fade = smoothstep(1.0, 0.6, r);
                float outside = smoothstep(0.3, 0.46, r);
                float v = exp(-abs(r - 0.45) * 6.0) * 0.35;

                if (_Style < 1.5)        // Glow
                    v = exp(-max(r - 0.42, 0.0) * 5.0) * (0.55 + 0.12 * sin(t * 5.0));
                else if (_Style < 2.5)   // Flame
                {
                    float n = fbm3(dir * 4.0 + float3(0.0, 0.0, r * 7.0 - t * 4.0));
                    v += smoothstep(0.35, 0.8, n + (0.62 - r) * 0.9) * outside * 0.9;
                }
                else if (_Style < 3.5)   // Swirl
                {
                    float s = sin(a * 3.0 + r * 16.0 - t * 8.0);
                    v += pow(saturate(s), 3.0) * outside * noise3(dir * 3.0 + t) * 1.3;
                }
                else if (_Style < 4.5)   // Spark
                {
                    float n = noise3(dir * 14.0 + floor(t * 12.0) * 2.3);
                    v += pow(n, 6.0) * 4.0 * outside * step(frac(r * 3.0 - t * 2.0), 0.6);
                }
                else                     // Rings
                    v += pow(saturate(sin(r * 30.0 - t * 9.0)), 8.0) * outside * 0.8;

                v *= fade * smoothstep(0.1, 0.35, r);
                float3 col = lerp(_ColorA.rgb, _ColorB.rgb, saturate(v * 1.4)) * v;
                return float4(col, saturate(v * 0.45));
            }
            //END_CORE

            float4 frag (v2f i) : SV_Target
            {
                float t = _Time.y * _Speed;
                float4 c;
                if (_Part < 1.5)
                {
                    float3 view = normalize(_WorldSpaceCameraPos - i.wp);
                    float facing = dot(normalize(i.wn), view);
                    clip(facing);
                    float3 n = normalize(i.obj);
                    c = _Part < 0.5 ? corePart(n, saturate(facing), t) : shellPart(n, saturate(facing), t);
                }
                else if (_Part < 2.5) c = bladePart(i.uv, t);
                else c = auraPart(i.uv, t);
                return c * _Alpha;
            }
            ENDCG
        }
    }
}
