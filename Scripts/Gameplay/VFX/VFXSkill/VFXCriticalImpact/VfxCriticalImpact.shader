Shader "GameVfx/CriticalImpact"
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
                float hot = min(_Intensity, 3.5), pr = _Progress;
                float3 accent = _Secondary.rgb * (0.8 + _Intensity * 0.2);
                float3 white = _Core.rgb * hot * 0.7;
                float2 p = i.uv * 2 - 1;
                float r = length(p), turn = atan2(p.y, p.x) / 6.2831853 + 0.5;

                if (_Mode < 0.5) // nổ gai hai tầng xoay ngược
                {
                    float k1 = frac(turn + pr * 0.08) * 13, k2 = frac(turn - pr * 0.12) * 23;
                    float e1 = lerp(0.3, 0.6 + 0.4 * hash(floor(k1) + _Seed), pow(saturate(1 - abs(frac(k1) - 0.5) * 2), 3));
                    float e2 = lerp(0.22, 0.4 + 0.35 * hash(floor(k2) + 5), pow(saturate(1 - abs(frac(k2) - 0.5) * 2), 2));
                    float hole = pr * pr * 0.9;
                    clip(min(max(e1, e2) - r, r - hole));
                    float3 col = r < e2 ? (r < e2 * 0.6 ? white * 1.5 : _Glow.rgb * 1.7) : _Primary.rgb * 1.3;
                    if (abs(r - e2) < 0.025 || e1 - r < 0.04 && r > e2) col = _Dark.rgb;
                    if (r - hole < 0.05 && pr > 0.2) col = accent;
                    return Out(col, 1);
                }
                if (_Mode < 1.5) // cột sáng dựng đứng
                {
                    float w = (1 - pr) * (0.55 + 0.1 * sin(i.uv.y * 30 - pr * 40));
                    float x = abs(p.x);
                    float a = smoothstep(w, w * 0.6, x) * (1 - smoothstep(0.5, 1, i.uv.y));
                    float3 col = x < w * 0.25 ? white * 1.5 : x < w * 0.55 ? _Glow.rgb * 1.5 : accent;
                    return Out(col, a);
                }
                if (_Mode < 2.5) // sóng xung kích rách
                {
                    float grow = 1 - pow(1 - pr, 4);
                    float wob = (hash(floor(turn * 60) + _Seed) - 0.5) * 0.1;
                    float d = (lerp(0.1, 0.9, grow) + wob) - r;
                    float w = 0.22 * (1 - pr);
                    clip(min(d, w - d));
                    float x = d / w;
                    return Out(x < 0.2 ? white : x < 0.55 ? accent : x < 0.75 ? _Primary.rgb : _Dark.rgb, 1 - pr * 0.4);
                }
                if (_Mode < 3.5) // vết chém chữ X khổng lồ
                {
                    float2 q = float2(p.x + p.y, p.x - p.y) * 0.7071;
                    float open = saturate(pr * 6), thin = 1 - smoothstep(0.25, 1, pr);
                    float d1 = 0.09 * thin * (1 - abs(q.x) / max(open, 0.001)) - abs(q.y);
                    float d2 = 0.09 * thin * (1 - abs(q.y) / max(saturate(pr * 6 - 0.5), 0.001)) - abs(q.x);
                    float d = max(d1, d2);
                    clip(d + 0.025 * thin);
                    float3 col = d > 0.035 ? white * 1.8 : d > 0 ? accent * 1.3 : _Dark.rgb;
                    return Out(col, 1);
                }
                if (_Mode < 4.5) // đất vỡ
                {
                    float2 k = Fracture(p, saturate(pr * 5), _Seed);
                    float heat = (1 - smoothstep(0.3, 1, pr)) * (1 - r * 0.6);
                    float alpha = max(max(k.x, k.y * 0.85), smoothstep(0.65, 0.15, r) * 0.65) * (1 - smoothstep(0.75, 1, pr));
                    clip(alpha - 0.01);
                    float3 lava = lerp(_Primary.rgb, white, smoothstep(0.5, 0.9, heat)) * (0.3 + heat * 1.3);
                    return Out(lerp(_Dark.rgb, lava, k.x), alpha);
                }
                // tia toả / tia hội tụ (Seed âm)
                float k = turn * 40;
                float id = floor(k), move = _Seed < 0 ? 1 - pr : pr;
                float inner = 0.15 + move * 0.75 + hash(id) * 0.15;
                float thick = step(abs(frac(k) - 0.5), 0.18 * saturate((r - inner) * 3)) * step(0.45, hash(id + 9));
                clip(thick * step(inner, r) * step(r, 1) - 0.5);
                return Out(hash(id + 3) > 0.5 ? white : accent, _Seed < 0 ? pr : 1 - pr);

            }
            ENDCG
        }
    }
}
