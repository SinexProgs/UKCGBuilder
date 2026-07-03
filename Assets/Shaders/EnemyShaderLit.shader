// Upgrade NOTE: upgraded instancing buffer 'Props' to new syntax.

Shader "UKCGBuilder/Enemy Shader Lit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white"
        [Toggle(VERTEX_COLOR_AS_LIGHT_MODE)] _VertexColorAsLightMode("Vertex Color As Local Light Mode", Float) = 0
        [PerRendererData]_Hovered("Hovered", Float) = 0
        [PerRendererData]_Selected("Selected", Float) = 0
        [PerRendererData]_NegSelected("Negative Selected", Float) = 0
        [PerRendererData]_Error("Error", Float) = 0
        [PerRendererData]_Ghosting("Ghosting", Float) = 0
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "LightMode"="Vertex"
        }
        LOD 100

        //Blend One [_Ghosting]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma shader_feature_local VERTEX_COLOR_AS_LIGHT_MODE

            #include "UnityCG.cginc"
            #include "Includes/UKCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                fixed3 lightColor : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            /*UNITY_DEFINE_INSTANCED_PROP(float, _Hovered)
            UNITY_DEFINE_INSTANCED_PROP(float, _Selected)
            UNITY_DEFINE_INSTANCED_PROP(float, _NegSelected)
            UNITY_DEFINE_INSTANCED_PROP(float, _Error)*/
            UNITY_INSTANCING_BUFFER_END(Props)
            
            v2f vert (appdata v)
            {
                v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                #ifdef VERTEX_LIGHTING
                    #ifdef VERTEX_COLOR_AS_LIGHT_MODE
                    o.lightColor = lerp(1, ShadeVertexLightsUKCG(v.vertex, v.normal), v.color.r);
                    #else
                    o.lightColor = ShadeVertexLightsUKCG(v.vertex, v.normal);
                    #endif
                #else
                o.lightColor = 0;
                #endif
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
				UNITY_SETUP_INSTANCE_ID(i);
                // sample the texture
                fixed4 tex = tex2D(_MainTex, i.uv);
                #ifdef VERTEX_LIGHTING
                tex.rgb *= i.lightColor;
                #endif
                fixed4 col = FinalColor(tex);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}