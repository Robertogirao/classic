using System;
using UnityEngine;

namespace PistasModulares
{
    internal static class InterfaceGreatHall
    {
        private static class Arte
        {
            internal static readonly Texture2D Placa = CriarForma("Great Hall plate", (x, y) =>
                Mathf.Min(Mathf.Min(x + y, 1f - x + y), Mathf.Min(x + 1f - y, 2f - x - y)) - 0.12f);

            internal static readonly Texture2D Estandarte = CriarForma("Great Hall banner", (x, y) =>
                Mathf.Min(x, 1f - x) - Mathf.Max(0f, y - 0.71f) * 0.31f);

            internal static readonly Texture2D Brasao = CriarForma("Great Hall shield", (x, y) =>
                0.47f * (1f - Mathf.Pow(Mathf.Clamp01((y - 0.36f) / 0.64f), 1.7f)) - Mathf.Abs(x - 0.5f));

            internal static readonly Texture2D Arco = CriarForma("Great Hall arch", (x, y) =>
            {
                float curva = Mathf.Max(0f, 1f - y / 0.30f);
                return 0.5f * Mathf.Sqrt(1f - curva * curva) - Mathf.Abs(x - 0.5f);
            });

            internal static readonly Texture2D Arquitetura = Resources.Load<Texture2D>("Zappy/GreatHallArches");
        }

        private static class Fontes
        {
            internal static readonly Font Titulos = Font.CreateDynamicFontFromOSFont(
                new[] { "Georgia", "Liberation Serif", "Times New Roman", "DejaVu Serif" }, 26);
        }

        private static GUIStyle textoDaEtapa;
        private static GUIStyle numeroDaEtapa;
        private static GUIStyle totalClassificado;
        private static GUIStyle textoDaClassificacao;
        private static GUIStyle textoDoRanking;

        internal static Font FonteDosTitulos => Fontes.Titulos;
        internal static Color Moldura => Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.65f);

        internal static void DesenharEtapa(Rect area, int etapa, bool final)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            DesenharMoldura(area, ZappyVisual.Brand, final ? ZappyVisual.Yellow : Moldura, Arte.Estandarte);
            DesenharBrasao(new Rect(area.x + 9f, area.y + 4f, 21f, area.height - 8f));
            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            numeroDaEtapa ??= CriarRotulo(FonteDosTitulos, 25, TextAnchor.MiddleLeft);
            Rotulo(new Rect(area.x + 39f, area.y, area.width - 45f, area.height),
                final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (!final)
                Rotulo(new Rect(area.x + 101f, area.y - 1f, 60f, area.height), etapa.ToString(),
                    numeroDaEtapa, ZappyVisual.Yellow);
        }

        internal static void DesenharClassificacao(Rect area, int classificadas, int vagas)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            DesenharPainel(area, ZappyVisual.ScoreWell, Moldura);
            float divisoria = area.x + area.width * 0.47f;
            Textura(new Rect(divisoria, area.y + 6f, 1f, area.height - 12f), Texture2D.whiteTexture, Moldura);
            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Rotulo(new Rect(area.x + 10f, area.y, divisoria - area.x - 16f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, ZappyVisual.FinishGreen);
            Rotulo(new Rect(divisoria + 4f, area.y, area.xMax - divisoria - 12f, area.height),
                "QUALIFIED", textoDaClassificacao, ZappyVisual.White);
        }

        internal static void DesenharFaixaDoRanking(Rect area, bool terminou)
        {
            Textura(new Rect(area.x, area.y, area.width, 1.5f), Texture2D.whiteTexture,
                terminou ? ZappyVisual.Yellow : Moldura);
        }

        internal static void DesenharRotuloDaFaixa(Rect area)
        {
            if (Event.current.type != EventType.Repaint || area.width < 95f)
                return;

            textoDoRanking ??= CriarRotulo(ZappyVisual.SecondaryFont, 14, TextAnchor.MiddleLeft);
            Rotulo(area, "RANKING", textoDoRanking, ZappyVisual.Lavender);
        }

        internal static void DesenharColocacao(Rect area, int lugar, string rotulo, GUIStyle estilo)
        {
            float largura = Mathf.Min(46f, area.width);
            var etiqueta = new Rect(area.center.x - largura * 0.5f, area.y, largura, area.height);
            DesenharPainel(etiqueta, ZappyVisual.ScoreWell, Moldura);
            Rotulo(etiqueta, rotulo, estilo, lugar == 1 ? ZappyVisual.Yellow : ZappyVisual.White);
        }

