using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed partial class ApresentadorDeEventos : IDisposable
    {
        private enum Fase { Pista, Preparando, Entrada, Roleta, Revelacao, Retornos, Previa }
        private readonly AgendaVisual agenda;
        private readonly OpcoesDaPrevia previa;
        private double tempoDaPrevia;
        private readonly OpcoesDeEventos opcoes;
        private readonly int semente;
        private readonly Action<string> efeito;
        private readonly PainelDeEventos painel;
        private Torneio.Quadro etapa;
        private RodaElemental roda;
        private Fase fase;
        private float inicio, duracao, escala;
        private int entrada;
        private double tempoDosRetornos;
        private float duracaoDaSubida;
        private bool falhaAoMostrarRetornos;
        private string avisoDeRetorno;
#if UNITY_EDITOR
        private bool desenhouRetorno;
        private string arquivoDeDiagnostico;
        // Arquivo pequeno por repescagem. Nunca grava dentro de OnGUI ou FixedUpdate.
        internal void Registrar(int numero, string ponto, bool iniciar = false)
        {
            string linha = $"[SC04] STAGE {numero} · {ponto}";
            Debug.Log(linha);
            try
            {
                if (iniciar)
                {
                    arquivoDeDiagnostico = null;
                    string raiz = System.IO.Path.GetDirectoryName(Application.dataPath);
                    if (string.IsNullOrEmpty(raiz)) return;
                    string pasta = System.IO.Path.Combine(raiz, "Logs");
                    System.IO.Directory.CreateDirectory(pasta);
                    arquivoDeDiagnostico = System.IO.Path.Combine(pasta, "Classic-SC04.log");
                    System.IO.File.WriteAllText(arquivoDeDiagnostico, linha + Environment.NewLine);
                }
                else if (arquivoDeDiagnostico != null)
                    System.IO.File.AppendAllText(arquivoDeDiagnostico, linha + Environment.NewLine);
            }
            catch (Exception) { arquivoDeDiagnostico = null; } // Diagnóstico opcional, inclusive com disco cheio.
        }
#endif
        private PulsoEsmeralda dark;
        private bool descartado;
        internal void AtualizarDark() => dark?.Atualizar();
        internal bool PodeLargar => !descartado && fase == Fase.Pista;
        internal bool AnimarGrupo => !descartado && !opcoes.retornoSimples;
        internal float ProgressoDaSubida => fase == Fase.Retornos && duracaoDaSubida > 0f
            ? (float)Math.Min(1d, tempoDosRetornos / duracaoDaSubida) : 1f;

        internal ApresentadorDeEventos(Torneio.Quadro[] plano, Torneio.Apresentacao config, int semente)
        {
            agenda = new AgendaVisual(plano);
            opcoes = config.eventos ?? new OpcoesDeEventos();
            previa = opcoes.previa.Validada();
            this.semente = semente;
            efeito = config.aoEfeitoDeEvento;
            painel = new PainelDeEventos(config.paleta);
            if (agenda.TemEspecial) painel.PrepararFundoDaRoleta(config);
            if (agenda.TemRepescagem && AnimarGrupo) painel.PrepararFiltroDoRetorno();
        }

        internal bool TemPrevia => !descartado && !previa.desativada && agenda.Marcos.Count != 0;

        // A abertura continua desenhada até Preparar assumir a faixa no primeiro STAGE.
        // O tempo avança uma vez por frame, inclusive se OnGUI receber vários Repaints.
        internal IEnumerator ApresentarPrevia()
        {
            if (!TemPrevia) yield break;
            fase = Fase.Previa;
            tempoDaPrevia = 0;
            float total = previa.Duracao;
            while (!descartado && tempoDaPrevia < total)
            {
                yield return null;
                if (descartado) yield break;
                float passo = Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;
                tempoDaPrevia += passo > 0f && !float.IsInfinity(passo) ? passo : 1f / 60f;
            }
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
        private float Decorrido => fase == Fase.Retornos ? (float)Math.Max(0d, tempoDosRetornos - duracaoDaSubida) :
            escala > 0f ? (Time.time - inicio) / escala : Time.unscaledTime - inicio;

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
            // Só guarda dados visuais. O desenho não consulta a cena nem o ranking.
            tempoDosRetornos = 0f;
            falhaAoMostrarRetornos = false;
            bool simples = opcoes.retornoSimples;
            if (!simples)
            {
                try { painel.PrepararRetornos(voltaram); }
                catch (Exception erro)
                {
                    simples = true;
                    Debug.LogWarning("[SC04] Usando retorno simples. " + erro.Message);
                }
            }
            if (simples)
            {
                var numeros = new string[voltaram.Count];
                for (int i = 0; i < voltaram.Count; i++) numeros[i] = "#" + voltaram[i].Numero.ToString("00");
                avisoDeRetorno = string.Join("   ", numeros);
            }
            // Um prazo para o movimento de todas, outro para ler os nomes no centro.
            duracaoDaSubida = simples ? 0f : OpcoesDeEventos.Tempo(opcoes.subidaDoGrupo, OpcoesDeEventos.SubidaPadrao);
            Iniciar(Fase.Retornos, OpcoesDeEventos.Tempo(opcoes.retornos, 2.91f), "BACK_IN_THE_RACE");
#if UNITY_EDITOR
            desenhouRetorno = false;
            bool registrouDesenho = false;
            Registrar(etapa.numero, simples ? "aviso simples preparado" : "retratos preparados");
#endif
            // Um passo por frame, independente de OnGUI e da escala do relógio da física.
            // O Recorder informa a duração de cada frame capturado, quando ativo.
            while (!descartado && !falhaAoMostrarRetornos && tempoDosRetornos < (double)duracaoDaSubida + duracao)
            {
                yield return null;
                if (descartado) yield break;
#if UNITY_EDITOR
                if (desenhouRetorno && !registrouDesenho)
                {
                    Registrar(etapa.numero, "primeiro desenho do retorno concluído");
                    registrouDesenho = true;
                }
#endif
                float passo = Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;
                tempoDosRetornos += passo > 0f && !float.IsInfinity(passo) ? passo : 1f / 60f;
            }
        }

        internal void Concluir()
        {
            agenda.Finalizar(etapa.numero);
            LimparEtapa();
        }

        private void LimparEtapa()
        {
            var efeitoEscuro = dark;
            dark = null;
            fase = Fase.Pista;
            roda = null;
            tempoDaPrevia = 0;
            tempoDosRetornos = 0f;
            duracaoDaSubida = 0f;
            avisoDeRetorno = null;
            painel.LimparRetornos();
            efeitoEscuro?.Dispose();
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
