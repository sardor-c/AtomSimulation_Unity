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

            #CBUFFER_START(UnityPerMaterial)
            float _Intensity;
            CBUFFER_END

            struct Attributes {
                float4 positionOS: POSITION;
                float4 color : COLOR;
            }
        }
    }

    
}