Shader "Unlit/FlowImage"
{
	Properties
	{
		_MainTex("Main Texture", 2D) = "white" {}
		_Color("Tint", Color) = (1,1,1,1)
		_MaxDist("Max Distance", float) = 0.5
		_PixelThickness("Pixel Thickness", float) = 1
		[MaterialToggle] PixelSnap("Pixel snap", Float) = 0
		[HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
		[HideInInspector] _Flip("Flip", Vector) = (1,1,1,1)
	}

	SubShader
	{
		Tags
		{
			"Queue" = "Transparent"
			"IgnoreProjector" = "True"
			"RenderType" = "Transparent"
			"PreviewType" = "Plane"
			"CanUseSpriteAtlas" = "True"
		}

		Cull Off
		Lighting Off
		ZWrite Off
		Blend One OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
			#pragma vertex Vert
			#pragma fragment Frag
			#pragma target 3.0
			#pragma multi_compile_instancing
			#pragma multi_compile_local _ PIXELSNAP_ON
			#pragma multi_compile _ ETC1_EXTERNAL_ALPHA
			#include "UnitySprites.cginc"

			UNITY_INSTANCING_BUFFER_START(Props)
			UNITY_INSTANCING_BUFFER_END(Props)

			v2f Vert(appdata_t IN)
			{
				v2f OUT;
			
				UNITY_SETUP_INSTANCE_ID (IN);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

				OUT.vertex = UnityFlipSprite(IN.vertex, _Flip);
				OUT.vertex = UnityObjectToClipPos(OUT.vertex);
				OUT.texcoord = IN.texcoord;
				OUT.color = IN.color;
					
				return OUT;
			}

			float _MaxDist;
			float _PixelThickness;

			fixed4 Frag(v2f IN) : SV_Target
			{
				float2 uv = IN.texcoord;				
				fixed4 c = tex2D(_MainTex, uv);

				// 중심에서의 거리 (UV 기준)
				float2 p = uv - 0.5;
				float r = length(p);

				// 화면 공간에서 1픽셀당 r(반지름)의 변화량
				float dr = fwidth(r);

				// 픽셀 두께를 UV 두께로 변환
				float thicknessUV = max(_PixelThickness, 0.0) * dr;

				// 바깥 반지름은 UV 기준 MaxDist, 안쪽은 픽셀 두께만큼 안으로
				float maxRadius = _MaxDist;
				float minRadius = max(maxRadius - thicknessUV, 0.0);

				// 안티에일리어싱을 위한 스무스 에지
				float outer = 1.0 - smoothstep(maxRadius - dr, maxRadius + dr, r);
				float inner =        smoothstep(minRadius - dr, minRadius + dr, r);
				float alphaValue = outer * inner;

				c.a = alphaValue * _Color.a;
				c.rgb *= _Color.rgb;
				c.rgb *= c.a;
					
				return c;
			}
			ENDCG
		}
	}
}