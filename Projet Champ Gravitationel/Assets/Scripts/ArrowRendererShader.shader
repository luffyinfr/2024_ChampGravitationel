Shader "Unlit/ArrowRendererShader"
{
    Properties { }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma geometry geom
            #pragma fragment frag
            #include "UnityCG.cginc"

            StructuredBuffer<float4> positionBuffer;
            StructuredBuffer<float4> directionBuffer;

            float thickness = 0.02; // Arrow thickness

            struct v2g {
                float4 pos : POSITION;
                float3 direction : TEXCOORD0;
                float4 color : COLOR;
            };

            struct g2f {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2g vert(uint id : SV_VertexID)
            {
                v2g o;
                o.pos = positionBuffer[id];
                o.direction = directionBuffer[id].xyz; 
                o.color = (1,1,1,1);
                return o;
            }

            // Geometry shader: expands a line into a thick quad
            [maxvertexcount(4)]
            void geom(line v2g input[2], inout TriangleStream<g2f> triStream)
            {
                float3 startPos = input[0].pos.xyz;
                float3 direction = normalize(input[0].direction);
                float3 endPos = startPos + direction; // Compute end position

                // Compute a perpendicular vector for thickness
                float3 up = float3(0, 1, 0);  // Default up vector
                float3 right = normalize(cross(direction, up)) * thickness;

                // If the direction is almost vertical, use an alternate perpendicular
                if (abs(direction.y) > 0.9) {
                    right = normalize(cross(direction, float3(1, 0, 0))) * thickness;
                }

                g2f v[4];

                v[0].pos = UnityObjectToClipPos(float4(startPos + right, 1.0));
                v[1].pos = UnityObjectToClipPos(float4(startPos - right, 1.0));
                v[2].pos = UnityObjectToClipPos(float4(endPos + right, 1.0));
                v[3].pos = UnityObjectToClipPos(float4(endPos - right, 1.0));

                v[0].color = v[1].color = input[0].color;
                v[2].color = v[3].color = input[1].color;

                triStream.Append(v[0]);
                triStream.Append(v[1]);
                triStream.Append(v[2]);
                triStream.Append(v[3]);
            }

            fixed4 frag(g2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}