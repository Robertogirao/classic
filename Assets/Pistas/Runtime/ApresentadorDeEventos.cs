using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed partial class ApresentadorDeEventos : IDisposable
    {
        private enum Fase { Pista, Preparando, Entrada, Roleta, Revelacao, Retornos }
        private readonly AgendaVisual agenda;
        private readonly OpcoesDeEventos opcoes;
        private readonly int semente;
        private readonly Action<string> efeito;
        private readonly PainelDeEventos painel;
        private Torneio.Quadro etapa;
        private RodaElemental roda;
        private Fase fase;
        private float inicio, duracao, escala;
        private int entrada;
        private IReadOnlyList<ParticipanteDoTorneio> retornos;
        private PulsoEsmeralda dark;
        private bool descartado;
        internal void AtualizarDark() => dark?.Atualizar();
        internal bool PodeLargar => !descartado && fase == Fase.Pista;

        internal ApresentadorDeEventos(Torneio.Quadro[] plano, Torneio.Apresentacao config, int semente)
        {
            agenda = new AgendaVisual(plano);
            opcoes = config.eventos ?? new OpcoesDeEventos();
            this.semente = semente;
            efeito = config.aoEfeitoDeEvento;
            painel = new PainelDeEventos(config.paleta);
        }

        internal void Preparar(Torneio.Quadro quadro)
        {
            etapa = quadro;
            fase = quadro.secondChance || quadro.Especial ? Fase.Preparando : Fase.Pista;
            roda = quadro.Especial ? new RodaElemental(quadro.elemento, quadro.elementosDaRoleta) : null;
            if (quadro.secondChance)
                entrada = opcoes.Escolher(semente, quadro.numero, painel.EntradaPronta);
        }

        // Um relógio por apresentação, como na abertura. O tempo de carga da cena não entra na animação.
        private float Decorrido => escala > 0f ? (Time.time - inicio) / escala : Time.unscaledTime - inicio;

        private void Iniciar(Fase proxima, float segundos, string sinal)
        {
            fase = proxima;
            duracao = segundos;
            escala = Time.captureDeltaTime > 0f && Time.timeScale > 0f ? Time.timeScale : 0f;
            inicio = escala > 0f ? Time.time : Time.unscaledTime;
            try { efeito?.Invoke(sinal); }
            catch (Exception erro) { Debug.LogException(erro); }
        }

        internal IEnumerator Apresentar(Scene cena, Camera camera, TesteDaPista pista)
        {
            if (descartado) yield break;
            if (etapa.secondChance)
            {
                Iniciar(Fase.Entrada, OpcoesDeEventos.Tempo(opcoes.entrada, 2.19f), "SECOND_CHANCE");
                while (!descartado && Decorrido < duracao) yield return null;
                if (descartado) yield break;
                if (pista != null && pista.isActiveAndEnabled)
                    dark = new PulsoEsmeralda(cena, camera, pista, painel);
            }
            else
            {
                float giro = OpcoesDeEventos.Tempo(opcoes.giro, 2.5f);
                Iniciar(Fase.Roleta, giro + .32f, "WHEEL");
                while (!descartado && Decorrido < duracao) yield return null;
                if (descartado) yield break;
                Iniciar(Fase.Revelacao, OpcoesDeEventos.Tempo(opcoes.revelacao, 2.28f), etapa.elemento);
                while (!descartado && Decorrido < duracao) yield return null;
            }
            if (!descartado) fase = Fase.Pista;
        }

        internal IEnumerator ApresentarRetornos(IReadOnlyList<ParticipanteDoTorneio> voltaram)
        {
            if (descartado) yield break;
            retornos = voltaram;
            Iniciar(Fase.Retornos, OpcoesDeEventos.Tempo(opcoes.retornos, 2.91f), "BACK_IN_THE_RACE");
            while (!descartado && Decorrido < duracao) yield return null;
        }

        internal void Concluir()
        {
            agenda.Finalizar(etapa.numero);
            LimparEtapa();
        }

        private void LimparEtapa()
        {
            dark?.Dispose();
            dark = null;
            retornos = null;
            roda = null;
            fase = Fase.Pista;
        }

        public void Dispose()
        {
            if (descartado) return;
            descartado = true;
            LimparEtapa();
            painel.Dispose();
            etapa = null;
        }
    }
}
