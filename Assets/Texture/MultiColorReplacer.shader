Shader "Custom/MultiColorReplacer"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _TargetColor1("Target Color 1", Color) = (1,0,0,1)
        _ReplacementColor1("Replacement Color 1", Color) = (0,1,0,1)
        _TargetColor2("Target Color 2", Color) = (0,0,1,1)
        _ReplacementColor2("Replacement Color 2", Color) = (1,1,0,1)
        _Tolerance("Color Tolerance", Range(0, 1)) = 0.1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _TargetColor1, _ReplacementColor1;
            float4 _TargetColor2, _ReplacementColor2;
            float _Tolerance;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            bool IsColorInRange(float color1, float color2, float tolerance)
            {
                return abs(color1 - color2) <= tolerance;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                if (col.a == 0) { return fixed4(0, 0, 0, 0); }

                // R channel only comparison (faster)

                if (col.r == _TargetColor2.r)
                {
                    return _ReplacementColor2;
                }
                else //if (col.r == _TargetColor1.r)
                {
                    return _ReplacementColor1;
                }

                // Transparent if not target color
                return fixed4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}