Shader "Unlit/OutlineClearMask"
{
    Properties
    {

    }
    SubShader
    {
        Tags{ "Queue" = "Transparent" "IgnoreProjector" = "True" "DisableBatching" = "True"}
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
        ZWrite Off
        ZTest Always

               Pass
        {
            //Clear stencil mask
            Stencil
            {
                Ref 0
                Comp always
                Pass replace
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(appdata_base v) : SV_POSITION {
                return UnityObjectToClipPos(v.vertex);
            }
            void frag() { return; }
            ENDCG
        }

    }
}
