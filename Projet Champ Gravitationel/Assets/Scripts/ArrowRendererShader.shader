Shader "Unlit/ArrowShader"
{
    Properties { }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            StructuredBuffer<float4> positionBuffer;

            struct v2f {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert(uint id : SV_VertexID)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(positionBuffer[id]);
                o.color = (1,1,1,1);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}