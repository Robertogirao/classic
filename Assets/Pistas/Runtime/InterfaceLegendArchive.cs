using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoLegendArchive
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/LegendArchiveBackdrop");
            internal static readonly Texture2D Orbita = CriarForma("Legend Archive orbit", (x, y) =>
            {
                float raio = new Vector2(x - 0.5f, y - 0.5f).magnitude;
                float anelExterno = 0.027f - Mathf.Abs(raio - 0.385f);
                float anelInterno = 0.020f - Mathf.Abs(raio - 0.235f);
                return Mathf.Max(0.093f - raio, Mathf.Max(anelExterno, anelInterno));
            });
            internal static readonly Texture2D PontoNaOrbita = CriarForma("Legend Archive orbit marker", (x, y) =>
                0.090f - new Vector2(x - 0.807f, y - 0.259f).magnitude);
        }

        private static GUIStyle numeroDaEtapaDoLegendArchive;
        private static Color CianoDoLegendArchive => Color.Lerp(ZappyVisual.Blue, ZappyVisual.Yellow, 0.32f);

        private static void DesenharEtapaDoLegendArchive(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(173f, area.width), area.height);
            DesenharMolduraArredondada(placa, ZappyVisual.Surface, final ? CianoDoLegendArchive : Moldura, placa.height * 0.5f);
            DesenharOrbitaDoLegendArchive(new Rect(placa.x + 10f, placa.y + 4f, 21f, placa.height - 8f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            var legenda = new Rect(placa.x + 36f, placa.y, final ? placa.width - 44f : placa.width - 89f, placa.height);
            Rotulo(legenda, final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.Background);
            if (final)
                return;

            float divisoria = placa.xMax - 49f;
            Textura(new Rect(divisoria, placa.y + 6f, 1f, placa.height - 12f), Texture2D.whiteTexture, Moldura);
            numeroDaEtapaDoLegendArchive ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            Rotulo(new Rect(divisoria + 2f, placa.y, 40f, placa.height), etapa.ToString(),
                numeroDaEtapaDoLegendArchive, ZappyVisual.Telas.destaqueNoGrupo);
        }

        private static void DesenharOrbitaDoLegendArchive(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height);
            var icone = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            Textura(icone, ArteDoLegendArchive.Orbita, ZappyVisual.Telas.destaqueNoGrupo);
            Textura(icone, ArteDoLegendArchive.PontoNaOrbita, CianoDoLegendArchive);
        }
    }
}
