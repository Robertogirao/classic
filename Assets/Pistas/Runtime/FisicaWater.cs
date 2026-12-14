using System;
using UnityEngine;

namespace PistasModulares
{
    public enum SentidoWater { Direita, Esquerda }

    [Serializable]
    public struct CorrenteWater
    {
        public SentidoWater direcao;
        [Range(0, 6), Tooltip("Aceleração lateral em unidades/s². Zero desliga somente esta corrente.")]
        public float intensidade;
        public bool alternada;
        [Range(0.4f, 12f), Tooltip("Segundos entre inversões suaves. Ignorado na direção fixa.")]
        public float intervalo;

        internal float Valor(float t)
        {
            float v = Mathf.Clamp(intensidade, 0f, 6f) * (direcao == SentidoWater.Direita ? 1f : -1f);
            if (!alternada) return v;
            float fase = t / Mathf.Clamp(intervalo, 0.4f, 12f);
            int ciclo = Mathf.FloorToInt(fase);
            float troca = ciclo == 0 ? 1f : Mathf.SmoothStep(-1f, 1f, (fase - ciclo) * 5f);
            return (ciclo % 2 == 0 ? v : -v) * troca;
        }
    }

    [Serializable]
    public struct EmissaoWater
    {
        [Range(0.15f, 5f), Tooltip("Segundos entre bolhas nesta saída de ar.")]
        public float intervalo;
        [Range(1, 16)] public int simultaneas;
        [Range(0.12f, 0.55f)] public float raioMinimo;
        [Range(0.12f, 0.55f)] public float raioMaximo;
        public static EmissaoWater Padrao => new EmissaoWater
            { intervalo = 0.58f, simultaneas = 3, raioMinimo = 0.18f, raioMaximo = 0.34f };

        internal float Raio(float fracao)
        {
            float a = Mathf.Clamp(raioMinimo, .12f, .55f);
            return Mathf.Lerp(a, Mathf.Clamp(raioMaximo, a, .55f), fracao);
        }
    }

    [Serializable]
    public sealed class AjustesWater
    {
        [Header("Inundação • fração da altura útil")]
        [Tooltip("Desligada mantém apenas o nível inicial. Para pista seca, deixe esse nível em zero.")]
        public bool inundar = true;
        [Range(0, 1)] public float nivelInicial;
        [Range(0, 10), Tooltip("Segundos antes de começar a encher, com as bolinhas retidas. A roleta não conta.")] public float atraso = .32f;
        [Range(.2f, 30f)] public float duracaoDaSubida = 1.7f;
        [Range(0, 1)] public float nivelMaximo = .78f;

        [Header("Física subaquática")]
        [Range(0, 3), Tooltip("Resistência linear por segundo.")] public float resistencia = 1.15f;
        [Range(1f, 3f), Tooltip("Multiplica a resistência somente na descida. 1 recupera o ritmo anterior. Não afeta as bolhas nem a deriva lateral.")]
        public float freioNaDescida = 1.7f;
        [Range(0, .75f), Tooltip("Fração de gravidade compensada com a bolinha inteiramente submersa.")]
        public float compensacaoDaGravidade = .39f;
        [Range(0, .3f), Tooltip("Empuxo progressivo adicional. A soma com a compensação fica limitada a 80%.")]
        public float flutuacao = .085f;
        [Range(0, .6f), Tooltip("Tempo mínimo para completar a transição em segundos.")] public float transicao = .12f;
        [Range(2, 16), Tooltip("Limite suave da velocidade na água, em unidades/s.")] public float velocidadeLimite = 7.4f;

        [Header("Correntes • geral e locais")]
        public bool correntes = true;
        public CorrenteWater correnteGeral = new CorrenteWater { intensidade = 1.1f, alternada = true, intervalo = 1.55f };

        [Header("Bolhas • distribuição nas saídas de ar")]
        public bool bolhas = true;
        [Range(1, 16), Tooltip("Teto compartilhado por todas as fontes.")] public int limiteTotal = 8;
        public EmissaoWater emissao = EmissaoWater.Padrao;
        [Range(.6f, 4.5f)] public float velocidadeDeSubida = 2.55f;
        [Range(.4f, 6f), Tooltip("Inclui o tempo de viagem antes da captura.")] public float duracaoDaBolha = 2.55f;
        [Range(.5f, 10f)] public float protecaoAposEstouro = 2.15f;
        [Range(1, 3)] public int capturasPorBolinha = 2;

        [Header("Segurança")]
        [Range(6, 60), Tooltip("Após esse tempo de prova, forças e novas capturas diminuem até cessar em 3 s.")]
        public float aliviarApos = 15f;
        [Range(4, 20), Tooltip("Sem progredir para baixo por tantos segundos, solicita o retorno normal à largada.")]
        public float retornoSemProgresso = 8f;

