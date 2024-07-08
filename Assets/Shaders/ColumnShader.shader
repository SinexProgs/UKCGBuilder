// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "UKCGBuilder/Column Shader" {
    Properties{
        _Color("Main Color", Color) = (1,1,1,1)
        //_SelColor("Sel Color", Color) = (1,1,1,1)
        _MainTex("Base (RGB)", 2D) = "white" {}
        [PerRendererData]_Hovered("Hovered", Float) = 0
        [PerRendererData]_Selected("Selected", Float) = 0
        [PerRendererData]_NegSelected("Negative Selected", Float) = 0
        [PerRendererData]_Error("Error", Float) = 0
    }
    
    SubShader{
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma multi_compile _ COLUMN_HEIGHTCOLOR
        #pragma surface surf Lambert

        #include "Includes/UKCG.cginc"

        sampler2D _MainTex;
        fixed4 _Color;

        struct Input
        {
            float2 uv_MainTex;
        };

        // Rough approximation of a UK's height color calculation.
        float GetHeightBrightness(float yPos)
        {
            yPos = saturate((yPos + 20.0) * 0.025);
            float pVal = -2. * yPos + 2.;
            return lerp(4. * yPos * yPos * yPos, 1. - pVal * pVal * pVal * 0.5, ceil(yPos-0.5));
        }

        void surf(Input IN, inout SurfaceOutput o)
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
        }
        ENDCG
    }

    Fallback "Legacy Shaders/VertexLit"
}