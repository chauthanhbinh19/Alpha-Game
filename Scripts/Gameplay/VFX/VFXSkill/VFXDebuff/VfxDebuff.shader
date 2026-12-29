// Shader Built-in cho debuff (luồng đè xuống).
Shader "GameVfx/Debuff"
{
    Properties
    {
        _Core ("Core", Color) = (1,1,1,1)
        _Glow ("Glow", Color) = (1,0.8,0.4,1)
        _Primary ("Primary", Color) = (0.2,1,0.4,1)
        _Secondary ("Accent", Color) = (0,0.8,1,1)
        _Dark ("Dark", Color) = (0.02,0,0.03,1)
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

            float4 _Core, _Glow, _Primary, _Secondary, _Dark;
            float prog, fade, seed, shape, mode;

            #define vec2 float2
            #define vec3 float3
            #define fract frac
            #define mix lerp
            #define t _Time.y
            #define dir -1.0
            #define core (_Core.rgb * 2)
            #define glow (_Glow.rgb * 1.2)
            #define pri _Primary.rgb
            #define acc _Secondary.rgb
            #define drk _Dark.rgb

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
            float4 Out (float3 c, float a) { a = saturate(a * fade); return float4(c * a, a); }

            float4 frag (v2f_img i) : SV_Target
            {
                if (mode < 0.5) // mặt đất
                {
vec2 p=i.uv*2.-1.;float d;if(shape<.5)d=max(abs(p.x),abs(p.y));else if(shape<1.5)d=length(p);else d=max(abs(p.y)/.866,abs(p.x)+abs(p.y)*.57735);
if(d>1.)discard;
float line_=exp(-abs(d-.95)/.018)+.7*exp(-abs(d-.78)/.01);
float wave=pow(fract(d*2.5-t*1.3*dir),4.)*smoothstep(.15,.9,d);
float s=line_+wave*.8+(.2+.3*smoothstep(.45,.75,vnoise(vec3(p*3.,t*.7))))*d;
vec3 c=mix(pri,acc*1.3,smoothstep(.3,.9,line_+wave))+core*max(s-1.,0.)*1.5;
if(dir<0.)c=mix(c,drk,smoothstep(.45,.65,vnoise(vec3(p*4.,-t)))*clamp(1.-line_,0.,1.));
return Out(c,clamp(s*.75,0.,1.));
                }
                if (mode < 1.5) // thành dọc
                {
float x=i.uv.x,y=i.uv.y,fx=fract(x),flow=t*dir;
float src=dir>0.?y:1.-y;
if(src>prog)discard;
float st=vnoise(vec3(x*9.,y*2.5-flow*3.,seed))*.65+vnoise(vec3(x*23.,y*5.-flow*5.,seed))*.35;
float chev=smoothstep(.16,.02,abs(fract((y+dir*abs(fx-.5)*.3)*2.5-flow*1.4)-.5))*step(abs(fx-.5),.3);
float post=exp(-min(fx,1.-fx)/.035);
float s=smoothstep(.52,.8,st)*(1.15-src*.8)+chev*.9*(1.-y*.6)+post*.9+exp(-src/.07)*1.2+(1.-src)*(1.-src)*.25;
vec3 c=mix(pri,glow*1.3,smoothstep(.4,1.,s));c=mix(c,acc*1.4,max(chev,post));c+=core*max(s-1.1,0.)*1.5;
float al=clamp(s*.8,0.,1.);
if(dir<0.){float ink=smoothstep(.58,.66,vnoise(vec3(x*6.,y*2.+t*2.2,3.)))*(1.-post);c=mix(c,drk,ink);al=max(al,ink*.8);}
return Out(c,al*(1.-smoothstep(dir>0.?.6:.85,1.,y)));
                }
                vec2 p = i.uv * 2 - 1;
                if (mode < 2.5) // vệt hạt
                {
                    float m = 1 - abs(p.x) - abs(p.y);
                    clip(m);
                    return Out(mix(acc, core, smoothstep(0.3, 0.8, m)), m * 3);
                }
                // mũi tên lớn chỉ lên / xuống
                float a = abs(p.y * dir - (0.35 - abs(p.x) * 0.8));
                clip(min(0.3 - a, 0.85 - abs(p.x)));
                return Out(a < 0.12 ? core : a < 0.22 ? acc * 1.4 : drk, 1);
            }
            ENDCG
        }
    }
}
