// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "UKCGBuilder/Column Shader"
{
    Properties
    {
        _Color("Main Color", Color) = (1,1,1,1)
        //_SelColor("Sel Color", Color) = (1,1,1,1)
        _MainTex("Base (RGB)", 2D) = "white" {}
        [Toggle(VERTEX_LIGHTING)] _VertexLighting ("Enable Vertex Lighting", Float) = 0
        [PerRendererData]_Hovered("Hovered", Float) = 0
        [PerRendererData]_Selected("Selected", Float) = 0
        [PerRendererData]_NegSelected("Negative Selected", Float) = 0
        [PerRendererData]_Error("Error", Float) = 0
    }
    
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "LightMode"="Vertex"
        }
        LOD 200

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #pragma multi_compile_instancing
            
            #pragma multi_compile _ COLUMN_HEIGHTCOLOR

            #include "Includes/UKCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;

            UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            /*UNITY_DEFINE_INSTANCED_PROP(float, _Hovered)
            UNITY_DEFINE_INSTANCED_PROP(float, _Selected)
            UNITY_DEFINE_INSTANCED_PROP(float, _NegSelected)
            UNITY_DEFINE_INSTANCED_PROP(float, _Error)*/
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
			    UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                fixed3 lightColor : COLOR;
                fixed3 emission : COLOR1;
			    UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // Rough approximation of a UK's height color calculation.
            float GetHeightBrightness(float yPos)
            {
                yPos = saturate((yPos + 20.0) * 0.025);
                float pVal = -2. * yPos + 2.;
                return lerp(4. * yPos * yPos * yPos, 1. - pVal * pVal * pVal * 0.5, ceil(yPos-0.5));
            }

            v2f vert (appdata v)
            {
                v2f o;
	            UNITY_SETUP_INSTANCE_ID(v);
	            UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                #ifdef COLUMN_HEIGHTCOLOR
                    float heightCol = GetHeightBrightness(mul(unity_ObjectToWorld, float4(0,0,0,1)).y*2.0);
                    fixed4 emission = GetEmissionNoSine();
                    emission.a *= GetHighlightSine() * 0.5;
                    o.emission = lerp(heightCol*heightCol, emission, emission.a);
                    o.lightColor = 0;
                #else
                    #ifdef VERTEX_LIGHTING
                    o.lightColor = ShadeVertexLightsUKCG(v.vertex, v.normal);
                    #else
                    o.lightColor = 0;
                    #endif
                    o.emission = GetEmission().rgb;
                #endif
                
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
	            UNITY_SETUP_INSTANCE_ID(i);
                #ifdef COLUMN_HEIGHTCOLOR
                fixed4 col = float4(i.emission, 1.0);
                #else
                    // sample the texture
                    fixed4 tex = tex2D(_MainTex, i.uv);
                    #ifdef VERTEX_LIGHTING
                    tex.rgb *= i.lightColor;
                    #endif
                    fixed4 col = tex + float4(i.emission, 0.0);
                #endif
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            
            /*void surf(Input IN, inout SurfaceOutput o)
            {
                #ifdef COLUMN_HEIGHTCOLOR
                float heightCol = GetHeightBrightness(mul(unity_ObjectToWorld, float4(0,0,0,1)).y*2.0);
                fixed4 emission = GetEmissionNoSine();
                emission.a *= GetHighlightSine() * 0.5;
                o.Emission = lerp(heightCol*heightCol, emission, emission.a);
                #else
                fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
                o.Albedo = c.rgb;
                o.Alpha = c.a;
                o.Emission = GetEmission();
                #endif
            }*/
            ENDCG
        }
    }

    Fallback "Legacy Shaders/VertexLit"
}