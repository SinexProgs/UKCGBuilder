// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)

// Unlit shader. Simplest possible colored shader.
// - no lighting
// - no lightmap support
// - no texture

Shader "UKCGBuilder/Enemy Bounds Shader" {
    Properties{
        _Color("Main Color", Color) = (1,1,1,1)
        [Toggle(SQUARE_COLOR)] _SquaredColor("Squared Color", Float) = 0
        [PerRendererData]_Hovered("Hovered", Float) = 0
        [PerRendererData]_Selected("Selected", Float) = 0
        [PerRendererData]_NegSelected("Negative Selected", Float) = 0
        [PerRendererData]_Error("Error", Float) = 0
        [PerRendererData]_Ghosting("Ghosting", Float) = 0
    }

    SubShader{
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 100

        Blend OneMinusDstColor One
        ZWrite Off
        //ZTest LEqual
        //ColorMask RGB

        Pass {
            CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #pragma target 2.0
                #pragma multi_compile_fog
                #pragma shader_feature_local SQUARE_COLOR

                #include "UnityCG.cginc"
                #include "Includes/UKCG.cginc"

                struct appdata_t {
                    float4 vertex : POSITION;
                    fixed4 color : COLOR;
                    UNITY_VERTEX_INPUT_INSTANCE_ID
                };

                struct v2f {
                    float4 vertex : SV_POSITION;
                    fixed4 color : COLOR;
                    UNITY_FOG_COORDS(0)
                    UNITY_VERTEX_OUTPUT_STEREO
                    UNITY_VERTEX_INPUT_INSTANCE_ID
                };

                UNITY_INSTANCING_BUFFER_START(Props)
                    UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
                UNITY_INSTANCING_BUFFER_END(Props)

                v2f vert(appdata_t v)
                {
                    v2f o;
                    UNITY_SETUP_INSTANCE_ID(v);
                    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    //o.color = v.color;
                    UNITY_TRANSFER_FOG(o,o.vertex);
                    
                    fixed4 col = UNITY_ACCESS_INSTANCED_PROP(Props, _Color) * v.color;
                    UNITY_APPLY_FOG(i.fogCoord, col);
                    col.rgb *= col.a;
                    //col.rgb += 0.2;
                    #ifdef SQUARE_COLOR
                    col *= col;
                    #endif
                    //UNITY_OPAQUE_ALPHA(col.a);
                    o.color = FinalColorClamped(col);
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    //UNITY_OPAQUE_ALPHA(col.a);
                    return i.color;
                }
            ENDCG
        }
    }
}
