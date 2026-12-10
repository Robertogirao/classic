using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoHardwood
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/HardwoodClassicBackdrop");
            internal static readonly Texture2D Bola = CriarForma("Hardwood Classic basketball", DistanciaDaBola);
            internal static readonly Texture2D Costuras = CriarForma("Hardwood Classic seams", (x, y) =>
            {
                float dx = Mathf.Abs(x - 0.5f);
                float dy = Mathf.Abs(y - 0.5f);
                float curva = Mathf.Abs(dx - (0.19f + 0.9f * dy * dy));
                return Mathf.Min(DistanciaDaBola(x, y), 0.030f - Mathf.Min(curva, Mathf.Min(dx, dy)));
            });
        }

        private static GUIStyle numeroDaEtapaDoHardwood;

        private static void DesenharEtapaDoHardwood(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(area.width, 172f), area.height);
            DesenharPlacaDoHardwood(placa, ZappyVisual.Brand, final);
            DesenharBolaDoHardwood(new Rect(placa.x + 9f, placa.y + 5f, 18f, placa.height - 10f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            numeroDaEtapaDoHardwood ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleLeft);
            Rotulo(new Rect(placa.x + 35f, placa.y, final ? placa.width - 42f : 56f, placa.height),
                final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (!final)
                Rotulo(new Rect(placa.x + 93f, placa.y, placa.width - 102f, placa.height),
                    etapa.ToString(), numeroDaEtapaDoHardwood, ZappyVisual.Yellow);
        }

        private static void DesenharClassificacaoDoHardwood(Rect area, int classificadas, int vagas)
        {
            DesenharPlacaDoHardwood(area, ZappyVisual.ScoreWell, vagas > 0 && classificadas == vagas);
            float divisoria = area.x + area.width * 0.48f;
            Textura(new Rect(divisoria, area.y + 6f, 1f, area.height - 12f), Texture2D.whiteTexture, Moldura);

            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Rotulo(new Rect(area.x + 7f, area.y, divisoria - area.x - 11f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, CorDoTextoDoPlacar);
            Rotulo(new Rect(divisoria + 5f, area.y, area.xMax - divisoria - 11f, area.height),
                "QUALIFIED", textoDaClassificacao, ZappyVisual.White);
        }

        private static void DesenharPlacaDoHardwood(Rect area, Color fundo, bool destaque = false)
        {
            Color borda = destaque ? ZappyVisual.Yellow : Moldura;
            DesenharMoldura(area, fundo, borda, Texture2D.whiteTexture);
            var interior = new Rect(area.x + 3f, area.y + 3f, area.width - 6f, area.height - 6f);
            DesenharMoldura(interior, fundo, Color.Lerp(fundo, borda, 0.24f), Texture2D.whiteTexture);
        }

        private static void DesenharEtiquetaDoHardwood(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            Color borda = resultado ? ZappyVisual.Yellow : Moldura;
            Textura(area, Texture2D.whiteTexture, Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Surface, 0.55f));
            Textura(new Rect(area.x, area.y, area.width, 1.5f), Texture2D.whiteTexture, borda);
            Textura(new Rect(area.x, area.yMax - 1.5f, area.width, 1.5f), Texture2D.whiteTexture, borda);
            Rotulo(area, rotulo.ToUpperInvariant(), estilo, resultado ? ZappyVisual.Yellow : ZappyVisual.Blue);
        }

        private static void DesenharBolaDoHardwood(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height);
            var bola = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            Textura(bola, ArteDoHardwood.Bola, ZappyVisual.Yellow);
            Textura(bola, ArteDoHardwood.Costuras, Color.Lerp(ZappyVisual.ScoreWell, Moldura, 0.28f));
        }

        private static float DistanciaDaBola(float x, float y)
        {
            float dx = x - 0.5f;
            float dy = y - 0.5f;
            return 0.48f - Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}
