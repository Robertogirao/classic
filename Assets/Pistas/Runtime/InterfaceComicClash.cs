using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private const string MarcaOriginalDoComicClash = "Marvel vs DC";

        private static class ArteDoComicClash
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/ComicClashBackdrop");
            internal static readonly Texture2D Raio = Resources.Load<Texture2D>("Zappy/ComicClashBolt");
        }

        private static GUIStyle numeroDaEtapaDoComicClash;
        private static GUIStyle marcaDoComicClash;

        private static void DesenharEtapaDoComicClash(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(area.width, 161f), area.height);
            DesenharQuadroDoComicClash(placa, ZappyVisual.Brand, Moldura, Moldura);
            DesenharRaioDoComicClash(new Rect(placa.x + 8f, placa.y + 6f, 17f, placa.height - 12f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            float esquerda = placa.x + 33f;
            if (final)
            {
                Rotulo(new Rect(esquerda, placa.y, placa.xMax - esquerda - 4f, placa.height),
                    "FINAL STAGE", textoDaEtapa, ZappyVisual.White);
                return;
            }

            var numero = new Rect(placa.xMax - 49f, placa.y, 49f, placa.height);
            DesenharMoldura(numero, ZappyVisual.Yellow, Moldura, Texture2D.whiteTexture);
            numeroDaEtapaDoComicClash ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            Rotulo(new Rect(esquerda, placa.y, numero.x - esquerda - 6f, placa.height),
                "STAGE", textoDaEtapa, ZappyVisual.White);
            Rotulo(numero, etapa.ToString(), numeroDaEtapaDoComicClash, ZappyVisual.Background);
        }

        private static void DesenharClassificacaoDoComicClash(Rect area, int classificadas, int vagas)
        {
            bool completo = vagas > 0 && classificadas == vagas;
            DesenharQuadroDoComicClash(area, completo ? ZappyVisual.Yellow : ZappyVisual.Surface, Moldura, Moldura);
            float larguraDoNumero = Mathf.Floor(area.width * 0.51f);
            var faixa = new Rect(area.x + larguraDoNumero, area.y, area.width - larguraDoNumero, area.height);
            DesenharMoldura(faixa, ZappyVisual.Blue, Moldura, Texture2D.whiteTexture);

            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Rotulo(new Rect(area.x + 5f, area.y, larguraDoNumero - 10f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, ZappyVisual.Blue);
            Rotulo(faixa, "QUALIFIED", textoDaClassificacao, ZappyVisual.White);
        }

        internal static void DesenharMarcaDoComicClash(Rect area, GUIStyle estilo = null)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (estilo == null)
            {
                marcaDoComicClash ??= CriarRotulo(ZappyVisual.HeadingFont, 26, TextAnchor.MiddleCenter);
                estilo = marcaDoComicClash;
            }

            string marca = ZappyVisual.Telas.NomeDoCanal;
            if (marca == MarcaOriginalDoComicClash)
            {
                string vermelho = ColorUtility.ToHtmlStringRGB(ZappyVisual.Brand);
                string azul = ColorUtility.ToHtmlStringRGB(ZappyVisual.Blue);
                RotuloDoComicClash(area, $"<color=#{vermelho}>Marvel</color> vs <color=#{azul}>DC</color>",
                    estilo, ZappyVisual.Background, comCores: true);
            }
            else
            {
                RotuloDoComicClash(area, marca, estilo, ZappyVisual.Background);
            }
        }

        private static void DesenharEtiquetaDoComicClash(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            DesenharQuadroDoComicClash(area, ZappyVisual.Background, resultado ? ZappyVisual.Yellow : Moldura,
                resultado ? ZappyVisual.Blue : ZappyVisual.Brand);
            string texto = rotulo.ToUpperInvariant();
            int espaco = texto.IndexOf(' ');
            string prefixo = espaco > 0 ? texto.Substring(0, espaco) : null;
            if (int.TryParse(prefixo, out _))
            {
                string amarelo = ColorUtility.ToHtmlStringRGB(ZappyVisual.Yellow);
                RotuloDoComicClash(area, $"<color=#{amarelo}>{prefixo}</color>{texto.Substring(espaco)}",
                    estilo, ZappyVisual.White, comCores: true);
            }
            else
            {
                RotuloDoComicClash(area, texto, estilo, resultado ? ZappyVisual.Yellow : ZappyVisual.White);
            }
        }

        private static void RotuloDoComicClash(Rect area, string texto, GUIStyle estilo, Color cor, bool comCores = false)
        {
            FontStyle estiloAnterior = estilo.fontStyle;
            bool coresAnteriores = estilo.richText;
            try
            {
                estilo.fontStyle = FontStyle.BoldAndItalic;
                estilo.richText = comCores;
                Rotulo(area, texto, estilo, cor);
            }
            finally
            {
                estilo.fontStyle = estiloAnterior;
                estilo.richText = coresAnteriores;
            }
        }

        private static void DesenharQuadroDoComicClash(Rect area, Color fundo, Color borda, Color sombra, float opacidade = 1f)
        {
            if (Event.current.type != EventType.Repaint || area.width <= 0f || area.height <= 0f)
                return;

            var deslocada = new Rect(area.x + 2.5f, area.y + 2.5f, area.width, area.height);
            Textura(deslocada, Texture2D.whiteTexture, PaletaDeCores.ComAlpha(sombra, sombra.a * opacidade));
            DesenharMoldura(area, fundo, borda, Texture2D.whiteTexture, opacidade);
        }

        private static void DesenharEmblemaDoComicClash(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height) - 4f;
            var quadro = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            DesenharQuadroDoComicClash(quadro, ZappyVisual.Brand, Moldura, Moldura);
            float margem = lado * 0.19f;
            DesenharRaioDoComicClash(new Rect(quadro.x + margem, quadro.y + margem, lado - 2f * margem, lado - 2f * margem));
        }

        private static void DesenharRaioDoComicClash(Rect area)
        {
            Texture2D raio = ArteDoComicClash.Raio;
            if (raio == null)
                return;

            float lado = Mathf.Min(area.width, area.height);
            Textura(new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado), raio, ZappyVisual.Yellow);
        }
    }
}
