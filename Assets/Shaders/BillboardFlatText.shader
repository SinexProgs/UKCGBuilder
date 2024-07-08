// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Upgrade NOTE: replaced '_CameraToWorld' with 'unity_CameraToWorld'

// Upgrade NOTE: commented out 'float4x4 _CameraToWorld', a built-in variable
// Upgrade NOTE: replaced '_CameraToWorld' with 'unity_CameraToWorld'

Shader "Unlit/Billboard Text Flat"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		[HDR]_FaceColor("Text Color", Color) = (1,1,1,1)
		_Rotation("Rotation", Vector) = (0, 0, 0, 0)
	}
		SubShader
	{
		Tags{ "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "DisableBatching" = "True" }

		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha
		Cull Off

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			// make fog work
			#pragma multi_compile_fog

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				UNITY_FOG_COORDS(1)
				float4 pos : SV_POSITION;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			uniform	fixed4 _FaceColor;

			float4 Rotate(float4 vertex, float degrees)
			{
				float alpha = degrees;
				float sina, cosa;
				sincos(alpha, sina, cosa);
				float2x2 m = float2x2(cosa, -sina, sina, cosa);
				return float4(mul(m, vertex.xz), vertex.yw).xzyw;
			}

			v2f vert(appdata v)
			{
				fixed4 faceColor = v.color;
				faceColor *= _FaceColor;

				v2f o;

#if defined(USING_STEREO_MATRICES)
				float3 cameraPos = lerp(unity_StereoWorldSpaceCameraPos[0], unity_StereoWorldSpaceCameraPos[1], 0.5);
#else
				float3 cameraPos = _WorldSpaceCameraPos;
#endif

				float3 forward = normalize(cameraPos - mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz);
				float3 right = cross(forward, float3(0, 1, 0));
				float yawCamera = atan2(right.x, forward.x) - UNITY_PI / 2;//Add 90 for quads to face towards camera
				float s, c;
				sincos(yawCamera, s, c);

				float3x3 transposed = transpose((float3x3)unity_ObjectToWorld);
				float3 scale = float3(length(transposed[0]), length(transposed[1]), length(transposed[2]));

				float3x3 newBasis = float3x3(
					float3(c * scale.x, 0, s * scale.z),
					float3(0, scale.y, 0),
					float3(-s * scale.x, 0, c * scale.z)
					);//Rotate yaw to point towards camera, and scale by transform.scale

				float3x3 flat = float3x3(
					float3(1, 0, 0),
					float3(0, 0, -1),
					float3(0, 1, 0)
					);

				float3x3 matMult = mul(newBasis, flat);

				float4x4 objectToWorld = unity_ObjectToWorld;
				//Overwrite basis vectors so the object rotation isn't taken into account
				objectToWorld[0].xyz = matMult[0];
				objectToWorld[1].xyz = matMult[1];
				objectToWorld[2].xyz = matMult[2];
				//Now just normal MVP multiply, but with the new objectToWorld injected in place of matrix M
				o.pos = mul(UNITY_MATRIX_VP, mul(objectToWorld, v.vertex));
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);

				o.color = faceColor;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				// sample the texture
				fixed4 col = tex2D(_MainTex, i.uv);
				col.rgb = i.color.rgb;
				col.a *= i.color.a;
				// apply fog
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
		ENDCG
	}
	}
}