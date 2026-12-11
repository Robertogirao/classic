using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoAcademy
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/AcademySelectBackdrop");
            internal static readonly Texture2D Bandeira = Resources.Load<Texture2D>("Zappy/AcademySelectPennant");
        }

        private static GUIStyle numeroDaEtapaDoAcademy;
        private static GUIStyle contagemDoAcademy;
        private static GUIStyle classificacaoDoAcademy;
        private static GUIStyle marcaDoAcademy;

        private static Color LaranjaDoAcademy => ZappyVisual.Telas.destaqueNoGrupo;

        private static void DesenharEtapaDoAcademy(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(168f, area.width), area.height);
            DesenharMolduraArredondada(placa, ZappyVisual.Surface, Moldura, 5f);
            DesenharFaixaDoAcademy(placa, ZappyVisual.Blue);
            DesenharBandeiraDoAcademy(new Rect(placa.x + 9f, placa.y + 5f, 19f, placa.height - 10f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            var legenda = new Rect(placa.x + 34f, placa.y, final ? placa.width - 41f : placa.width - 85f, placa.height - 2f);
            Rotulo(legenda, final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.Background);
            if (final)
                return;

            float divisoria = placa.xMax - 49f;
            Textura(new Rect(divisoria, placa.y + 5f, 1f, placa.height - 11f), Texture2D.whiteTexture, Moldura);
            numeroDaEtapaDoAcademy ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            Rotulo(new Rect(divisoria + 1f, placa.y, 44f, placa.height - 2f), etapa.ToString(),
                numeroDaEtapaDoAcademy, LaranjaDoAcademy);
        }

        private static void DesenharClassificacaoDoAcademy(Rect area, int classificadas, int vagas)
        {
            float largura = Mathf.Min(158f, area.width);
            var placa = new Rect(area.xMax - largura, area.y, largura, 44f);
            bool completo = vagas > 0 && classificadas == vagas;
            Color fundo = completo ? Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Yellow, 0.38f) : ZappyVisual.ScoreWell;
            DesenharMolduraArredondada(placa, fundo, Moldura, 6f);
            Textura(new Rect(placa.xMax - 4f, placa.y + 5f, 2f, placa.height - 10f), Texture2D.whiteTexture, LaranjaDoAcademy);

            contagemDoAcademy ??= CriarRotulo(ZappyVisual.ScoreFont, 24, TextAnchor.MiddleRight);
            classificacaoDoAcademy ??= CriarRotulo(ZappyVisual.SecondaryFont, 11, TextAnchor.MiddleRight);
            Rotulo(new Rect(placa.x + 7f, placa.y + 2f, largura - 17f, 26f),
                $"{classificadas}/{vagas}", contagemDoAcademy, ZappyVisual.Blue);
            Rotulo(new Rect(placa.x + 7f, placa.y + 28f, largura - 17f, 13f),
                "QUALIFIED", classificacaoDoAcademy, ZappyVisual.Background);
        }

        private static void DesenharCartaoDoAcademy(Rect area, bool emDestaque, float opacidade)
        {
            Color fundo = emDestaque ? Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.28f) : ZappyVisual.Surface;
            DesenharMolduraArredondada(area, fundo, Moldura, 7f, opacidade);
            DesenharFaixaDoAcademy(area, emDestaque ? LaranjaDoAcademy : ZappyVisual.Blue, opacidade);
        }

        private static void DesenharEtiquetaDoAcademy(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            Color fundo = resultado ? Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.28f) : ZappyVisual.Surface;
            DesenharMolduraArredondada(area, fundo, Moldura, 6f);
            DesenharFaixaDoAcademy(area, resultado ? ZappyVisual.Blue : LaranjaDoAcademy);
            DesenharRotuloDoAcademy(area, rotulo.ToUpperInvariant(), estilo);
        }

        private static void DesenharMarcaDoAcademy(Rect area, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (estilo == null)
            {
                marcaDoAcademy ??= CriarRotulo(ZappyVisual.HeadingFont, 26, TextAnchor.MiddleCenter);
                estilo = marcaDoAcademy;
            }
            DesenharRotuloDoAcademy(area, ZappyVisual.Telas.NomeDoCanal, estilo);
        }

        private static void DesenharRotuloDoAcademy(Rect area, string texto, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            int espaco = texto.IndexOf(' ');
            string numero = espaco > 0 ? texto.Substring(0, espaco) : null;
            if (!int.TryParse(numero, out _))
            {
                Rotulo(area, texto, estilo, ZappyVisual.Background);
                return;
            }

            bool richText = estilo.richText;
            estilo.richText = true;
            try
            {
                string destaque = ColorUtility.ToHtmlStringRGB(LaranjaDoAcademy);
                Rotulo(area, $"<color=#{destaque}>{numero}</color>{texto.Substring(espaco)}", estilo, ZappyVisual.Background);
            }
            finally
            {
                estilo.richText = richText;
            }
        }

        private static void DesenharFaixaDoAcademy(Rect area, Color cor, float opacidade = 1f)
        {
            if (area.width <= 12f || area.height <= 8f)
                return;

            Textura(new Rect(area.x + 6f, area.yMax - 4f, area.width - 12f, 2f), Texture2D.whiteTexture,
                PaletaDeCores.ComAlpha(cor, cor.a * opacidade));
        }

        private static void DesenharEmblemaDoAcademy(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height) - 4f;
            var placa = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            DesenharMolduraArredondada(placa, ZappyVisual.Surface, Moldura, 5f);
            DesenharFaixaDoAcademy(placa, ZappyVisual.Blue);
            float margem = lado * 0.21f;
            DesenharBandeiraDoAcademy(new Rect(placa.x + margem, placa.y + margem, lado - 2f * margem, lado - 2f * margem));
        }

        private static void DesenharBandeiraDoAcademy(Rect area)
        {
            Texture2D bandeira = ArteDoAcademy.Bandeira;
            if (bandeira == null)
                return;

            float lado = Mathf.Min(area.width, area.height);
            Textura(new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado), bandeira, ZappyVisual.Blue);
        }
    }
}
