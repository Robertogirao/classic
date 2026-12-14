using UnityEngine;

namespace PistasModulares
{
    internal sealed partial class ApresentadorDeEventos
    {
        private bool Visivel => !descartado && etapa != null && Event.current.type == EventType.Repaint;

        internal void DesenharFaixa(Rect contador)
        {
            if (Visivel) painel.Faixa(contador, agenda, etapa.numero, Time.unscaledTime);
        }

        internal void DesenharMoldura(float largura, float altura)
        {
            if (Visivel && dark != null)
                painel.Moldura(largura, altura, Time.unscaledTime);
        }

        internal void DesenharApresentacao(float largura, float altura)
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
                    painel.Retornos(area, retornos, t / duracao);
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
