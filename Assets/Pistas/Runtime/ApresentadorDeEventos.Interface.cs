using UnityEngine;

namespace PistasModulares
{
    internal sealed partial class ApresentadorDeEventos
    {
        private bool Visivel => !descartado && etapa != null && Event.current.type == EventType.Repaint;

        internal void DesenharPrevia(Rect tela, Rect contador, int primeiraEtapa)
        {
            if (!descartado && fase == Fase.Previa && Event.current.type == EventType.Repaint)
                painel.PreviaDaFaixa(tela, contador, agenda, primeiraEtapa, Time.unscaledTime, previa, (float)tempoDaPrevia);
        }

        internal void DesenharFaixa(Rect contador)
        {
            if (Visivel) painel.Faixa(contador, agenda, etapa.numero, Time.unscaledTime);
        }

        internal void DesenharMoldura(float largura, float altura)
        {
            if (Visivel && dark != null)
                painel.Moldura(largura, altura, Time.unscaledTime);
        }

        // Preparando também cobre um eventual frame entre a carga da cena e o início do giro.
        internal bool CobrirPista => !descartado && roda != null &&
            (fase == Fase.Preparando || fase == Fase.Roleta || fase == Fase.Revelacao);

        internal void DesenharFundoDaRoleta(float largura, float altura)
        {
            if (Visivel && CobrirPista)
                painel.FundoDaRoleta(new Rect(0, 0, largura, altura), fase == Fase.Revelacao ? Decorrido : 0f, duracao);
        }

        internal void DesenharApresentacao(float largura, float altura, Rect[] origens = null)
        {
            if (!Visivel || fase == Fase.Pista || fase == Fase.Preparando) return;
            var area = new Rect(0, 0, largura, altura);
            float t = Mathf.Clamp(Decorrido, 0, duracao);
            switch (fase)
            {
                case Fase.Entrada:
                    painel.Entrada(area, entrada, etapa.largada, etapa.vagas, t / duracao);
                    break;
                case Fase.Retornos:
                    if (falhaAoMostrarRetornos) break;
                    try
                    {
                        if (avisoDeRetorno != null) painel.RetornoSimples(area, avisoDeRetorno);
                        else painel.Retornos(area, t / duracao, origens, ProgressoDaSubida);
#if UNITY_EDITOR
                        if (t > 0f || ProgressoDaSubida > 0f) desenhouRetorno = true;
#endif
                    }
                    catch (System.Exception erro) when (!(erro is ExitGUIException))
                    {
                        // Um recurso inválido não pode travar a progressão ou encher o log a cada Repaint.
                        falhaAoMostrarRetornos = true;
                        Debug.LogWarning("[SC04] Falha no desenho de retorno. " + erro.Message);
                    }
                    break;
                case Fase.Roleta:
                    painel.Roleta(area, roda, t, duracao - .32f);
                    break;
                case Fase.Revelacao:
                    painel.Revelar(area, roda, t / duracao, etapa.largada, etapa.vagas);
                    break;
            }
        }
    }
}