        private float Inicio => Mathf.Clamp(atraso, 0f, 10f);
        private float Duracao => Mathf.Clamp(duracaoDaSubida, .2f, 30f);
        internal float NivelDaProva => inundar ? Mathf.Clamp(nivelMaximo, Mathf.Clamp01(nivelInicial), 1f)
            : Mathf.Clamp01(nivelInicial);
        internal float TempoDeEnchimento => NivelDaProva > Mathf.Clamp01(nivelInicial) ? Inicio + Duracao : 0f;

        public float Nivel(float tempo)
        {
            if (tempo >= TempoDeEnchimento) return NivelDaProva;
            return Mathf.SmoothStep(Mathf.Clamp01(nivelInicial), NivelDaProva, (tempo - Inicio) / Duracao);
        }

        internal float Atividade(float t) => 1f - Mathf.SmoothStep(0, 1, (t - Mathf.Clamp(aliviarApos, 6, 60)) / 3f);

        internal float Imersao(float anterior, float profundidade, float raio, float passo)
        {
            float alvo = Mathf.SmoothStep(0f, 1f, .5f + profundidade / Mathf.Max(.01f, 2f * raio));
            return Mathf.MoveTowards(anterior, alvo, passo / Mathf.Max(passo, Mathf.Clamp(transicao, 0f, .6f)));
        }

        // Força por unidade de massa. Nunca troca propriedades do corpo ou do projeto.
        internal Vector2 Aceleracao(Vector2 v, Vector2 g, float imersao, float corrente, Vector2 giro,
            float atividade, float dt)
        {
            float empuxo = Mathf.Min(.80f, Mathf.Clamp(compensacaoDaGravidade, 0, .75f)
                + Mathf.Clamp(flutuacao, 0, .3f) * imersao);
            float limite = Mathf.Clamp(velocidadeLimite, 2f, 16f);
            float baseLinear = Mathf.Clamp(resistencia, 0, 3f);
            float arrasto = baseLinear;
            if (v.sqrMagnitude > limite * limite)
                arrasto += (1f - limite / v.magnitude) * 12f;
            // Mesmo com regiões sobrepostas a atração nunca sustenta uma bolinha parada.
            giro.y = Mathf.Min(giro.y, Mathf.Max(0f, -g.y * (1f - empuxo) * .68f));
            giro.x = Mathf.Clamp(corrente + giro.x, -6f, 6f);
            // Mantém o limite de amortecimento por passo inclusive em quedas muito rápidas.
            float teto = .85f / Mathf.Max(.001f, dt);
            Vector2 freio = v * Mathf.Min(arrasto, teto);
            if (v.y < 0f)
            {
                float fator = freioNaDescida > 0f ? Mathf.Clamp(freioNaDescida, 1f, 3f) : 1.7f;
                freio.y = v.y * Mathf.Min(arrasto + baseLinear * (fator - 1f), teto);
            }
            return (giro - g * empuxo - freio) * (imersao * atividade);
        }
    }

    // Um único orçamento por bolinha, mesmo quando vários redemoinhos se sobrepõem.
    internal struct PassagemWater
    {
        internal float imersao;
        internal int capturas;
        private bool girando, exigeSaida, iniciou;
        private float soltar, proximo, menorY, progresso;
        internal bool PodeCapturar(AjustesWater cfg) => capturas < Mathf.Clamp(cfg.capturasPorBolinha, 1, 3);

        internal Vector2 Girar(Vector2 ateCentro, float raio, float intensidade, float duracao, float t)
        {
            float d2 = ateCentro.sqrMagnitude;
            if (raio <= 0 || d2 >= raio * raio)
            {
                girando = exigeSaida = false;
                return Vector2.zero;
            }
            if (exigeSaida || (!girando && t < proximo)) return Vector2.zero;
            if (!girando)
            {
                girando = true;
                soltar = t + Mathf.Clamp(duracao, .15f, 1.4f);
                proximo = soltar + 1.5f;
            }
            if (t >= soltar)
            {
                girando = false;
                exigeSaida = true;
                return new Vector2(0f, -2f);
            }
            float distancia = Mathf.Sqrt(d2);
            Vector2 eixo = ateCentro / Mathf.Max(.05f, distancia);
            float forca = Mathf.Clamp(intensidade, 0f, 6f) * (1f - distancia / raio);
            return (eixo * .55f + new Vector2(-eixo.y, eixo.x) * .8f) * forca;
        }

        internal bool PrecisaRetornar(float y, float tempo, float espera, bool reposicionada)
        {
            if (!iniciou || reposicionada || y < menorY - .18f)
            {
                iniciou = true;
                menorY = y;
                progresso = tempo;
                return false;
            }
            if (tempo - progresso < Mathf.Clamp(espera, 4f, 20f)) return false;
            iniciou = false;
            return true;
        }
    }
}
