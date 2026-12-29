// Shader Built-in cho mũi tên năng lượng.
Shader "GameVfx/Arrow"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.7,0.4,1)
        _Primary ("Primary", Color) = (1,0.3,0,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Smoke ("Smoke", Color) = (0.2,0.05,0.1,1)
        _Dark ("Dark", Color) = (0.02,0,0.02,1)
        _Intensity ("Intensity", Float) = 3
        _Progress ("Progress", Range(0,1)) = 0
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
            float _Intensity, _Progress, _Fade, _Seed, _Mode;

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

            float4 Out (float3 c, float a) { a = saturate(a * _Fade); return float4(c * a, a); }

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
                float u = i.uv.x, across = abs(i.uv.y * 2 - 1);
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);

                if (_Mode < 0.5) // đuôi chính: tối ở cuối, trắng nóng ở đầu
                {
                    float n = vnoise(float2(u * 9 - t * 16, i.uv.y * 5 + _Seed));
                    float body = u * 1.3 - across * 0.8 + (n - 0.5) * 0.9;
                    clip(body - 0.06);
                    float3 col = Ramp(u * 0.75 + (1 - across) * 0.35 + (n - 0.5) * 0.6);
                    if (across > 0.55 + n * 0.2) col = accent;
                    return Out(col, saturate(body * 3));
                }
                if (_Mode < 1.5) // vệt đen xé hai bên
                {
                    float n = vnoise(float2(u * 14 - t * 11, i.uv.y * 4 + _Seed));
                    clip(n - 0.62 + u * 0.12 - across * 0.15);
                    return Out(_Dark.rgb, 0.92);
                }
                if (_Mode < 2.5) // sợi xoắn
                {
                    float dash = vnoise(float2(u * 12 - t * 14, _Seed));
                    float shape = (1 - across) * smoothstep(0.3, 0.6, dash) * smoothstep(0, 0.4, u);
                    clip(shape - 0.05);
                    return Out(lerp(accent, _Core.rgb * 2, smoothstep(0.45, 0.85, shape)), saturate(shape * 3));
                }
                if (_Mode < 3.5) // thân mũi tên: lõi sáng, viền tương phản
                {
                    float facing = abs(dot(normalize(i.normalWS), normalize(i.viewWS)));
                    float3 col = lerp(_Glow.rgb * 1.4, _Core.rgb * 2.2, smoothstep(0.4, 0.8, facing));
                    if (facing < 0.38) col = accent * 1.2;
                    return Out(col, 1);
                }
                if (_Mode < 4.5) // vòng xung kích
                {
                    float n = vnoise(float2(u * 24, _Seed + t * 5));
                    float shape = (1 - across) * (0.6 + n);
                    clip(shape - 0.2 - _Progress * 0.6);
                    float3 col = shape > 0.85 ? _Core.rgb * 2 : shape > 0.45 ? accent : _Dark.rgb;
                    return Out(col, 1);
                }
                if (_Mode < 5.5) // đất nứt: khe gãy góc, có nhánh, vỡ mảng ở tâm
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
                // gai nổ: uv.y = 0 ở gốc, 1 ở mũi
                float3 spike = Ramp(1 - i.uv.y * 0.55 - _Progress * 0.4);
                if (i.uv.y > 0.65) spike = accent;
                if (i.uv.x > 0.5) spike = lerp(spike, _Dark.rgb, 0.8); // nửa mặt tối để có khối
                return Out(spike, 1);
            }
            ENDCG
        }
    }
}
