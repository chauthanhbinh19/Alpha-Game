// Shader Built-in cho vụ nổ vòm. Toàn bộ noise tính bằng code, không cần texture.
Shader "GameVfx/Dome"
{
    Properties
    {
        _Core ("Core", Color) = (1,0.9,0.7,1)
        _Primary ("Primary", Color) = (1,0.2,0,1)
        _Secondary ("Secondary", Color) = (1,0.6,0,1)
        _Smoke ("Smoke", Color) = (0.1,0.03,0.02,1)
        _Glow ("Glow", Color) = (1,0.6,0.3,1)
        _Dark ("Dark", Color) = (0.02,0,0.02,1)
        _Intensity ("Intensity", Float) = 3
        _Progress ("Progress", Range(0,1)) = 0
        _Fade ("Fade", Range(0,1)) = 1
        _Bands ("Bands", Float) = 0
        _Seed ("Seed", Float) = 0
        _Mode ("Mode", Float) = 0
        _ZWrite ("ZWrite", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha   // vừa che được (khói tối) vừa phát sáng được
            ZWrite [_ZWrite]
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Core, _Primary, _Secondary, _Smoke, _Glow, _Dark;
            float _Intensity, _Progress, _Fade, _Bands, _Seed, _Mode;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0;
                float3 local : TEXCOORD1; float3 normalWS : TEXCOORD2; float3 viewWS : TEXCOORD3;
            };

            Varyings vert (Attributes i)
            {
                Varyings o;
                float3 world = mul(unity_ObjectToWorld, i.positionOS).xyz;
                o.positionCS = UnityObjectToClipPos(i.positionOS);
                o.uv = i.uv;
                o.local = i.positionOS.xyz;
                o.normalWS = UnityObjectToWorldNormal(i.normalOS);
                o.viewWS = _WorldSpaceCameraPos - world;
                return o;
            }

            float hash (float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float noise (float3 x)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1,0,0)), f.x),
                                 lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x),
                                 lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y), f.z);
            }
            float fbm (float3 p) { return (noise(p) * 0.57 + noise(p * 2.1) * 0.29 + noise(p * 4.3) * 0.14); }

            float4 Out (float3 color, float alpha) { alpha *= _Fade; return float4(color * alpha, alpha); }

            // Dải màu theo "nhiệt" x: 0 = gần đen ... 1 = trắng nóng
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
            float Contrast (float v) { return (v - 0.5) * 2.4 + 0.5; }

