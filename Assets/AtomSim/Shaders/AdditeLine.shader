// Chiziqlar uchun shader 
Shader "AtomSim/AdditiveLine" {
    Properties{
        _Intensity ("Intensity", float) = 1
    }

    SubShader {
        Tags {"RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass {
            Name "AdditiveLine"
            Tags {"LightMode" = "UniversalForward"}

            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert 
            #pragma fragment Frag 
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Intensity;
            CBUFFER_END

            struct Attributes {
                float4 positionOS: POSITION;
                float4 color : COLOR;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float4 color: COLOR;
            };

            Varyings Vert(Attributes input){
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target{
                return half4(input.color.rgb * input.color.a * _Intensity, 1.0);
            }
            ENDHLSL
        }
    }

    
}