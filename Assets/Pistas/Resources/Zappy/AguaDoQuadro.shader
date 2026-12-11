Shader "Zappy/AguaDoQuadro"
{
    Properties
    {
        _MainTex ("Reflexos", 2D) = "black" {}
        _TempoDaAgua ("Tempo", Float) = 0
        [HideInInspector] _AguaNaTela ("Interface", Float) = 0
        [HideInInspector] _TelaParaAguaX ("Eixo X", Vector) = (0,0,0,0)
        [HideInInspector] _TelaParaAguaY ("Eixo Y", Vector) = (0,0,0,0)
        [HideInInspector] _ViewportDaAgua ("Área da câmera", Vector) = (0,0,1,1)
        [HideInInspector] _LimitesDaAgua ("Níveis da água", Vector) = (0,0,0,0)
        [HideInInspector] _PistaVisivel ("Pista visível", Float) = 0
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _TempoDaAgua;
            float _AguaNaTela;
            float4 _TelaParaAguaX;
            float4 _TelaParaAguaY;
            float4 _ViewportDaAgua;
            float4 _LimitesDaAgua;
            float _PistaVisivel;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 local : TEXCOORD0;
                float depth : TEXCOORD1;
                float2 guiUv : TEXCOORD2;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.local = vertex.xy;
                output.depth = uv.x;
                output.guiUv = uv;
                return output;
            }

            float AlturaNatural(float x, float t)
            {
                float onda = 0.044 * sin(x * 1.23 + t * 3.8) + 0.019 * sin(x * 2.30 - t * 2.7);
                return _LimitesDaAgua.y + onda * min(1.0, _LimitesDaAgua.y * 3.0);
            }

            float AlturaNaTela(float x, float t)
            {
                float nivel = AlturaNatural(x, t);
                if (x < 0.0)
                    nivel += (_LimitesDaAgua.z - AlturaNatural(0.0, t)) * saturate(1.0 + x / 1.25);
                if (x > _LimitesDaAgua.x)
                    nivel += (_LimitesDaAgua.w - AlturaNatural(_LimitesDaAgua.x, t)) * saturate(1.0 - (x - _LimitesDaAgua.x) / 1.25);
                return max(0.001, nivel);
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float t = _TempoDaAgua;
                float depth = max(0.0, input.depth);
                float2 local = input.local;
                float forcaNaInterface = 1.0;
                if (_AguaNaTela > 0.5)
                {
                    float2 tela = input.guiUv;
                    float3 ponto = float3(tela, 1.0);
                    local = float2(dot(_TelaParaAguaX.xyz, ponto), dot(_TelaParaAguaY.xyz, ponto));
                    bool naCamera = all(tela >= _ViewportDaAgua.xy) && all(tela <= _ViewportDaAgua.zw);
                    bool naPista = local.x >= 0.0 && local.x <= _LimitesDaAgua.x && local.y >= 0.0;
                    if (_PistaVisivel > 0.5 && naCamera && naPista)
                        discard;

                    depth = AlturaNaTela(local.x, t) - local.y;
                    clip(depth);
                    if (_PistaVisivel < 0.5 || tela.y < _ViewportDaAgua.y)
                        forcaNaInterface = 0.72;
                    forcaNaInterface *= smoothstep(0.0, 0.25, _LimitesDaAgua.y);
                }
                float deep = smoothstep(0.08, 8.5, depth);
                float2 uv = local * float2(0.245, 0.40);
                float lightA = tex2D(_MainTex, uv + float2(t * 0.034, t * 0.065)).r;
                float lightB = tex2D(_MainTex, uv * float2(0.76, 1.19) + float2(-t * 0.047, t * 0.02)).r;
                float reflections = saturate(lightA * 0.54 + lightB * 0.30) * (1.0 - deep * 0.78);

                float3 color = lerp(float3(0.09, 0.66, 0.81), float3(0.035, 0.19, 0.35), deep);
                color = lerp(color, float3(0.60, 0.95, 0.94), reflections * 0.58);
                float opacity = lerp(0.37, 0.49, deep) + reflections * 0.12;

                float rim = 1.0 - smoothstep(0.013, 0.054, depth);
                float glow = exp(-depth * 7.8) * (1.0 - rim);
                float glint = 0.78 + sin(local.x * 3.1 + t * 2.6) * 0.22;
                color = lerp(color, float3(0.33, 0.85, 0.87), glow * 0.42);
                color = lerp(color, float3(0.83, 1.0, 0.98), rim * glint);
                opacity = lerp(opacity + glow * 0.10, 0.92, rim);
                return fixed4(color, opacity * forcaNaInterface);
            }
            ENDCG
        }
    }
    Fallback Off
}
