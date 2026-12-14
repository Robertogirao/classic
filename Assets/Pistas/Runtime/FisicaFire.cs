using System;
using UnityEngine;

namespace PistasModulares
{
    [Serializable]
    public sealed class ErupcaoFire
    {
        [Range(.6f, 12f), Tooltip("Segundos entre dois avisos. Reserva o tempo necessário para o aviso e o jato.")]
        public float intervalo = 2.35f;
        public bool aleatoria;
        [Range(.15f, 2.5f)] public float aviso = .54f;
        [Range(.08f, .9f)] public float duracao = .26f;
        [Range(0, 10)] public float intensidade = 5.7f;
        [Range(.3f, 5)] public float raio = 2.3f;
        [Tooltip("Ângulo local, em graus. Zero aponta para cima, 90 para a esquerda.")]
        [Range(-180,180)] public float direcao;
        public bool radial = true;
    }

    [Serializable]
    public sealed class AjustesFire
    {
        [Header("Burn & Respawn • segundos")]
        public bool combustao = true;
        [Range(.25f, 10f)] public float tempoEmChamas = 3f;
        [Range(.08f, 1.5f)] public float explosao = .5f;
        [Range(0f, 3f)] public float espera = .5f;
        [Range(.25f, 8f)] public float protecao = 2f;
        [Range(.2f, 1.5f)] public float brilho = 1f;

        [Header("Blast • onda sem propagação de fogo")]
        public bool ondas = true;
        [Range(.3f, 5)] public float raio = 1.72f;
        [Range(0, 10)] public float intensidade = 4.3f;
        [Range(.4f, 4f), Tooltip("Expoente da queda da força. 1 = linear.")]
        public float atenuacao = 1.28f;
        [Header("Limites de todos os impulsos FIRE")]
        [Range(.1f, 10f), Tooltip("Variação máxima de velocidade somando todas as fontes no passo de física.")]
        public float impulsoMaximo = 6f;
        [Range(4, 24), Tooltip("Limita o efeito das forças FIRE. Não freia a queda natural.")]
        public float velocidadeMaxima = 13f;

        [Header("Erupções e emissores")]
        public bool erupcoes = true;
        public ErupcaoFire padrao = new ErupcaoFire();
        public bool disparos = true;
        [Range(1, 48)] public int limiteDeProjeteis = 16;
        public bool vortices = true;

        [Header("Segurança • igual para todo o elenco")]
        [Range(3, 90), Tooltip("Após esse tempo, enfraquece as forças e espaça as ativações.")]
        public float aliviarApos = 12f;
        [Range(1, 20), Tooltip("Ao terminar a redução, nenhum perigo inicia nova combustão. As já iniciadas completam o ciclo.")]
        public float duracaoDoAlivio = 5f;
        [Range(4, 20), Tooltip("Segundos sem avançar para baixo antes de pedir retorno à largada. Não concede vaga.")]
        public float retornoSemProgresso = 7f;

        internal float Atividade(float t) => 1f - Mathf.SmoothStep(0, 1,
            (t - Mathf.Clamp(aliviarApos, 3, 90)) / Mathf.Clamp(duracaoDoAlivio, 1, 20));

        // Janelas comuns a todos. A fase de repouso cresce até que o fogo se apague.
        internal bool PodeAcender(float t, float atividade) => combustao && atividade > 0f &&
            (atividade >= 1f || Mathf.Repeat(t - aliviarApos, 1f) < atividade);

        internal Vector2 Onda(Vector2 afastamento)
        {
            float d = afastamento.magnitude;
            float r = Mathf.Clamp(raio, .3f, 5f);
            if (!ondas || d >= r) return default;
            float forca = Mathf.Clamp(intensidade, 0, 10) * Mathf.Pow(1f - d / r, Mathf.Clamp(atenuacao, .4f, 4f));
            return (d > .0001f ? afastamento / d : Vector2.up) * forca;
        }

