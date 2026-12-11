using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoOcean
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/OceanCupBackdrop");
            internal static readonly Texture2D Faixa = CriarFaixaDoOcean();
            internal static readonly Texture2D Globo = CriarForma("Ocean Cup globe", (x, y) =>
            {
                float dx = x - 0.5f;
                float dy = y - 0.5f;
                float raio = Mathf.Sqrt(dx * dx + dy * dy);
                float elipse = Mathf.Sqrt(dx * dx + dy * dy * 0.23f);
                float contorno = 0.024f - Mathf.Abs(raio - 0.438f);
                float meridiano = 0.018f - Mathf.Abs(elipse - 0.210f);
                float equador = 0.014f - Mathf.Abs(dy);
                return Mathf.Min(0.465f - raio, Mathf.Max(contorno, Mathf.Max(meridiano, equador)));
            });
        }

        private static GUIStyle numeroDaEtapaDoOcean;

        private static void DesenharEtapaDoOcean(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(area.width, 174f), area.height);
            DesenharPainelDoOcean(placa, ZappyVisual.Brand, final ? ZappyVisual.Yellow : Moldura, placa.height * 0.5f);
            DesenharGloboDoOcean(new Rect(placa.x + 9f, placa.y + 5f, 19f, placa.height - 10f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            numeroDaEtapaDoOcean ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleLeft);
            Rotulo(new Rect(placa.x + 35f, placa.y, final ? placa.width - 45f : 57f, placa.height),
                final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (!final)
                Rotulo(new Rect(placa.x + 96f, placa.y, placa.width - 106f, placa.height),
                    etapa.ToString(), numeroDaEtapaDoOcean, ZappyVisual.Yellow);
        }

        private static void DesenharClassificacaoDoOcean(Rect area, int classificadas, int vagas)
        {
            DesenharPlacarDoOcean(area, vagas > 0 && classificadas == vagas);
            float divisoria = area.x + area.width * 0.48f;
            Textura(new Rect(divisoria, area.y + 6f, 1f, area.height - 12f), Texture2D.whiteTexture, Moldura);

            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Rotulo(new Rect(area.x + 7f, area.y, divisoria - area.x - 11f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, CorDoTextoDoPlacar);
            Rotulo(new Rect(divisoria + 5f, area.y, area.xMax - divisoria - 13f, area.height),
                "QUALIFIED", textoDaClassificacao, ZappyVisual.White);
        }

        private static void DesenharPlacarDoOcean(Rect area, bool completo = false)
        {
            DesenharPainelDoOcean(area, ZappyVisual.ScoreWell, completo ? ZappyVisual.Yellow : Moldura, 9f);
            if (area.height > 10f)
                Textura(new Rect(area.x + 3f, area.y + 4f, 1.5f, area.height - 8f), Texture2D.whiteTexture, ZappyVisual.Yellow);
        }

        private static void DesenharEtiquetaDoOcean(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            DesenharPainelDoOcean(area, ZappyVisual.ScoreWell,
                resultado ? ZappyVisual.Yellow : Moldura, area.height * 0.5f);
            string texto = rotulo.ToUpperInvariant();
            int separador = texto.IndexOf(' ');
            string total = separador > 0 ? texto.Substring(0, separador) : null;
            if (int.TryParse(total, out _))
            {
                bool richText = estilo.richText;
                estilo.richText = true;
                try
                {
                    string cor = ColorUtility.ToHtmlStringRGB(ZappyVisual.Yellow);
                    Rotulo(area, $"<color=#{cor}>{total}</color>{texto.Substring(separador)}", estilo, ZappyVisual.White);
                }
                finally
                {
                    estilo.richText = richText;
                }
            }
            else
                Rotulo(area, texto, estilo, resultado ? ZappyVisual.Yellow : ZappyVisual.White);
        }

        private static void DesenharPainelDoOcean(Rect area, Color fundo, Color borda, float raio, float opacidade = 1f)
        {
            if (Event.current.type != EventType.Repaint || area.width <= 0f || area.height <= 0f)
                return;

            float metade = Mathf.Min(area.width, area.height) * 0.5f;
            float recuo = Mathf.Min(1.35f, metade * 0.25f);
            float canto = Mathf.Min(metade, raio);
            var interior = new Rect(area.x + recuo, area.y + recuo, area.width - 2f * recuo, area.height - 2f * recuo);
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                GUI.color * PaletaDeCores.ComAlpha(borda, borda.a * opacidade), 0f, canto);
            GUI.DrawTexture(interior, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                GUI.color * PaletaDeCores.ComAlpha(fundo, fundo.a * opacidade), 0f, Mathf.Max(0f, canto - recuo));
        }

        private static void DesenharGloboDoOcean(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height);
            Textura(new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado),
                ArteDoOcean.Globo, ZappyVisual.Yellow);
        }

        private static Texture2D CriarFaixaDoOcean()
        {
            const int largura = 64;
            var pixels = new Color32[largura];
            for (int x = 0; x < pixels.Length; x++)
            {
                byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(1f - x / 37f) * 195f);
                pixels[x] = new Color32(255, 255, 255, alpha);
            }
            var faixa = new Texture2D(largura, 1, TextureFormat.RGBA32, false)
            {
                name = "Ocean Cup ranking fade",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            faixa.SetPixels32(pixels);
            faixa.Apply(false, true);
            return faixa;
        }
    }
}
