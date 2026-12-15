Shader "Ruby's Game Studio/Kawaii Sprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _PaletteRed ("Red", Vector) = (1,0,0,0)
        [HideInInspector] _PaletteGreen ("Green", Vector) = (0,1,0,0)
        [HideInInspector] _PaletteBlue ("Blue", Vector) = (0,0,1,0)
        [HideInInspector] _PaletteLevels ("Levels and Grayscale", Vector) = (0,0.5,1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
            float4 _PaletteRed;
            float4 _PaletteGreen;
            float4 _PaletteBlue;
            float4 _PaletteLevels;
            CBUFFER_END

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();
                output.positionCS = TransformObjectToHClip(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy));
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float3 rgb = source.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                rgb = LinearToSRGB(rgb);
                #endif
                rgb = saturate(float3(dot(_PaletteRed.xyz, rgb), dot(_PaletteGreen.xyz, rgb), dot(_PaletteBlue.xyz, rgb)));
                rgb = lerp(rgb, dot(rgb, float3(.213, .715, .072)), _PaletteLevels.w);
                float3 low = lerp(_PaletteLevels.x, _PaletteLevels.y, saturate(rgb * 2));
                float3 high = lerp(_PaletteLevels.y, _PaletteLevels.z, saturate((rgb - .5) * 2));
                rgb = lerp(low, high, step(.5, rgb));
                #ifndef UNITY_COLORSPACE_GAMMA
                rgb = SRGBToLinear(rgb);
                #endif
                return half4(rgb, source.a) * input.color;
            }
            ENDHLSL
        }
    }
}
