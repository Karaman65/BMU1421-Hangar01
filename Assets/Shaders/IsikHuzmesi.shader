Shader "Hangar01/IsikHuzmesi" {
 Properties { _Color("Beam Color",Color)=(0.7,0.82,1,1) _Strength("Intensity",Range(0,1))=0.06 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Pass { Blend One One ZWrite Off ZTest LEqual Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Strength;
 CBUFFER_END
 struct Attributes {float4 positionOS:POSITION;float2 uv:TEXCOORD0;};
 struct Varyings {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
 Varyings vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.uv=v.uv;return o;}
 half4 frag(Varyings i):SV_Target {float longitudinal=pow(saturate(1-i.uv.y),2);float edge=smoothstep(0,.08,i.uv.x)*smoothstep(0,.08,1-i.uv.x);return half4(_Color.rgb*(_Strength*longitudinal*edge),0);}
 ENDHLSL
 }
 }
}
