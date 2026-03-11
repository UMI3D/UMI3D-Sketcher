// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "Custom/Billboard" {
    Properties{
       _MainTex("Texture Image", 2D) = "white" {}
       _Color("Outline color", Color) = (1, 1, 1, 1)
       _OutlineWidth("Outline width", Range(0, 0.1)) = 0.04
       _Threshold("Threshold", Range(0, 1)) = 0.4
       _ScaleX("Scale X", Float) = 1.0
       _ScaleY("Scale Y", Float) = 1.0
    }
        SubShader{
           Tags {"Queue" = "Transparent+100" "RenderType" = "Transparent"}
                Blend SrcAlpha OneMinusSrcAlpha
                ZWrite Off
                ZTest Always
                
           Pass {
              CGPROGRAM

              #pragma vertex vert  
              #pragma fragment frag

              // User-specified uniforms            
              uniform sampler2D _MainTex;
              uniform float _ScaleX;
              uniform float _Threshold;
              uniform float _ScaleY;
              uniform fixed4 _Color;
              float4 _MainTex_TexelSize;
              uniform float _OutlineWidth;

              struct vertexInput {
                 float4 vertex : POSITION;
                 float4 tex : TEXCOORD0;
              };
              struct vertexOutput {
                 float4 pos : SV_POSITION;
                 float4 tex : TEXCOORD0;
              };

              vertexOutput vert(vertexInput input)
              {
                 vertexOutput output;

                 float4 objectOrigin = mul(unity_ObjectToWorld, float4(0.0,0.0,0.0,1.0) ); 

                 float _ScaleX = clamp(distance(_WorldSpaceCameraPos, objectOrigin) * .1f, .4, 10);
                 _ScaleY = _ScaleX;

                 output.pos = mul(UNITY_MATRIX_P,
                   mul(UNITY_MATRIX_MV, float4(0.0, 0.0, 0.0, 1.0))
                   + float4(input.vertex.x, input.vertex.y, 0.0, 0.0)
                   * float4(_ScaleX, _ScaleY, 1.0, 1.0));

                 

                 output.tex = input.tex;

                 return output;
              }

              float4 frag(vertexOutput input) : COLOR
              {
                half4 c = tex2D(_MainTex, float2(input.tex.xy));

                if (c.a == 1)
                    return c;
                else{
                        int test = 0;
                        int step = 20;
                        for(int i = 0; i < step; i++){
                            if (tex2D(_MainTex, input.tex + _OutlineWidth * fixed2(cos(i * 2 * 3.14 / step), sin(i * 2 * 3.14 / step))).a >= _Threshold){
                                test = 1;
                                break;
                            }
                        }
                        if (test == 1)
                            return _Color;
                        else
                            return float4(255, 0, 0, 0);
                }
              
              }

              ENDCG
           }
       }
}