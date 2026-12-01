// Kvadrat (Quad) ustida yumaloq porlash: yadro va elektron uchun
Shader "AtomSim/Glow" {
    Properties {
        _BaseColor ("Color", Color) = (1,1,1,1)
        _Intensity ("Intensity", Float) = 1
        _Core ("Core size", Range(0.01, 1)) = 0.25
    }

    SubShader {
        Tags {"RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass {
            Name "Glow"
            Tags {"LightMode" = "UniversalForward" }

            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _Intensity;
            float _Core;
            CBUFFER_END

            struct Attributes {
                float4 positionOS: POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings {
                float4 positionCS: SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input){
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2 - 1;
                return output;
            }

            half4 Frag(Varyings input): SV_TARGET {
                float r = length(input.uv);
                float core = 1.0 - smoothstep(_Core * 0.6, _Core, r);
                float halo = pow(saturate(1.0 - r), 3.0) * 0.6;
                return half4(_BaseColor.rgb * _Intensity * (core + halo), 1.0);
            }
            ENDHLSL
        }
    }
}