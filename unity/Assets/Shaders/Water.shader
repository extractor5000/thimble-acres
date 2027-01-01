Shader "ThimbleAcres/URP/Water"
{
    Properties
    {
        _WaterColor ("Water Color", Color) = (0.18, 0.50, 0.66, 0.84)
        _IceColor ("Ice Color", Color) = (0.78, 0.88, 0.95, 0.94)
        _Ice ("Ice Blend", Range(0, 1)) = 0.0
        _WaveSpeed ("Wave Speed", Float) = 1.4
        _WaveScale ("Wave Scale", Float) = 2.6
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "WaterForward"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _WaterColor;
                half4 _IceColor;
                half _Ice;
                float _WaveSpeed;
                float _WaveScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                float w = sin(posWS.x * _WaveScale + _Time.y * _WaveSpeed) *
                          cos(posWS.z * _WaveScale - _Time.y * _WaveSpeed * 0.8);
                float3 displacedOS = IN.positionOS.xyz;
                displacedOS.y += w * 0.025 * (1.0 - _Ice);
                OUT.positionWS = TransformObjectToWorld(displacedOS);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                float ripple = sin(IN.positionWS.x * 4.5 + _Time.y * 2.1) * cos(IN.positionWS.z * 4.5 - _Time.y * 1.7);
                half3 normalWS = normalize(IN.normalWS);
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(IN.positionWS));
                half fresnel = pow(1.0h - saturate(dot(normalWS, viewDirWS)), 3.0h);

                half3 col = lerp(_WaterColor.rgb, _IceColor.rgb, _Ice);
                col += half3(0.12h, 0.16h, 0.20h) * fresnel + half3(0.03h, 0.03h, 0.03h) * (half)ripple * (1.0h - _Ice);

                Light mainLight = GetMainLight();
                half ndotl = saturate(dot(normalWS, mainLight.direction)) * 0.6h + 0.4h;
                col *= (SampleSH(normalWS) * 0.5h + mainLight.color * ndotl);

                half alpha = lerp(_WaterColor.a, _IceColor.a, _Ice);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
