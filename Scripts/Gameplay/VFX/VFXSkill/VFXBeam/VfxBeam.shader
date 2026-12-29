// Shader Built-in cho tia laser từ trời. Noise tính bằng code.
Shader "GameVfx/Beam"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.6,0.8,1)
        _Primary ("Primary", Color) = (1,0.1,0.6,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.05,0.2,1)
        _Dark ("Dark", Color) = (0.02,0,0.03,1)
        _Intensity ("Intensity", Float) = 3
        _Progress ("Progress", Range(0,1)) = 0
        _Reveal ("Reveal", Range(0,1)) = 1
        _Fade ("Fade", Range(0,1)) = 1
        _Seed ("Seed", Float) = 0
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
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Glow, _Primary, _Secondary, _Smoke, _Dark;
            float _Intensity, _Progress, _Reveal, _Fade, _Seed, _Mode;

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

            float hash (float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float vnoise (float3 x)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1,0,0)), f.x),
                                 lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x),
                                 lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y), f.z);
            }

            float3 Ramp (float x)
            {
                float hot = min(_Intensity, 3.5);
                float3 c = _Dark.rgb;
                c = lerp(c, _Smoke.rgb, smoothstep(0.12, 0.24, x));
                c = lerp(c, _Primary.rgb * 1.15, smoothstep(0.32, 0.46, x));
                c = lerp(c, _Glow.rgb * (0.6 + hot * 0.25), smoothstep(0.62, 0.72, x));
                c = lerp(c, _Core.rgb * hot * 0.7, smoothstep(0.82, 0.92, x));
                return c;
            }

            float4 Out (float3 c, float a) { a = saturate(a * _Fade); return float4(c * a, a); }

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float ang = i.uv.x * 6.2831853, h = i.uv.y;
                float2 ring = float2(cos(ang), sin(ang));
                float facing = saturate(abs(dot(normalize(i.normalWS), normalize(i.viewWS))));
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);
                float top = 1 - smoothstep(0.65, 1, h); // mờ dần lên trời

                if (_Mode < 0.5) // thân tia: plasma chảy xuống
                {
                    clip(h - (1 - _Reveal));
                    float n = vnoise(float3(ring * 2.2, h * 14 + t * 14 + _Seed)) * 0.65
                            + vnoise(float3(ring * 5, h * 34 + t * 23)) * 0.35;
                    float heat = (n - 0.5) * 2.6 + 0.55 + (1 - h) * 0.15 - _Progress * 0.25;
                    float3 col = Ramp(heat);
                    col = lerp(col, accent, smoothstep(0.55, 0.12, facing)); // viền tương phản
                    return Out(col, 0.92 * top);
                }
                if (_Mode < 1.5) // lõi trắng nóng
                {
                    clip(h - (1 - _Reveal));
                    float flick = 0.85 + 0.3 * vnoise(float3(t * 30, h * 20, 0));
                    float3 col = lerp(_Glow.rgb * 1.5, _Core.rgb * 2.4, smoothstep(0.4, 0.9, facing)) * flick;
                    return Out(col, smoothstep(0.05, 0.5, facing) * top);
                }
                if (_Mode < 2.5) // vỏ tối: vệt đen xoắn + sợi accent
                {
                    clip(h - (1 - _Reveal));
                    float twist = ang + h * 9 - t * 7;
                    float n = vnoise(float3(cos(twist) * 2.5, sin(twist) * 2.5, h * 8 + t * 9 + _Seed));
                    float ink = smoothstep(0.66, 0.74, n);
                    float thread = smoothstep(0.035, 0.0, abs(n - 0.34));
                    float3 col = lerp(accent * 1.4, _Dark.rgb, ink);
                    return Out(col, max(ink * 0.45, thread) * top);
                }
                if (_Mode < 3.5) // dải xoắn ốc (uv.x dọc dải, uv.y ngang dải)
                {
                    clip(i.uv.x - (1 - _Reveal));
                    float across = abs(i.uv.y * 2 - 1);
                    float dash = vnoise(float3(i.uv.x * 16 + t * 11, _Seed, 0));
                    float shape = (1 - across) * smoothstep(0.35, 0.6, dash);
                    clip(shape - 0.04);
                    float3 col = lerp(accent, _Core.rgb * 2, smoothstep(0.4, 0.8, shape));
                    if (shape < 0.16) col = _Dark.rgb;
                    return Out(col, saturate(shape * 3.5) * (1 - smoothstep(0.7, 1, i.uv.x)));
                }
                if (_Mode < 4.5) // trận pháp phát sáng nhiều tầng
                {
float2 p=i.uv*2.-1.;float r=length(p),a=atan2(p.y,p.x)/6.28318+.5;
float s=exp(-abs(r-.93)/.012)+.7*exp(-abs(r-.73)/.008)+.7*exp(-abs(r-.42)/.008);
s+=step(.6,frac(a*72.+t*1.5))*step(abs(r-.975),.018);
float cell=(a+t*.05)*22.,id=floor(cell);float2 g=float2((frac(cell)-.5)*1.5,(r-.83)*9.);
float d=min(abs(g.x-(hash(float3(id,1,0))-.5)*.6)+step(.7,abs(g.y)),abs(g.y-(hash(float3(id,2,0))-.5))+step(.45,abs(g.x)));
d=min(d,abs(g.x+g.y*(hash(float3(id,3,0))-.5)*1.6)+step(.6,abs(g.y)));
s+=exp(-d/.07)*step(abs(r-.83),.085);
for(int k=0;k<2;k++){float m=-9.;for(int j=0;j<3;j++){float q=t*.4+float(k)*1.0472+float(j)*2.0944;m=max(m,dot(p,float2(cos(q),sin(q))));}s+=.8*exp(-abs(m-.34)/.008);}
float w=a*6.28318+r*7.-t*3.;float n=vnoise(float3(cos(w)*3.,sin(w)*3.,r*5.-t*2.));
s+=smoothstep(.5,.85,n)*smoothstep(.75,.15,r)*.8;
s+=.8*exp(-abs(r-frac(t*1.2))/.025)*(1.-frac(t*1.2));
s+=smoothstep(.6,.9,vnoise(float3(cos(a*6.28318)*14.,sin(a*6.28318)*14.,t*2.)))*smoothstep(1.,.5,r)*.5;
s=(s+exp(-r*r*4.)*.6)*smoothstep(1.,.96,r);
float3 c=lerp(accent,_Glow.rgb*1.4,smoothstep(.2,.7,n))*s+_Core.rgb*max(s-1.,0.)*1.5;
float scorch=smoothstep(.85,.25,r)*.55*step(.001,_Progress);
float k0=step(r,_Reveal)*_Fade;
return float4(c*k0,saturate(s*.55+scorch)*k0);
                }
                if (_Mode < 5.5) // vòng xung kích
                {
                    float n = vnoise(float3(ring * 5, _Seed + t * 4));
                    float shape = 1 - abs(h * 2 - 1);
                    clip(shape * (0.5 + n) - 0.15);
                    float3 col = shape > 0.6 ? _Core.rgb * 2 : shape > 0.3 ? accent : _Dark.rgb;
                    return Out(col, saturate(shape * 2.5));
                }
                if (_Mode < 6.5) // tia điện
                    return Out(lerp(_Core.rgb * 2.2, accent * 1.3, smoothstep(0.1, 0.7, abs(h * 2 - 1))), 1);

                // vương miện lửa bắn ra ở chân tia
                float n = vnoise(float3(ring * 4, h * 3 - t * 6 + _Seed));
                float body = n - h * 0.75 - _Progress * 0.25;
                clip(body - 0.04);
                float3 col = Ramp(0.95 - h * 0.6 + (n - 0.5));
                if (body < 0.09) col = accent * 1.3;
                return Out(col, 0.95);
            }
            ENDCG
        }
    }
}
