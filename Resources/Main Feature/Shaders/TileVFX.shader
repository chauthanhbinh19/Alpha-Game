Shader "Custom/TileVFX"
{
    Properties
    {
        _MainColor ("Main", Color) = (0.05,0.35,0.9,1)
        _AccentColor ("Accent", Color) = (0.4,0.95,1,1)
        [IntRange] _Element ("Element", Range(0,11)) = 0
        [IntRange] _Border ("Border Style", Range(0,9)) = 0
        [IntRange] _Shape ("Shape (0 Hex, 1 Hex ngang, 2 Vuong, 3 Tron)", Range(0,3)) = 0
        _Speed ("Speed", Range(0,3)) = 1
        _Scale ("Pattern Scale", Range(0.4,2.5)) = 1
        _Fill ("Fill", Range(0,1.5)) = 0.75
        _Glow ("Glow", Range(0,3)) = 1.2
        _Width ("Border Width", Range(0.005,0.05)) = 0.018
        [Toggle] _TopOnly ("Only Top Face", Float) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Back
        ZWrite Off
        Offset -1, -1
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float up : TEXCOORD1; };

            float4 _MainColor, _AccentColor;
            float _Element, _Border, _Shape, _Speed, _Scale, _Fill, _Glow, _Width, _TopOnly;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.up = UnityObjectToWorldNormal(v.normal).y;
                return o;
            }

            //BEGIN_CORE
            float2 hash22 (float2 p)
            {
                float3 p3 = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float noise (float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash22(i).x, hash22(i + float2(1, 0)).x, f.x),
                            lerp(hash22(i + float2(0, 1)).x, hash22(i + float2(1, 1)).x, f.x), f.y);
            }

            float fbm (float2 p)
            {
                float s = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++) { s += a * noise(p); p = p * 2.03 + 7.1; a *= 0.5; }
                return s;
            }

            // x = khoảng cách gần nhất, y = gần nhì
            float2 voronoi (float2 p, float t)
            {
                float2 c = floor(p);
                float2 best = float2(8.0, 8.0);
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 id = c + float2(x, y);
                    float2 h = hash22(id);
                    float d = length(id + 0.5 + 0.4 * sin(t + 6.2831 * h) - p);
                    if (d < best.x) best = float2(d, best.x);
                    else if (d < best.y) best.y = d;
                }
                return best;
            }

            float2 rot (float2 p, float a)
            {
                float s = sin(a);
                float c = cos(a);
                return float2(c * p.x - s * p.y, s * p.x + c * p.y);
            }

            float shapeSDF (float2 p, float r)
            {
                if (_Shape > 2.5) return length(p) - r;
                if (_Shape > 1.5)
                {
                    float2 q = abs(p) - (r - 0.05);
                    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - 0.05;
                }
                if (_Shape < 0.5) p = p.yx;            // lục giác đỉnh nhọn hướng lên
                p = abs(p);
                p -= 2.0 * min(dot(float2(-0.866025, 0.5), p), 0.0) * float2(-0.866025, 0.5);
                p -= float2(clamp(p.x, -0.57735 * r, 0.57735 * r), r);
                return length(p) * sign(p.y);
            }

            // ---------- 12 hệ: hoa văn chuyển động trong lòng ô ----------
            float element (float2 p, float t)
            {
                float2 q = p * _Scale;
                float r = length(q);
                float a = atan2(q.y, q.x);
                float v = 0.0;

                if (_Element < 0.5)          // Nước: vân sáng đáy hồ + gợn tròn
                {
                    float2 w = q * 7.0 + float2(fbm(q * 4.0 + t * 0.3), fbm(q * 4.0 - t * 0.25)) * 1.6;
                    float2 c = voronoi(w, t * 1.6);
                    v = pow(saturate(1.0 - (c.y - c.x)), 5.0) + 0.3 * pow(saturate(sin(r * 45.0 - t * 4.0)), 6.0);
                }
                else if (_Element < 1.5)     // Gió: luồng khí xoáy
                {
                    float2 w = rot(q, r * 7.0 - t * 1.8);
                    v = pow(fbm(float2(w.x * 4.0, w.y * 16.0)), 2.0) * 2.6 * smoothstep(0.02, 0.2, r);
                }
                else if (_Element < 2.5)     // Lửa: ngọn lửa bốc lên
                {
                    float n = fbm(q * float2(8.0, 6.0) + float2(0.0, -t * 2.2));
                    float m = fbm(q * 14.0 + float2(n * 2.0, -t * 3.0));
                    v = smoothstep(0.35, 0.85, n * 0.7 + m * 0.5 - q.y * 0.6) * 1.3;
                }
                else if (_Element < 3.5)     // Sét: tia điện phân nhánh
                {
                    float step8 = floor(t * 8.0);
                    float n1 = fbm(q * 6.0 + hash22(float2(step8, 1.0)) * 20.0);
                    float n2 = fbm(q * 9.0 - t * 1.5);
                    v = pow(saturate(1.0 - abs(n1 - 0.5) * 9.0), 3.0) * 1.3 + pow(saturate(1.0 - abs(n2 - 0.5) * 12.0), 3.0) * 0.6;
                }
                else if (_Element < 4.5)     // Băng: mảnh tinh thể + ánh quét
                {
                    float2 c = voronoi(q * 8.0, 0.0);
                    float crack = pow(saturate(1.0 - (c.y - c.x) * 3.0), 3.0);
                    float sweep = pow(saturate(sin((q.x + q.y) * 7.0 - t * 2.0)), 8.0);
                    v = crack * 0.8 + sweep * 0.7 + c.x * 0.2;
                }
                else if (_Element < 5.5)     // Đất / dung nham: khe nứt thở sáng
                {
                    float2 c = voronoi(q * 6.0 + fbm(q * 9.0) * 0.8, 0.0);
                    float crack = pow(saturate(1.0 - (c.y - c.x) * 2.5), 3.0);
                    v = crack * (0.6 + 0.8 * noise(q * 5.0 + t * 0.9)) + 0.15 * fbm(q * 12.0);
                }
                else if (_Element < 6.5)     // Thiên nhiên: hoa lá xoay
                {
                    float k1 = 0.17 + 0.08 * sin(a * 6.0 + t);
                    float k2 = 0.27 + 0.05 * sin(a * 9.0 - t * 1.4);
                    v = pow(saturate(1.0 - abs(r - k1) * 25.0), 2.0) + pow(saturate(1.0 - abs(r - k2) * 30.0), 2.0);
                    float2 leaf = rot(q, -t * 0.4) * 9.0;
                    float2 h = hash22(floor(leaf));
                    float2 d = rot(frac(leaf) - 0.5, h.x * 6.28 + t);
                    v += smoothstep(0.3, 0.2, length(d * float2(1.0, 2.4))) * step(0.6, h.y) * 0.8;
                }
                else if (_Element < 7.5)     // Độc: bong bóng sủi
                {
                    float2 w = q * 8.0 + float2(sin(q.y * 12.0 + t) * 0.3, -t * 1.3);
                    float2 h = hash22(floor(w));
                    float d = length(frac(w) - 0.5 - (h - 0.5) * 0.4);
                    float rad = 0.1 + 0.22 * h.x;
                    v = (smoothstep(0.08, 0.0, abs(d - rad)) + smoothstep(rad, 0.0, d) * 0.3) * step(0.35, h.y);
                    v += fbm(q * 6.0 + t * 0.4) * 0.45;
                }
                else if (_Element < 8.5)     // Ánh sáng: tia hào quang quay
                {
                    float rays = pow(saturate(sin(a * 8.0 + t * 1.3)), 3.0) * 0.6 + pow(saturate(sin(a * 13.0 - t * 1.9)), 5.0) * 0.5;
                    v = rays * smoothstep(0.48, 0.05, r) + pow(saturate(1.0 - r * 3.5), 2.0) * (0.8 + 0.3 * sin(t * 3.0));
                }
                else if (_Element < 9.5)     // Bóng tối: hố xoáy
                {
                    float2 w = rot(q, -t * 0.7 + 0.7 / (r + 0.12));
                    v = smoothstep(0.4, 0.8, fbm(w * 9.0)) * 1.3 * smoothstep(0.03, 0.22, r);
                }
                else if (_Element < 10.5)    // Vũ trụ: tinh vân + sao
                {
                    v = pow(fbm(rot(q, t * 0.15) * 6.0 + fbm(q * 4.0 - t * 0.1) * 2.0), 3.0) * 2.5;
                    float2 w = rot(q, -t * 0.25) * 14.0;
                    float2 h = hash22(floor(w));
                    v += pow(saturate(1.0 - length(frac(w) - 0.5 - (h - 0.5) * 0.6) * 4.0), 2.0) * saturate(sin(t * 3.0 + h.x * 30.0)) * 2.0;
                }
                else                         // Công nghệ: lưới mạch + quét
                {
                    float2 g = abs(frac(q * 10.0) - 0.5);
                    float grid = smoothstep(0.43, 0.5, max(g.x, g.y));
                    float cell = step(0.8, hash22(floor(q * 10.0) + floor(t * 2.0)).x);
                    float scan = pow(frac(q.y * 1.8 - t * 0.5), 6.0);
                    v = grid * 0.45 + cell * 0.55 + scan * 0.9;
                }
                return v;
            }

            // ---------- 10 kiểu viền chuyển động ----------
            float border (float2 p, float d, float t)
            {
                float a = atan2(p.y, p.x);
                float u = a / 6.2831853 + 0.5;               // 0..1 chạy quanh viền
                float2 ring = float2(cos(a), sin(a));
                float w = _Width;
                float line0 = smoothstep(w, w * 0.3, abs(d));
                float glow = exp(-abs(d) * 38.0);

                if (_Border < 0.5)           // Dòng chảy: các đoạn sáng chạy vòng
                {
                    float s = pow(0.5 + 0.5 * sin(u * 6.2831853 * 6.0 - t * 4.0), 3.0);
                    return line0 * (0.35 + s) + glow * s * 0.7;
                }
                if (_Border < 1.5)           // Sao chổi: 3 đầu sáng đuổi nhau
                {
                    float s = pow(frac(u * 3.0 - t * 0.7), 5.0);
                    return line0 * (0.25 + s * 1.6) + glow * s * 1.1;
                }
                if (_Border < 2.5)           // Liếm lửa: viền bùng ra ngoài
                {
                    float n = fbm(ring * 7.0 + float2(d * 14.0 - t * 2.6, d * 9.0 - t * 1.7));
                    float flame = smoothstep(0.13, -0.01, d - (n - 0.35) * 0.22) * smoothstep(-0.035, 0.0, d);
                    return line0 * 0.8 + flame * smoothstep(0.25, 0.75, n) * 1.6;
                }
                if (_Border < 3.5)           // Gợn sóng: viền uốn lượn
                {
                    float wob = 0.012 * sin(u * 6.2831853 * 12.0 + t * 4.0) + 0.007 * sin(u * 6.2831853 * 7.0 - t * 3.0);
                    float x = abs(d + wob);
                    return smoothstep(w, w * 0.3, x) + exp(-x * 35.0) * 0.45 + smoothstep(w * 0.6, 0.0, abs(d - wob - 0.03)) * 0.5;
                }
                if (_Border < 4.5)           // Vòng đôi: hai viền chạy ngược chiều
                {
                    float s1 = smoothstep(0.1, 0.5, sin(u * 6.2831853 * 8.0 - t * 3.0));
                    float s2 = smoothstep(0.1, 0.5, sin(u * 6.2831853 * 14.0 + t * 3.0));
                    return line0 * (0.3 + s1) + smoothstep(w * 0.7, 0.0, abs(d - 0.038)) * s2 + glow * 0.25;
                }
                if (_Border < 5.5)           // Tia điện: viền giật
                {
                    float j = (fbm(ring * 9.0 + floor(t * 14.0) * 3.7) - 0.47) * 0.09;
                    float j2 = (fbm(ring * 14.0 - floor(t * 11.0) * 2.3) - 0.47) * 0.11;
                    float x = abs(d + j);
                    return smoothstep(w * 0.7, 0.0, x) * 1.4 + exp(-x * 60.0) * 0.6 + smoothstep(w * 0.45, 0.0, abs(d + j2)) * 0.8;
                }
                if (_Border < 6.5)           // Cổ ngữ: ký tự phát sáng quay quanh
                {
                    float s = frac(u + t * 0.06) * 30.0;
                    float2 cell = float2(floor(s * 3.0), floor((d - 0.022) / 0.014));
                    float glyph = step(0.45, hash22(cell).x) * step(0.012, d) * step(d, 0.064) * step(0.18, frac(s)) * step(frac(s), 0.82);
                    float blink = 0.55 + 0.45 * sin(t * 2.0 + floor(s) * 1.7);
                    return line0 + glyph * blink + glow * 0.25;
                }
                if (_Border < 7.5)           // Xung nhịp: sóng lan từ viền ra
                {
                    float k = frac(t * 0.6);
                    float k2 = frac(t * 0.6 + 0.5);
                    float r1 = smoothstep(w, 0.0, abs(d - k * 0.085)) * (1.0 - k);
                    float r2 = smoothstep(w, 0.0, abs(d - k2 * 0.085)) * (1.0 - k2);
                    return line0 * (0.85 + 0.35 * sin(t * 5.0)) + (r1 + r2) * 1.2 + glow * 0.3;
                }
                if (_Border < 8.5)           // Gai tinh thể: gai nhấp nhô
                {
                    float s = u * 36.0 + t * 0.8;
                    float h = hash22(float2(floor(frac(u + t * 0.8 / 36.0) * 36.0), 3.0)).x;
                    float len = (0.025 + 0.055 * h) * (0.7 + 0.3 * sin(t * 3.0 + h * 20.0));
                    float tri = 1.0 - abs(frac(s) - 0.5) * 2.0;
                    float spike = smoothstep(0.004, -0.004, d - len * tri * tri) * step(0.0, d);
                    return line0 + spike * (1.0 - d * 6.0) + glow * 0.3;
                }
                // Linh cầu: các quả cầu bay quanh viền
                float orbs = 0.0;
                for (int i = 0; i < 6; i++)
                {
                    float ang = t * 1.1 + float(i) * 1.0472;
                    float2 dir = float2(cos(ang), sin(ang));
                    float lo = 0.2;
                    float hi = 0.6;
                    for (int k = 0; k < 10; k++)
                    {
                        float mid = (lo + hi) * 0.5;
                        if (shapeSDF(dir * mid, 0.39) > 0.0) hi = mid; else lo = mid;
                    }
                    float dist = length(p - dir * lo);
                    orbs += smoothstep(0.035, 0.008, dist) + exp(-dist * 30.0) * 0.6;
                }
                return line0 * 0.6 + orbs + glow * 0.15;
            }

            float4 tile (float2 uv)
            {
                float2 p = uv - 0.5;
                float t = _Time.y * _Speed;
                float d = shapeSDF(p, 0.39);

                float inside = smoothstep(0.004, -0.004, d);
                float v = 0.0;
                if (inside > 0.0) v = element(p, t);
                float rim = exp(min(d, 0.0) * 14.0);                  // sáng dần về phía viền
                float fillK = inside * _Fill;
                float3 col = _MainColor.rgb * (0.3 + 0.7 * rim) * fillK * 0.8
                           + lerp(_MainColor.rgb, _AccentColor.rgb, saturate(v)) * v * fillK;
                float alpha = fillK * saturate(0.3 + 0.35 * rim + v * 0.4);

                float b = border(p, d, t) * smoothstep(0.5, 0.465, max(abs(p.x), abs(p.y)));
                float3 bc = lerp(_MainColor.rgb, _AccentColor.rgb, saturate(b));
                bc = lerp(bc, float3(1, 1, 1), saturate(b - 1.0) * 0.7);
                col += bc * b * _Glow;
                alpha = saturate(alpha + b * 0.75);
                return float4(col, alpha);
            }
            //END_CORE

            float4 frag (v2f i) : SV_Target
            {
                if (_TopOnly > 0.5) clip(i.up - 0.5);
                return tile(i.uv);
            }
            ENDCG
        }
    }
}
