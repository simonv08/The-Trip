Shader "Custom/URP_RevealingShader"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1,1,1,1)
        _BaseMap ("Albedo (RGB)", 2D) = "white" {}
        _LightPosition ("Light Position", Vector) = (0, 0, 0, 0)
        _LightDirection ("Light Direction", Vector) = (0, 0, 1, 0)
        _LightAngle ("Light Angle", Range(1, 90)) = 25
        _Softness ("Edge Softness", Range(0.001, 0.5)) = 0.08
        _MaxDistance ("Max Distance", Float) = 6
        _StrengthScale ("Strength Scale", Float) = 1.0
        [Toggle] _RevealEnabled ("Reveal Enabled", Float) = 1
        [Toggle] _CheckSurfaceFacing ("Only Reveal Front-Facing Surface", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "UnlitPass"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 worldPos   : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
            };

            Texture2D _BaseMap;
            SamplerState sampler_BaseMap;

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _LightPosition;
                float4 _LightDirection;
                float _LightAngle;
                float _Softness;
                float _MaxDistance;
                float _StrengthScale;
                float _RevealEnabled;
                float _CheckSurfaceFacing;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);

                output.positionCS = vertexInput.positionCS;
                output.worldPos = vertexInput.positionWS;
                output.normalWS = normalize(normalInput.normalWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 texColor = _BaseMap.Sample(sampler_BaseMap, input.uv) * _BaseColor;

                // Direct uit wanneer uitgeschakeld of ongeldig bereik
                if (_RevealEnabled < 0.5 || _MaxDistance <= 0.001)
                {
                    texColor.a = 0;
                    return texColor;
                }

                // Vector van lichtbron naar pixel
                float3 toFrag = input.worldPos - _LightPosition.xyz;
                float dist = length(toFrag);

                if (dist > _MaxDistance || dist <= 0.0001)
                {
                    texColor.a = 0;
                    return texColor;
                }

                float3 fragDir = toFrag / dist;
                float3 spotDir = normalize(_LightDirection.xyz);
                float spotLenSq = dot(_LightDirection.xyz, _LightDirection.xyz);

                // Als _LightDirection (0,0,0) is, niets revealen
                if (spotLenSq <= 0.00001)
                {
                    texColor.a = 0;
                    return texColor;
                }

                // Hoekcontrole tegen _LightAngle
                float dotProd = dot(fragDir, spotDir);
                float cosAngle = cos(radians(_LightAngle));

                if (dotProd <= cosAngle)
                {
                    texColor.a = 0;
                    return texColor;
                }

                // Optioneel: voorkom dat oppervlakken die van het licht af wijzen oplichten
                float facingFactor = 1.0;
                if (_CheckSurfaceFacing > 0.5)
                {
                    float ndotl = dot(normalize(input.normalWS), -fragDir);
                    if (ndotl <= 0.0)
                    {
                        texColor.a = 0;
                        return texColor;
                    }
                    facingFactor = saturate(ndotl);
                }

                float edgeUpper = min(1.0, cosAngle + max(0.001, _Softness));
                float coneMask = smoothstep(cosAngle, edgeUpper, dotProd);
                float rangeMask = saturate(1.0 - (dist / _MaxDistance));

                float finalMask = saturate(coneMask * rangeMask * facingFactor * max(0.0, _StrengthScale));
                texColor.a *= finalMask;

                return texColor;
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}