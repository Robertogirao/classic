using System;
using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoAtlas
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/MatchdayAtlasBackdrop");
            internal static readonly Font Titulos = Font.CreateDynamicFontFromOSFont(
                new[] { "Georgia", "Liberation Serif", "Times New Roman", "DejaVu Serif" }, 26);
            internal static readonly Texture2D Flamula = CriarForma("Matchday Atlas pennant", (x, y) =>
            {
                float mastro = Mathf.Min(Mathf.Min(x - 0.10f, 0.20f - x), Mathf.Min(y - 0.11f, 0.91f - y));
                float tecido = Mathf.Min(Mathf.Min(x - 0.18f, 0.88f - x),
                    Mathf.Min(y - 0.11f, 0.56f + 0.34f * Mathf.Abs(x - 0.53f) - y));
                return Mathf.Max(mastro, tecido);
            });
        }

        private static GUIStyle legendaDaEtapaDoAtlas;
        private static GUIStyle numeroDaEtapaDoAtlas;
        private static GUIStyle totalDoAtlas;
        private static GUIStyle legendaDaClassificacaoDoAtlas;
        private static GUIStyle marcaDoAtlas;

        internal static Font FonteDosTitulosDoAtlas => ArteDoAtlas.Titulos;
        private static Color TerracotaDoAtlas => ZappyVisual.Telas.destaqueNoGrupo;

        private static void DesenharEtapaDoAtlas(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(area.width, 154f), area.height + 6f);
            DesenharMolduraArredondada(placa, ZappyVisual.Brand, final ? ZappyVisual.Yellow : Moldura, 4f);
            DesenharFlamulaDoAtlas(new Rect(placa.x + 9f, placa.y, 21f, placa.height),
                Color.Lerp(ZappyVisual.White, ZappyVisual.Blue, 0.24f));

            const float larguraDoNumero = 42f;
            float xDoNumero = placa.xMax - larguraDoNumero - 2f;
            float xDaLegenda = placa.x + 35f;
            float limiteDaLegenda = final ? placa.xMax - 5f : xDoNumero - 3f;
            var legenda = new Rect(xDaLegenda, placa.y, limiteDaLegenda - xDaLegenda, placa.height - 2f);
            legendaDaEtapaDoAtlas ??= CriarRotulo(ZappyVisual.SecondaryFont, 14, TextAnchor.MiddleLeft);
            Rotulo(legenda, final ? "FINAL STAGE" : "STAGE", legendaDaEtapaDoAtlas,
                final ? ZappyVisual.Yellow : ZappyVisual.White);

            if (!final)
            {
                var faixa = new Rect(xDoNumero, placa.y + 2f, larguraDoNumero, placa.height - 5f);
                Textura(faixa, Texture2D.whiteTexture, ZappyVisual.ScoreWell);
                numeroDaEtapaDoAtlas ??= CriarRotulo(ZappyVisual.ScoreFont, 21, TextAnchor.MiddleCenter);
                Rotulo(faixa, etapa.ToString(), numeroDaEtapaDoAtlas, TerracotaDoAtlas);
            }
            DesenharFileteInferior(placa, final ? ZappyVisual.Yellow : TerracotaDoAtlas);
        }

        private static void DesenharClassificacaoDoAtlas(Rect area, int classificadas, int vagas)
        {
            float largura = Mathf.Min(area.width, 157f);
            var placa = new Rect(area.xMax - largura, area.y, largura, area.height + 14f);
            bool completo = vagas > 0 && classificadas == vagas;
            Color papel = completo ? Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Yellow, 0.50f) : ZappyVisual.ScoreWell;
            DesenharMolduraArredondada(placa, papel, Moldura, 4f);
            Textura(new Rect(placa.xMax - 5f, placa.y + 4f, 2f, placa.height - 8f), Texture2D.whiteTexture,
                completo ? ZappyVisual.Blue : TerracotaDoAtlas);

            totalDoAtlas ??= CriarRotulo(ZappyVisual.ScoreFont, 24, TextAnchor.MiddleRight);
            legendaDaClassificacaoDoAtlas ??= CriarRotulo(ZappyVisual.SecondaryFont, 11, TextAnchor.MiddleRight);
            Rotulo(new Rect(placa.x + 6f, placa.y + 2f, largura - 18f, 26f),
                $"{classificadas}/{vagas}", totalDoAtlas, ZappyVisual.Blue);
            Rotulo(new Rect(placa.x + 6f, placa.y + 28f, largura - 18f, 13f),
                "QUALIFIED", legendaDaClassificacaoDoAtlas, ZappyVisual.Background);
        }

        private static void DesenharColocacaoDoAtlas(Rect area, int lugar, string rotulo, GUIStyle estilo)
        {
            bool primeiro = lugar == 1;
            DesenharMolduraArredondada(area, primeiro ? ZappyVisual.ScoreWell : ZappyVisual.Brand,
                primeiro ? ZappyVisual.Yellow : Moldura, 3f);
            Rotulo(area, rotulo.ToUpperInvariant(), estilo, primeiro ? TerracotaDoAtlas : ZappyVisual.White);
        }

        private static void DesenharCartaoDoAtlas(Rect area, bool emDestaque, float opacidade)
        {
            Color papel = Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, emDestaque ? 0.37f : 0.12f);
            DesenharMolduraArredondada(area, papel, emDestaque ? TerracotaDoAtlas : Moldura, 5f, opacidade);
            DesenharFileteInferior(area, emDestaque ? TerracotaDoAtlas : Color.Lerp(TerracotaDoAtlas, papel, 0.48f), opacidade);
        }

        private static void DesenharEtiquetaDoAtlas(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            Color papel = resultado ? Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Yellow, 0.48f) : ZappyVisual.ScoreWell;
            DesenharMolduraArredondada(area, papel, Moldura, 5f);
            DesenharFileteInferior(area, resultado ? ZappyVisual.Blue : TerracotaDoAtlas);
            RotuloComNumeroEmDestaque(area, rotulo.ToUpperInvariant(), estilo, ZappyVisual.Background, TerracotaDoAtlas);
        }

        private static void DesenharEmblemaDoAtlas(Rect area)
        {
            DesenharMolduraArredondada(area, ZappyVisual.Brand, Moldura, 4f);
            DesenharFileteInferior(area, TerracotaDoAtlas);
            DesenharFlamulaDoAtlas(new Rect(area.x + 4f, area.y + 4f, area.width - 8f, area.height - 8f), ZappyVisual.White);
        }

        private static void DesenharFlamulaDoAtlas(Rect area, Color cor)
        {
            float lado = Mathf.Min(area.width, area.height);
            var icone = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            Textura(icone, ArteDoAtlas.Flamula, cor);
        }

        private static void DesenharMarcaDoAtlas(Rect area, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            estilo ??= marcaDoAtlas ??= CriarRotulo(ZappyVisual.HeadingFont, 27, TextAnchor.MiddleCenter);
            string marca = ZappyVisual.Telas.NomeDoCanal;
            int tamanho = estilo.fontSize;
            float largura = estilo.CalcSize(new GUIContent(marca)).x;
            if (largura > area.width)
                estilo.fontSize = Mathf.Max(8, Mathf.FloorToInt(tamanho * area.width / largura));
            try
            {
                int inicioDoNumero = marca.StartsWith("All ", StringComparison.Ordinal) ? 4 : 0;
                RotuloComNumeroEmDestaque(area, marca, estilo, ZappyVisual.Background, TerracotaDoAtlas, inicioDoNumero);
            }
            finally
            {
                estilo.fontSize = tamanho;
            }
        }
    }
}
