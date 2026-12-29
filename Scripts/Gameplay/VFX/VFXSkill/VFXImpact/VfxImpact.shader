Shader "GameVfx/Impact"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.7,0.4,1)
        _Primary ("Primary", Color) = (1,0.2,0.1,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Dark ("Dark", Color) = (0.02,0,0.02,1)
        _Intensity ("Intensity", Float) = 3
        _Progress ("Progress", Range(0,1)) = 0
        _Seed ("Seed", Float) = 0
        _Mode ("Mode", Float) = 0
        _ZTest ("ZTest", Float) = 8
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Offset -1, -1
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary, _Dark;
            float _Intensity, _Progress, _Seed, _Mode, _Element, _Spikes, _Sharp;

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

            float hash (float n) { return frac(sin(n * 127.1) * 43758.5453); }
            float4 Out (float3 c, float a) { a = saturate(a); return float4(c * a, a); }

            float4 frag (Varyings i) : SV_Target
            {
                float hot = min(_Intensity, 3.5), pr = _Progress;
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);
                float3 white = _Core.rgb * hot * 0.7;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;

                if (_Mode < 0.5) // sao va chạm, số gai và độ nhọn theo hệ
                {
                    float k = turn * _Spikes;
                    float len = 0.45 + 0.55 * hash(floor(k) + _Seed);
                    float edge = lerp(0.2, len, pow(saturate(1 - abs(frac(k) - 0.5) * 2), _Sharp)) * (1 - pr * 0.3);
                    clip(min(edge - r, r - pr * pr * 0.85));
                    float x = r / edge;
                    float3 col = x < 0.35 ? white * 1.3 : x < 0.55 ? _Glow.rgb * 1.6 : x < 0.8 ? _Primary.rgb * 1.25 : accent;
                    if (edge - r < 0.04) col = _Dark.rgb;
                    return Out(col, 1);
                }
                if (_Mode < 1.5) // nhát cắt
                {
                    float u = i.uv.x;
                    clip(min(saturate(pr * 3.5) - u, u - saturate(pr * 1.6 - 0.6)));
                    float d = sin(u * 3.14159) * (1 - pr * 0.6) - abs(p.y);
                    clip(d);
                    return Out(d > 0.45 ? white * 1.3 : d > 0.2 ? accent : _Dark.rgb, 1);
                }
                if (_Mode < 2.5) // vòng sóng kép
                {
                    float grow = 1 - pow(1 - pr, 3), w = 0.12 * (1 - pr);
                    float d = abs(r - lerp(0.15, 0.92, grow)), d2 = abs(r - lerp(0.05, 0.66, grow));
                    float broken = step(0.25, hash(floor(turn * 28) + _Seed));
                    float a = max(step(d, w), step(d2, w * 0.3) * broken);
                    clip(a - 0.5);
                    return Out(d < w * 0.4 ? white : d < w ? accent : _Glow.rgb * 1.4, 1 - pr * 0.5);
                }
                if (_Mode < 3.5) // chớp phủ lên mục tiêu
                {
                    float rim = pow(1 - saturate(abs(dot(normalize(i.normalWS), normalize(i.viewWS)))), 1.8);
                    float3 col = lerp(white * 1.2, _Primary.rgb * 1.2, smoothstep(0.08, 0.3, pr));
                    col = lerp(col, accent, smoothstep(0.15, 0.6, rim));
                    float blink = pr < 0.4 ? 1 : step(0.5, frac(pr * 7));
                    return Out(col, (1 - smoothstep(0.35, 1, pr)) * (0.55 + rim * 0.45) * blink);
                }
                if (_Mode < 4.5) // hạt nguyên tố: mỗi hệ một hình
                {
                    float x = p.x, y = p.y, d;
                    int e = (int)(_Element + 0.5);
                    if (e == 0) d = 0.9 - length(float2(x, y * (1.5 + x) + sin(x * 7 + _Seed + pr * 20) * 0.18)); // lửa
                    else if (e == 1) d = 0.95 - abs(x) - abs(y) * 2.2;                                      // băng
                    else if (e == 2) d = max(0.5 - length(float2(x - 0.4, y)), min(x + 1, 0.4 - x) * 0.35 - abs(y) + 0.02); // nước
                    else if (e == 3) d = 0.14 * (1 - abs(x)) + 0.02 - abs(y - (abs(frac(x * 1.7 + _Seed) - 0.5) - 0.25) * 1.1); // sét
                    else if (e == 4) d = (1 - x * x) * 0.55 - abs(y - x * x * 0.3) - step(abs(y - x * x * 0.3), 0.05) * 0.2; // lá
                    else if (e == 5) d = 0.2 - abs(r - 0.65) + step(length(p - float2(-0.25, 0.3)), 0.16);   // bong bóng
                    else if (e == 6) d = 0.55 + 0.35 * hash(floor(turn * 7) + _Seed) - r;                     // đá
                    else if (e == 7) d = 1 - (sqrt(abs(x)) + sqrt(abs(y)));                                  // ánh thánh
                    else if (e == 8) d = min(0.9 - r, length(p - float2(-0.35, 0.2)) - 0.72);                 // vuốt bóng tối
                    else d = max(0.55 - max(abs(x), abs(y)), 0.07 - min(abs(x), abs(y)) - r * 0.07);          // vũ trụ
                    clip(d);
                    float3 col = lerp(_Primary.rgb * 1.3, _Glow.rgb * 1.6, saturate(d * 3));
                    if (d > 0.3) col = white;
                    if (d < 0.07) col = e == 3 || e == 5 || e == 7 ? accent : _Dark.rgb;
                    if (e == 1 && y > 0) col = lerp(col, accent, 0.6);
                    return Out(col, 1 - smoothstep(0.7, 1, pr));
                }
                // tia loé hình chữ thập
                float flare = max(0.06 * (1 - abs(p.x)) - abs(p.y), 0.05 * (0.6 - abs(p.y)) - abs(p.x));
                float soft = exp(-r * r * 14) * 0.8;
                float a = max(saturate(flare * 60), soft) * (1 - pr);
                return Out(lerp(accent, white * 1.5, saturate(flare * 30 + soft)), a);

            }
            ENDCG
        }
    }
}