        internal Vector2 Velocidade(Vector2 atual, Vector2 delta)
        {
            delta = Vector2.ClampMagnitude(delta, Mathf.Clamp(impulsoMaximo, .1f, 10f));
            float teto = Mathf.Max(atual.magnitude, Mathf.Clamp(velocidadeMaxima, 4, 24));
            return Vector2.ClampMagnitude(atual + delta, teto);
        }
    }

    internal enum EstadoFire { Normal, EmChamas, Explodindo, Aguardando, Protegida, Encerrada }

    // Um registro por índice da formação, independente de nome, imagem, número ou massa.
    internal struct CicloFire
    {
        internal EstadoFire estado;
        internal float inicio, fim;
        internal bool pediu;
        internal bool Oculta => estado == EstadoFire.Explodindo || estado == EstadoFire.Aguardando;
        internal float Progresso(float tempo) => Mathf.Clamp01((tempo - inicio) / Mathf.Max(.001f, fim - inicio));
        private void Mudar(EstadoFire novo, float t, float duracao)
        {
            estado = novo;
            inicio = t;
            fim = t + duracao;
            pediu = false;
        }

        internal void Acender(float t, float duracao)
        {
            if (estado == EstadoFire.Normal)
                Mudar(EstadoFire.EmChamas, t, Mathf.Clamp(duracao, .25f, 10f));
        }

        internal bool Avancar(float t, AjustesFire cfg)
        {
            if (t < fim) return false;
            switch (estado)
            {
                case EstadoFire.EmChamas:
                    Mudar(EstadoFire.Explodindo, t, Mathf.Clamp(cfg.explosao, .08f, 1.5f));
                    return true; // apenas na borda da explosão
                case EstadoFire.Explodindo:
                    Mudar(EstadoFire.Aguardando, t, Mathf.Clamp(cfg.espera, 0f, 3f));
                    break;
                case EstadoFire.Protegida:
                    Mudar(EstadoFire.Normal, t, 0f);
                    break;
            }
            return false;
        }

        internal bool PedirUmaVez(float t)
        {
            if (estado != EstadoFire.Aguardando || pediu || t < fim) return false;
            pediu = true;
            return true;
        }

        internal void Recolocada(float t, float duracao)
        {
            if (estado == EstadoFire.Aguardando && pediu)
                Mudar(EstadoFire.Protegida, t, Mathf.Clamp(duracao, .25f, 8f));
        }

        internal void Fechar() => Mudar(EstadoFire.Encerrada, 0f, 0f);
    }

    // Não consome o sorteio do torneio, da largada ou das animações.
    internal sealed class RelogioFire
    {
        private readonly System.Random sorteio;
        private float proximo, disparo, fim;
        internal bool Ativa { get; private set; }
        internal float Aviso { get; private set; }
        internal int Pulso { get; private set; }

        internal RelogioFire(int semente, float atraso)
        {
            sorteio = new System.Random(semente);
            proximo = Mathf.Max(0, atraso);
            disparo = float.PositiveInfinity;
        }

        internal void Passo(float t, float atividade, float intervalo, float aviso, float duracao, bool irregular)
        {
            Aviso = 0;
            Ativa = false;
            if (atividade <= 0f) return;
            aviso = Mathf.Clamp(aviso, .15f, 2.5f);
            duracao = Mathf.Clamp(duracao, .08f, .9f);
            if (t >= proximo && float.IsPositiveInfinity(disparo))
            {
                disparo = t + aviso;
                fim = disparo + duracao;
                float fator = irregular ? .72f + .56f * (float)sorteio.NextDouble() : 1f;
                proximo = t + Mathf.Max(aviso + duracao + .08f, intervalo * fator / Mathf.Max(.16f, atividade));
            }
            if (float.IsPositiveInfinity(disparo)) return;
            if (t < disparo)
            {
                Aviso = Mathf.Clamp01(1f - (disparo - t) / aviso);
                return;
            }
            if (t >= fim)
            {
                disparo = float.PositiveInfinity;
                return;
            }
            if (Pulso == 0 || ultimo != disparo)
            {
                Pulso++;
                ultimo = disparo;
            }
            Ativa = true;
        }
        private float ultimo = -1f;
    }
}
