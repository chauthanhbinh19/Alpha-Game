// Shader Built-in cho đạn: vệt đạn, lửa đầu nòng, sao va chạm, vết đạn, vòng sóng.
Shader "GameVfx/Bullet"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.8,0.4,1)
        _Primary ("Primary", Color) = (1,0.4,0,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.08,0.05,1)
        _Dark ("Dark", Color) = (0.02,0,0.01,1)
        _Intensity ("Intensity", Float) = 3
        _Progress ("Progress", Range(0,1)) = 0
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
            float _Intensity, _Progress, _Seed, _Mode;

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(i.positionOS);
                o.uv = i.uv;
                return o;
            }

            float hash (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vnoise (float2 x)
            {
                float2 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x),
                            lerp(hash(i + float2(0,1)), hash(i + float2(1,1)), f.x), f.y);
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

            float4 Out (float3 c, float a) { a = saturate(a); return float4(c * a, a); }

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
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);
                float2 p = i.uv * 2 - 1;
                float r = length(p), ang = atan2(p.y, p.x) / 6.2831853 + 0.5;

                if (_Mode < 0.5) // vệt đạn: uv.x đuôi -> đầu
                {
                    float u = i.uv.x, across = abs(p.y);
                    float shape = smoothstep(0, 1, u) * 1.4 - across;
                    clip(shape - 0.05);
                    float3 col = Ramp(u * 0.7 + (1 - across) * 0.4);
                    if (across > 0.6) col = accent;
                    return Out(col, shape * 3);
                }
                if (_Mode < 1.5) // lửa đầu nòng: uv.y từ nòng ra, uv.x ngang
                {
                    float y = i.uv.y, x = abs(i.uv.x * 2 - 1);
                    float n = vnoise(float2(i.uv.x * 7 + _Seed, y * 3 - _Progress * 4));
                    float width = sin(saturate(y * 0.85 + 0.1) * 3.14159) * (0.55 + n * 0.6);
                    float shape = width - x - _Progress * 0.6;
                    clip(shape);
                    float3 col = Ramp(1.05 - y * 0.55 - x * 0.35 - _Progress * 0.3);
                    if (shape < 0.1) col = accent;
                    return Out(col, 0.95);
                }
                if (_Mode < 2.5) // sao va chạm: tia nhọn dài ngắn khác nhau
                {
                    float k = ang * 9;
                    float len = 0.45 + 0.55 * hash(float2(floor(k), _Seed));
                    float spike = pow(1 - abs(frac(k) - 0.5) * 2, 3);
                    float edge = lerp(0.22, len, spike) * (1 - _Progress * 0.4);
                    float hole = _Progress * 0.75; // rỗng dần từ giữa
                    clip(min(edge - r, r - hole));
                    float3 col = Ramp(1.1 - r - _Progress * 0.45);
                    if (edge - r < 0.07) col = accent;
                    else if (edge - r < 0.13) col = _Dark.rgb;
                    return Out(col, 1);
                }
                if (_Mode < 3.5) // đất nứt: khe gãy góc, có nhánh, vỡ mảng ở tâm
                {
                    float2 p = i.uv * 2 - 1;
                    float r = length(p);
                    float2 k = Fracture(p, saturate(_Progress * 6), _Seed);
                    k.x = max(k.x, step(r, 0.2)); // lỗ đạn
                    float heat = (1 - smoothstep(0.35, 1, _Progress)) * (1 - r * 0.7);
                    float scorch = smoothstep(0.7, 0.2, r) * 0.6;
                    float alpha = max(max(k.x, k.y * 0.85), scorch) * (1 - smoothstep(0.65, 1, _Progress));
                    clip(alpha - 0.01);
                    return Out(lerp(_Dark.rgb, Ramp(0.2 + heat * 0.85), k.x), alpha);
                }
                // vòng sóng
                float w = 0.16 * (1 - _Progress);
                float d = abs(r - lerp(0.2, 0.88, _Progress));
                clip(w - d + 0.001);
                float3 col = d < w * 0.35 ? _Core.rgb * 2 : d < w * 0.7 ? accent : _Dark.rgb;
                return Out(col, 1 - _Progress * 0.5);
            }
            ENDCG
        }
    }
}
