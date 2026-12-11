Shader "Zappy/AguaDoQuadro"
{
    Properties
    {
        _MainTex ("Reflexos", 2D) = "black" {}
        _TempoDaAgua ("Tempo", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent+150" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _TempoDaAgua;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 local : TEXCOORD0;
                float depth : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.local = vertex.xy;
                output.depth = uv.x;
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float t = _TempoDaAgua;
                float depth = max(0.0, input.depth);
                float deep = smoothstep(0.08, 8.5, depth);
                float2 uv = input.local * float2(0.245, 0.40);
                float lightA = tex2D(_MainTex, uv + float2(t * 0.034, t * 0.065)).r;
                float lightB = tex2D(_MainTex, uv * float2(0.76, 1.19) + float2(-t * 0.047, t * 0.02)).r;
                float reflections = saturate(lightA * 0.54 + lightB * 0.30) * (1.0 - deep * 0.78);

                float3 color = lerp(float3(0.09, 0.66, 0.81), float3(0.035, 0.19, 0.35), deep);
                color = lerp(color, float3(0.60, 0.95, 0.94), reflections * 0.58);
                float opacity = lerp(0.37, 0.49, deep) + reflections * 0.12;

                float rim = 1.0 - smoothstep(0.013, 0.054, depth);
                float glow = exp(-depth * 7.8) * (1.0 - rim);
                float glint = 0.78 + sin(input.local.x * 3.1 + t * 2.6) * 0.22;
                color = lerp(color, float3(0.33, 0.85, 0.87), glow * 0.42);
                color = lerp(color, float3(0.83, 1.0, 0.98), rim * glint);
                opacity = lerp(opacity + glow * 0.10, 0.92, rim);
                return fixed4(color, opacity);
            }
            ENDCG
        }
    }
    Fallback Off
}
