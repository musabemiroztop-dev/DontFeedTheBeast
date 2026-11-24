Shader "DFTB/Coliseum Crowd"
{
    Properties
    {
        [HideInInspector] _CheerClock ("Cheer Clock", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _CheerClock;
            CBUFFER_END

            struct Attributes
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                float4 cheer : TEXCOORD1;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 color : COLOR;
            };

            Varyings Vertex(Attributes input)
            {
                float phase = input.cheer.x;
                float t = _CheerClock * input.cheer.y + phase;
                float influence = input.cheer.z * input.cheer.w;
                float burst = smoothstep(.05, .78, sin(t * .34 + phase * .7));
                input.position.x += .061 * influence * sin(t) * lerp(.3, 1, burst);
                input.position.z += .041 * influence * cos(t * 1.11 + phase);
                input.position.y += .075 * influence * burst * max(0, sin(t * 1.58));

                half3 normal = TransformObjectToWorldNormal(input.normal);
                Light sunlight = GetMainLight();
                half3 ambient = max(SampleSH(normal), half3(.38, .35, .32));
                half3 light = ambient + sunlight.color * (.52 * saturate(dot(normal, sunlight.direction)));

                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.color = input.color.rgb * light;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(input.color, 1);
            }
            ENDHLSL
        }
    }
}
