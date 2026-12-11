using UnityEngine;

namespace PistasModulares
{
    public sealed partial class Torneio
    {
        private static class ArteDaAbertura
        {
            internal static readonly Texture2D Contorno = Resources.Load<Texture2D>("Zappy/Entrada/ContornoDeVidro");
            internal static readonly Texture2D Reflexo = Resources.Load<Texture2D>("Zappy/Entrada/ReflexoDaEntrada");
        }

        private void DesenharBolinhaDaAbertura(ParticipanteDoTorneio participante, Rect celula, float progresso)
        {
            progresso = Mathf.Clamp01(progresso);
            float deslocamento = 1f - progresso;
            float chegada = 1f - deslocamento * deslocamento * deslocamento;
            float opacidade = Mathf.SmoothStep(0f, 1f, progresso / 0.72f);
            Rect area = RedimensionarNoCentro(celula, Mathf.Lerp(0.78f, 1f, chegada));
            area.y += (1f - chegada) * Mathf.Min(9f, celula.height * 0.085f);

            Color anterior = GUI.color;
            try
            {
                if (participante.Foto != null)
                {
                    GUI.color = PaletaDeCores.ComAlpha(Color.white, opacidade);
                    GUI.DrawTexture(RedimensionarNoCentro(area, ProporcaoDoRetrato),
                        participante.Foto.texture, ScaleMode.ScaleToFit, true);
                }
                else
                {
                    GUI.color = PaletaDeCores.ComAlpha(participante.Cor, opacidade);
                    GUI.DrawTexture(area, TexturaDaBolinhaDaAbertura(), ScaleMode.ScaleToFit, true);
                }

                if (ZappyVisual.UsaCourtsideLive)
                    InterfaceCourtsideLive.DesenharAro(area, InterfaceCourtsideLive.Ciano, opacidade);
                else if (ArteDaAbertura.Contorno != null)
                {
                    Color contorno = ZappyVisual.UsaHardwoodClassic || ZappyVisual.UsaOceanCup
                        || ZappyVisual.UsaPaineisClaros || ZappyVisual.UsaTrophyRoom
                        ? InterfaceComMoldura.CorDoAroDoRetrato : Color.white;
                    GUI.color = PaletaDeCores.ComAlpha(contorno, opacidade);
                    GUI.DrawTexture(area, ArteDaAbertura.Contorno, ScaleMode.ScaleToFit, true);
                }

                float brilho = Mathf.SmoothStep(0f, 1f, progresso / 0.29f) *
                    (1f - Mathf.SmoothStep(0f, 1f, (progresso - 0.44f) / 0.56f));
                if (ArteDaAbertura.Reflexo != null && brilho > 0f)
                {
                    GUI.color = PaletaDeCores.ComAlpha(Color.white, brilho * opacidade);
                    GUI.DrawTexture(RedimensionarNoCentro(area, 1.20f), ArteDaAbertura.Reflexo, ScaleMode.ScaleToFit, true);
                }
            }
            finally
            {
                GUI.color = anterior;
            }
        }
    }
}
