using System;
using System.Collections.Generic;

namespace PistasModulares
{
    [Serializable]
    public struct OpcoesDaPrevia
    {
        public bool desativada;
        public float escurecimento, entrada, permanencia, transicao, escalaMaxima;

        public static OpcoesDaPrevia Padrao => new OpcoesDaPrevia
        {
            escurecimento = .65f, entrada = .5f, permanencia = 3.5f, transicao = .8f, escalaMaxima = 3.2f
        };

        public float Duracao => entrada + permanencia + transicao;

        // Preferências gravadas antes da inclusão da prévia podem chegar com todos os campos zerados.
        public OpcoesDaPrevia Validada()
        {
            var p = Padrao;
            p.desativada = desativada;
            if (escalaMaxima == 0 && entrada == 0 && permanencia == 0 && transicao == 0 && escurecimento == 0)
                return p;
            static float Limitar(float v, float padrao, float min, float max) =>
                float.IsNaN(v) || float.IsInfinity(v) ? padrao : Math.Max(min, Math.Min(max, v));
            p.escurecimento = Limitar(escurecimento, p.escurecimento, 0, .95f);
            p.entrada = Limitar(entrada, p.entrada, .1f, 5f);
            p.permanencia = Limitar(permanencia, p.permanencia, .1f, 15f);
            p.transicao = Limitar(transicao, p.transicao, .1f, 5f);
            p.escalaMaxima = Limitar(escalaMaxima, p.escalaMaxima, 1.25f, 5f);
            return p;
        }
    }

    [Serializable]
    public sealed class OpcoesDeEventos
    {
        public OpcoesDaPrevia previa = OpcoesDaPrevia.Padrao;
        public float entrada = 2.19f;
        public float retornos = 2.91f;
        public const float SubidaPadrao = 6f;
        public float subidaDoGrupo = SubidaPadrao;
        public bool retornoSimples;
        public float giro = 2.5f;
        public float revelacao = 2.28f;
        public int entradaManual; // zero = automática, 1..6 = ficha
        public int desativadas;
        public bool Ativa(int ficha) => ficha >= 1 && ficha <= 6 && (desativadas & (1 << (ficha - 1))) == 0;
        public void Ativar(int ficha, bool ligada)
        {
            if (ficha < 1 || ficha > 6) return;
            int bit = 1 << (ficha - 1);
            desativadas = ligada ? desativadas & ~bit : desativadas | bit;
        }

        public static float Tempo(float valor, float padrao) =>
            valor > 0f && !float.IsInfinity(valor) ? Math.Min(15f, Math.Max(.7f, valor)) : padrao;

        // Sorteio visual isolado. Nunca consome o gerador de quadros nem o de largadas.
        internal int Escolher(int semente, int etapa, Func<int, bool> pronta)
        {
            if (Ativa(entradaManual) && pronta(entradaManual)) return entradaManual;
            var disponiveis = new List<int>(6);
            for (int i = 1; i <= 6; i++)
                if (Ativa(i) && pronta(i)) disponiveis.Add(i);
            if (disponiveis.Count == 0) return 0; // cartela estática de segurança
            var visual = new Random(unchecked(semente ^ (etapa * 486187739)));
            return disponiveis[visual.Next(disponiveis.Count)];
        }
    }

    internal enum EstadoDoEvento { Futuro, Proximo, Atual, Concluido }

    // Só lê a sequência congelada. Não possui acesso ao planejador ou ao ranking.
    internal sealed class AgendaVisual
    {
        internal readonly struct Marco
        {
            internal readonly int Etapa;
            internal readonly bool Repescagem;
            internal Marco(int etapa, bool repescagem) { Etapa = etapa; Repescagem = repescagem; }
        }

        internal readonly List<Marco> Marcos = new List<Marco>(5);
        internal bool TemEspecial { get; }
        internal bool TemRepescagem { get; }
        internal int Concluido { get; private set; }
        private float? inicioDaSaida;

        internal AgendaVisual(Torneio.Quadro[] plano)
        {
            foreach (var q in plano)
            {
                if (!q.secondChance && !q.Especial) continue;
                Marcos.Add(new Marco(q.numero, q.secondChance));
                if (q.secondChance) TemRepescagem = true;
                else TemEspecial = true;
            }
        }

        internal EstadoDoEvento Estado(int numero, int atual)
        {
            if (numero <= Concluido || numero < atual) return EstadoDoEvento.Concluido;
            if (numero == atual) return EstadoDoEvento.Atual;
            return numero == atual + 1 ? EstadoDoEvento.Proximo : EstadoDoEvento.Futuro;
        }

        internal void Finalizar(int numero) => Concluido = numero;

        // A contagem começa no próximo quadro visível, depois do carregamento de cena.
        internal float Opacidade(float agora)
        {
            if (Marcos.Count == 0) return 0f;
            if (Concluido < Marcos[Marcos.Count - 1].Etapa) return 1f;
            inicioDaSaida ??= agora;
            float t = Math.Max(0f, Math.Min(1f, (agora - inicioDaSaida.Value - .32f) / .92f));
            return 1f - t * t * (3f - 2f * t);
        }
    }

    internal sealed class RodaElemental
    {
        internal static readonly string[] Nomes = { "FIRE", "WATER", "ICE", "LIGHTNING", "NATURE", "EARTH" };
        internal readonly int[] Setores = new int[6];
        internal readonly int Alvo;
        internal readonly int Escolhido;

        internal RodaElemental(string elemento, string[] disponiveis)
        {
            Escolhido = Array.IndexOf(Nomes, elemento);
            if (Escolhido < 0) throw new ArgumentException("Elemento inválido.", nameof(elemento));
            var opcoes = new List<int>(6);
            for (int i = 0; i < Nomes.Length; i++)
                if (i == Escolhido || (disponiveis != null && Array.IndexOf(disponiveis, Nomes[i]) >= 0))
                    opcoes.Add(i);
            Alvo = opcoes.IndexOf(Escolhido);
            for (int i = 0; i < 6; i++) Setores[i] = opcoes[i % opcoes.Count];
        }

        internal float Angulo(float progresso)
        {
            float restante = 1f - Math.Min(1f, Math.Max(0f, progresso));
            return 1080f * (1f - restante * restante * restante) - Alvo * 60f;
        }
    }
}
