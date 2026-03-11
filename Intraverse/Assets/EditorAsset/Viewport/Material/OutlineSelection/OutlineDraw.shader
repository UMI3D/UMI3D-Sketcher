Shader "Unlit/OutlineDraw"
{
    Properties
    {
        _OutlineColor("Outline color", Color) = (0,0,0,1)
        _OutlineWidth("Outline width", Range(0.0, 2.0)) = 1.1
        _OutlineOrthographicWidth("Outline orthographic width", Range(0.0, 2.0)) = 1.1
        _Angle("Switch shader on angle", Range(0.0, 180.0)) = 89
    }

    SubShader
    {
        Tags{ "Queue" = "Transparent" "IgnoreProjector" = "True" "DisableBatching" = "True"}
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
        ZWrite Off
        ZTest Always

        //Draw outline were stencil mask was not set
        Pass
        {
            Stencil
            {
                Ref 0
                Comp equal
            }

            CGPROGRAM
            #include "UnityCG.cginc"
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            uniform float4 _OutlineColor;
            uniform float _OutlineWidth;
            uniform float _OutlineOrthographicWidth;
            uniform float _Angle;

            struct appdata {
                float4 vertex : POSITION;
                float4 normal : NORMAL;
            };
            struct v2f {
                float4 pos : SV_POSITION;
            };
            v2f vert(appdata v) {
    	        v2f o;
	            o.pos = UnityObjectToClipPos(v.vertex);
 
	            float3 norm   = normalize(mul ((float3x3)UNITY_MATRIX_IT_MV, v.normal));
	            float2 offset = TransformViewToProjection(norm.xy);

                float factor = 0;
                if (unity_OrthoParams.w == 1){ // orthographic camera
                    factor = clamp(unity_OrthoParams.y * _OutlineOrthographicWidth, 0.0001, 10);
                } else {
                    factor = clamp(distance(_WorldSpaceCameraPos, mul(unity_ObjectToWorld, v.vertex)) * _OutlineWidth, 0.0001, 10);
                }
	            o.pos.xy += offset * o.pos.z * factor;

	            return o;
            }
            half4 frag(v2f i) : SV_Target {
                return _OutlineColor;
            }
            ENDCG
        }
    }
}