        internal static void DesenharNumeroNaPista(Rect area, string numero, GUIStyle estilo)
        {
            var sombra = new Rect(area.x + 1f, area.y + 1f, area.width, area.height);
            Rotulo(sombra, numero, estilo, ZappyVisual.ScoreWell);
            Rotulo(area, numero, estilo, ZappyVisual.White);
        }

        internal static void DesenharCartao(Rect area, bool emDestaque = false, float opacidade = 1f) =>
            DesenharMoldura(area, emDestaque ? ZappyVisual.Brand : ZappyVisual.Surface,
                emDestaque ? ZappyVisual.Yellow : Moldura, Arte.Arco, opacidade);

        internal static void DesenharEtiqueta(Rect area, string rotulo, GUIStyle estilo, bool resultado = false)
        {
            DesenharMoldura(area, ZappyVisual.Brand, resultado ? ZappyVisual.Yellow : Moldura, Arte.Estandarte);
            Rotulo(area, rotulo.ToUpperInvariant(), estilo, resultado ? ZappyVisual.Yellow : ZappyVisual.Blue);
        }

        internal static void DesenharPainel(Rect area, Color fundo, Color borda, float opacidade = 1f) =>
            DesenharMoldura(area, fundo, borda, Arte.Placa, opacidade);

        internal static void DesenharBrasao(Rect area)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            DesenharMoldura(area, ZappyVisual.ScoreWell, ZappyVisual.Yellow, Arte.Brasao);
            Vector2 centro = new Vector2(area.center.x, area.y + area.height * 0.42f);
            float lado = Mathf.Min(area.width, area.height) * 0.28f;
            Matrix4x4 anterior = GUI.matrix;
            GUIUtility.RotateAroundPivot(45f, centro);
            Textura(new Rect(centro.x - lado * 0.5f, centro.y - lado * 0.5f, lado, lado),
                Texture2D.whiteTexture, ZappyVisual.Yellow);
            GUI.matrix = anterior;
        }

        internal static void DesenharOrnamentos(Rect area)
        {
            if (Arte.Arquitetura != null)
                Textura(area, Arte.Arquitetura, new Color(1f, 1f, 1f, 0.60f));
        }

        private static void DesenharMoldura(Rect area, Color fundo, Color borda, Texture2D forma, float opacidade = 1f)
        {
            if (Event.current.type != EventType.Repaint || area.width <= 0f || area.height <= 0f)
                return;

            float recuo = Mathf.Min(1.5f, Mathf.Min(area.width, area.height) * 0.17f);
            var interior = new Rect(area.x + recuo, area.y + recuo, area.width - 2f * recuo, area.height - 2f * recuo);
            Textura(area, forma, PaletaDeCores.ComAlpha(borda, borda.a * opacidade));
            Textura(interior, forma, PaletaDeCores.ComAlpha(fundo, fundo.a * opacidade));
        }

        private static void Textura(Rect area, Texture2D textura, Color cor)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color anterior = GUI.color;
            GUI.color = anterior * cor;
            GUI.DrawTexture(area, textura, ScaleMode.StretchToFill, true);
            GUI.color = anterior;
        }

        private static void Rotulo(Rect area, string texto, GUIStyle estilo, Color cor)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color anterior = estilo.normal.textColor;
            estilo.normal.textColor = cor;
            GUI.Label(area, texto, estilo);
            estilo.normal.textColor = anterior;
        }

        private static GUIStyle CriarRotulo(Font fonte, int tamanho, TextAnchor alinhamento)
        {
            var estilo = ZappyVisual.Style(GUI.skin.label, fonte, tamanho, Color.white, alinhamento);
            estilo.fontStyle = FontStyle.Bold;
            estilo.padding = new RectOffset();
            return estilo;
        }

        private static Texture2D CriarForma(string nome, Func<float, float, float> distanciaDaBorda)
        {
            const int lado = 80;
            var pixels = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float alpha = Mathf.Clamp01(distanciaDaBorda((x + 0.5f) / lado, 1f - (y + 0.5f) / lado) * lado + 0.5f);
                pixels[y * lado + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
            var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
            {
                name = nome,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            textura.SetPixels32(pixels);
            textura.Apply(false, true);
            return textura;
        }
    }
}
