using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoDerby
        {
            internal static readonly Texture2D Estandarte = CriarForma("Derby Night stage", (x, y) =>
                1f - x - Mathf.Max(0f, y - 0.62f) * 0.27f);

            internal static readonly Texture2D Cartao = CriarForma("Derby Night frame", (x, y) =>
                Mathf.Min(DistanciaDoCanto(1f - x, y, 0.16f), DistanciaDoCanto(x, 1f - y, 0.16f)));

            internal static readonly Texture2D Etiqueta = CriarForma("Derby Night title", (x, y) =>
                Mathf.Min(x + y, 2f - x - y) - 0.11f);

            internal static readonly Texture2D Campo = Resources.Load<Texture2D>("Zappy/DerbyNightPitch");
        }

        private static GUIStyle numeroDaEtapaDoDerby;
        private static GUIStyle totalDoDerby;
        private static GUIStyle qualificadasDoDerby;

        private static void DesenharEtapaDoDerby(Rect area, int etapa, bool final)
        {
            Color destaque = final ? ZappyVisual.Yellow : Moldura;
            DesenharMoldura(area, ZappyVisual.Brand, destaque, ArteDoDerby.Estandarte);
            Textura(new Rect(area.x, area.y, 2.5f, area.height), Texture2D.whiteTexture, destaque);
            DesenharLosangoDoDerby(new Rect(area.x + 9f, area.y + 4f, 21f, area.height - 8f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            numeroDaEtapaDoDerby ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleLeft);
            Rotulo(new Rect(area.x + 39f, area.y, area.width - 45f, area.height),
                final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (!final)
                Rotulo(new Rect(area.x + 101f, area.y, 60f, area.height),
                    etapa.ToString(), numeroDaEtapaDoDerby, ZappyVisual.Yellow);
        }

        private static void DesenharClassificacaoDoDerby(Rect area, int classificadas, int vagas)
        {
            float largura = Mathf.Min(area.width, 166f);
            var placa = new Rect(area.xMax - largura, area.y, largura, Mathf.Max(area.height, 40f));
            DesenharPlacaDoDerby(placa);

            totalDoDerby ??= CriarRotulo(ZappyVisual.ScoreFont, 20, TextAnchor.MiddleRight);
            qualificadasDoDerby ??= CriarRotulo(ZappyVisual.SecondaryFont, 12, TextAnchor.MiddleRight);
            Rotulo(new Rect(placa.x + 8f, placa.y + 1.5f, placa.width - 18f, 22f),
                $"{classificadas}/{vagas}", totalDoDerby, CorDoTextoDoPlacar);
            Rotulo(new Rect(placa.x + 8f, placa.y + 24.5f, placa.width - 18f, 14f),
                "QUALIFIED", qualificadasDoDerby, ZappyVisual.Lavender);
        }

        private static void DesenharPlacaDoDerby(Rect area)
        {
            Textura(area, Texture2D.whiteTexture, ZappyVisual.ScoreWell);
            Textura(new Rect(area.x, area.y, area.width, 1.5f), Texture2D.whiteTexture, Moldura);
            Textura(new Rect(area.x, area.y, 1.5f, area.height), Texture2D.whiteTexture, Moldura);
            Textura(new Rect(area.xMax - 2f, area.y, 2f, area.height), Texture2D.whiteTexture, ZappyVisual.Yellow);
        }

        private static void DesenharLosangoDoDerby(Rect area)
        {
            Vector2 centro = area.center;
            float lado = Mathf.Min(area.width, area.height) * 0.59f;
            Matrix4x4 anterior = GUI.matrix;
            GUIUtility.RotateAroundPivot(45f, centro);
            try
            {
                Textura(new Rect(centro.x - lado * 0.5f, centro.y - lado * 0.5f, lado, lado),
                    Texture2D.whiteTexture, Moldura);
                Textura(new Rect(centro.x - lado * 0.4f, centro.y - lado * 0.4f, lado * 0.8f, lado * 0.8f),
                    Texture2D.whiteTexture, ZappyVisual.ScoreWell);
                Textura(new Rect(centro.x - lado * 0.24f, centro.y - lado * 0.24f, lado * 0.48f, lado * 0.48f),
                    Texture2D.whiteTexture, ZappyVisual.Lavender);
            }
            finally
            {
                GUI.matrix = anterior;
            }
        }
    }
}
