// Lớp phát sáng cộng thêm lên trang bị phẩm cao. Giữ nguyên material gốc.
Shader "TuTien/Glow"
{
    Properties { [HDR] _EmissionColor ("Emission", Color) = (0,0,0,1) }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend One One
            ZWrite Off
            Offset -1, -1
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _EmissionColor;
            struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 view : TEXCOORD1; };
            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.n = UnityObjectToWorldNormal(v.normal);
                o.view = WorldSpaceViewDir(v.vertex);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float rim = 1 - saturate(dot(normalize(i.n), normalize(i.view)));
                return fixed4(_EmissionColor.rgb * (0.12 + rim * rim), 0);
            }
            ENDCG
        }
    }
}
