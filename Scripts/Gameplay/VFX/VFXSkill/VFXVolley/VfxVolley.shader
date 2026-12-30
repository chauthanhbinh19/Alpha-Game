// Shader Built-in cho VfxVolley: tia đạn, lửa nòng, va chạm, vệt loé, vệt đất, quầng người bắn.
Shader "GameVfx/Volley"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (0.6,0.8,1,1)
        _Primary ("Primary", Color) = (0.1,0.4,1,1)
        _Secondary ("Accent", Color) = (1,0.9,0.2,1)
        _Progress ("Progress", Range(0,1)) = 0
        _Alt ("Alt", Float) = 0
        _Mode ("Mode", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary;
            float _Progress, _Alt, _Mode;

            float hash (float n) { return frac(sin(n * 127.1) * 43758.5453); }
            float line_ (float d, float w) { return exp(-abs(d) / w); }

            float4 frag (v2f_img i) : SV_Target
            {
                float t = _Time.y, pr = _Progress, u = i.uv.x;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;
                float3 main = lerp(_Primary.rgb, _Secondary.rgb, _Alt);
                float3 soft = lerp(_Glow.rgb, _Secondary.rgb, _Alt);
                float3 white = lerp(_Core.rgb, float3(1,1,1), 0.5);
                float3 col = float3(0,0,0);
                float a = 0;
                if (_Mode < 0.5) // tia đạn: thân thuôn, đầu nhọn, hai cánh sáng vuốt về sau
                {
                    float y = abs(p.y);
                    float w = u < 0.8 ? pow(u / 0.8, 2.2) * 0.34 : (1 - u) / 0.2 * 0.34;
                    float body = smoothstep(w, w * 0.35, y);
                    float core = smoothstep(w * 0.5, 0, y) * smoothstep(0.25, 0.7, u);
                    float wing = line_(y - (0.84 - u) * 2.4, 0.035) * smoothstep(0.52, 0.66, u) * step(u, 0.84);
                    float halo = line_(y, 0.2) * u * u * (1 - smoothstep(0.88, 1, u));
                    float streak = line_(y, 0.018) * u;
                    col = main * (halo * 0.9 + body * 1.1) + soft * (wing * 1.4 + body * 0.5) + white * (core * 1.8 + streak);
                    a = body * 0.7 + wing * 0.5 + halo * 0.25;
                }
                else if (_Mode < 1.5) // lửa đầu nòng
                {
                    float fan = line_(p.y, 0.05 + 0.3 * (1 - u) * (1 - u)) * (1 - u);
                    float spike = line_(abs(p.y) - u * 0.8, 0.04) * (1 - u);
                    float ball = exp(-dot(p - float2(-0.7, 0), p - float2(-0.7, 0)) * 9);
                    float s = (fan + spike * 0.8 + ball) * (1 - pr);
                    col = lerp(main, white, saturate(s - 0.4)) * s * 1.6;
                    a = s * 0.5;
                }
                else if (_Mode < 2.5) // va chạm
                {
                    float k = turn * 14;
                    float ray = line_(frac(k) - 0.5, 0.08) * step(0.35, hash(floor(k))) * line_(r - (0.25 + pr * 0.6), 0.16);
                    float ring = line_(r - (0.15 + pr * 0.75), 0.035);
                    float ball = exp(-r * r * (14 + pr * 40));
                    float s = (ray * 1.6 + ring * 0.7 + ball * 1.8) * (1 - pr) * smoothstep(1, 0.85, r);
                    col = lerp(main, white, saturate(s - 0.5)) * s * 1.5;
                    a = s * 0.55;
                }
                else if (_Mode < 3.5) // vệt loé ngang ống kính
                {
                    float s = line_(p.y, 0.09) * pow(saturate(1 - abs(p.x)), 2) * (1 - pr);
                    col = soft * s * 1.3;
                    a = s * 0.2;
                }
                else if (_Mode < 4.5) // ánh đạn hắt xuống đất
                {
                    float s = line_(p.y, 0.3) * smoothstep(1, 0.6, abs(p.x)) * pr;
                    col = main * s * 0.55;
                    a = s * 0.15;
                }
                else // quầng dưới chân người bắn
                {
                    float dash = step(0.4, frac(turn * 18 - t * 2));
                    float s = (line_(r - 0.85, 0.02) + line_(r - 0.62, 0.012) * dash + exp(-r * r * 4) * 0.5) * pr * step(r, 1);
                    col = lerp(main, white, saturate(s - 0.8)) * s;
                    a = s * 0.4;
                }
                return float4(col, saturate(a));
            }
            ENDCG
        }
    }
}