float h1(float n){return frac(sin(n*127.1)*43758.5453);}
float jag(float x,float s){float k=x*7.,i=floor(k);return lerp(h1(i+s),h1(i+1.+s),k-i)-.5;}
float2 Fracture(float2 p,float reach,float sd){float core=0.,lip=0.;
for(int i=0;i<8;i++){float s=sd*7.+float(i)*13.,an=(float(i)+h1(s)*.7)*.7854;
float2 q=float2(dot(p,float2(cos(an),sin(an))),dot(p,float2(-sin(an),cos(an))));
float len=max(.001,(.6+.38*h1(s+1.))*reach),d=abs(q.y-jag(q.x,s)*.15*smoothstep(0.,.2,q.x));
float w=.03*max(0.,1.-q.x/len)*step(0.,q.x);
float bx=.25+.3*h1(s+2.),sa=h1(s+3.)>.5?.643:-.643,bl=max(.001,.32*reach);
float2 b=q-float2(bx,jag(bx,s)*.15),bq=float2(dot(b,float2(.766,sa)),dot(b,float2(-sa,.766)));
float bd=abs(bq.y-jag(bq.x,s+5.)*.09*smoothstep(0.,.1,bq.x));
float bw=.017*max(0.,1.-bq.x/bl)*step(0.,bq.x)*step(bx,len);
core=max(core,max(step(d,w-.0001),step(bd,bw-.0001)));
lip=max(lip,max(step(d,w*2.4-.0001),step(bd,bw*2.4-.0001)));}
float2 g=p*5.5+sd,c=floor(g);float f1=8.,f2=8.;
for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++){float2 n=c+float2(float(x),float(y));
float e=length(n+float2(h1(dot(n,float2(1.,57.))),h1(dot(n,float2(113.,7.))))-g);
if(e<f1){f2=f1;f1=e;}else if(e<f2)f2=e;}
float r=length(p),in_=step(r,.45*reach),t=.11*max(0.,1.-r/.45);
core=max(core,in_*step(f2-f1,t));lip=max(lip,in_*step(f2-f1,t*2.2));
return float2(core,lip);}

            float4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float3 n = normalize(i.local + 1e-5);
                float rim = pow(saturate(1 - abs(dot(normalize(i.normalWS), normalize(i.viewWS)))), 2.2);
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);

                if (_Mode < 0.5) // vỏ vòm
                {
                    float warp = noise(n * 2.5 + t);
                    float a = fbm(n * 3.2 + warp * 0.8 + float3(0, -t * 1.6, 0) + _Seed);
                    float cut = lerp(0.12, 0.85, _Progress);
                    clip(a - cut);
                    float b = fbm(n * 4.5 - float3(0, t * 2.2, 0) + _Seed * 3.1);
                    // nguội dần theo thời gian, chân vòm nóng hơn đỉnh
                    float heat = Contrast(b) + lerp(0.22, -0.3, _Progress) + (0.35 - n.y) * 0.35;
                    float3 col = Ramp(heat);
                    if (_Bands > 0 && frac(n.y * _Bands + warp * 0.5 - t * 0.7) > 0.76)
                        col = Ramp(heat - 0.3);
                    // vệt đen sắc nét xé ngang bề mặt
                    float ink = fbm(n * float3(5, 9, 5) + warp * 2 - float3(0, t * 2.5, 0));
                    col = lerp(col, _Dark.rgb, smoothstep(0.39, 0.36, ink));
                    col = lerp(col, accent, saturate(rim * 1.5));
                    float edge = a - cut;
                    if (edge < 0.035) col = accent * 1.4;          // mép rách màu tương phản
                    else if (edge < 0.08) col = _Dark.rgb;         // viền đen lót phía trong
                    if (n.y < 0.05 + warp * 0.09) col = Ramp(1 - _Progress * 0.5);
                    return Out(col, 0.95);
                }
                if (_Mode < 1.5) // lõi xoáy
                {
                    float s = fbm(n * 3 + float3(sin(n.y * 5 + t * 6), -t * 3, cos(n.y * 5 + t * 6)) * 0.6);
                    float3 col = Ramp(Contrast(s) + 0.3 - _Progress * 0.45);
                    col = lerp(col, accent, saturate(rim * 1.6));
                    return Out(col, 1);
                }
                if (_Mode < 2.5) // đất nứt: khe gãy góc, có nhánh, vỡ mảng ở tâm
                {
                    float2 p = i.uv * 2 - 1;
                    float r = length(p);
                    float2 k = Fracture(p, saturate(_Progress * 6), _Seed);
                    float heat = (1 - smoothstep(0.35, 1, _Progress)) * (1 - r * 0.7);
                    float scorch = smoothstep(0.7, 0.2, r) * 0.6;
                    float alpha = max(max(k.x, k.y * 0.85), scorch);
                    clip(alpha - 0.01);
                    return Out(lerp(_Dark.rgb, Ramp(0.2 + heat * 0.85), k.x), alpha);
                }
                if (_Mode < 3.5) // vòng cung
                {
                    float ang = i.uv.x * 6.2831853;
                    float m = noise(float3(cos(ang) * 2.5, sin(ang) * 2.5, _Seed + t * 2));
                    float shape = smoothstep(0.45, 0.7, m) * (1 - abs(i.uv.y * 2 - 1));
                    clip(shape - 0.05);
                    float3 col = lerp(accent, _Core.rgb * 2, smoothstep(0.45, 0.85, shape));
                    if (shape < 0.18) col = _Dark.rgb;             // viền đen quanh vệt sáng
                    return Out(col, saturate(shape * 3));
                }
                if (_Mode < 4.5) // tia điện: lõi sáng, ngoài màu tương phản
                    return Out(lerp(_Core.rgb * 2.2, accent * 1.3, smoothstep(0.1, 0.7, abs(i.uv.y * 2 - 1))), 1);

                // đá
                float g = noise(i.local * 4 + _Seed);
                float light = saturate(dot(normalize(i.normalWS), float3(0.3, 0.8, -0.4)));
                float3 rock = lerp(_Dark.rgb, _Smoke.rgb * 1.6, light);
                if (g > 0.66) rock = Ramp(0.95 - _Progress * 0.6);
                return Out(rock, 1);
            }
            ENDCG
        }
    }
}
