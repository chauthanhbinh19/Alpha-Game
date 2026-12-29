Shader "Hidden/GameVfx/Glow"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Bloom; float4 _MainTex_TexelSize; float _Threshold, _Strength;
    float3 Box (float2 uv, float d)
    {
        float4 o = _MainTex_TexelSize.xyxy * float4(-d, -d, d, d);
        return (tex2D(_MainTex, uv + o.xy).rgb + tex2D(_MainTex, uv + o.zy).rgb
              + tex2D(_MainTex, uv + o.xw).rgb + tex2D(_MainTex, uv + o.zw).rgb) * 0.25;
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM  // 0: lọc vùng sáng
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag (v2f_img i) : SV_Target
            {
                float3 c = Box(i.uv, 1);
                float b = max(c.r, max(c.g, c.b));
                return float4(c * max(0, b - _Threshold) / max(b, 1e-4), 1);
            }
        ENDCG }
        Pass { CGPROGRAM  // 1: thu nhỏ
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag (v2f_img i) : SV_Target { return float4(Box(i.uv, 1), 1); }
        ENDCG }
        Pass { Blend One One
            CGPROGRAM     // 2: phóng to và cộng dồn
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag (v2f_img i) : SV_Target { return float4(Box(i.uv, 0.5), 1); }
        ENDCG }
        Pass { CGPROGRAM  // 3: ghép vào ảnh gốc
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag (v2f_img i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv);
                c.rgb += tex2D(_Bloom, i.uv).rgb * _Strength;
                return c;
            }
        ENDCG }
    }
}
