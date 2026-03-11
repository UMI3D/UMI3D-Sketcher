Shader "DTM/CustomOutline" {
  Properties {
    _OutlineColor("Outline Color", Color) = (1, 1, 1, 1)
    _OutlineWidth("Outline Width", Range(0, 1)) = 0.5
  }

  SubShader {
        Tags {
            "Queue" = "Geometry+100"
            "RenderType" = "Transparent"
        }

    Pass {
        Name "Mask"
        Cull Off
        ZTest Always
        ZWrite Off
        ColorMask 0

        Stencil {
            Ref 1
            Pass Replace
        }
    }

    Pass {
        Name "Fill"
        Cull Off
        ZTest Always
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGB

      Stencil {
            Ref 1
            Comp NotEqual
      }

      CGPROGRAM
      #include "UnityCG.cginc"

      #pragma vertex vert
      #pragma fragment frag

      struct appdata {
            float4 vertex : POSITION;
	        float3 normal : NORMAL;
      };

      struct v2f {
           float4 pos : POSITION;
	       float4 color : COLOR;
      };

      uniform fixed4 _OutlineColor;
      uniform float _OutlineWidth;

      v2f vert(appdata v) {
            // just make a copy of incoming vertex data but scaled according to normal direction
	        v2f o;
	        o.pos = UnityObjectToClipPos(v.vertex);
 
	        float3 norm   = normalize(mul ((float3x3)UNITY_MATRIX_IT_MV, v.normal));
	        float2 offset = TransformViewToProjection(norm.xy);

 
	        o.pos.xy += offset * o.pos.z * clamp(distance(_WorldSpaceCameraPos, mul(unity_ObjectToWorld, v.vertex)) * _OutlineWidth, 0.0001, 10);
	        o.color = _OutlineColor;
	        return o;
      }

       
      half4 frag(v2f i) :COLOR {
	        return i.color;
      }

      ENDCG
    }
  }
}
