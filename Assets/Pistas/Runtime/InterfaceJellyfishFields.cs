using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDaJellyfish
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/JellyfishFieldsBackdrop");
            internal static readonly Texture2D AguaViva = Resources.Load<Texture2D>("Zappy/JellyfishFieldsIcon");
        }

        private static GUIStyle legendaDaEtapaDaJellyfish;
        private static GUIStyle numeroDaEtapaDaJellyfish;
        private static GUIStyle totalDaJellyfish;
        private static GUIStyle legendaDaClassificacaoDaJellyfish;
        private static GUIStyle marcaDaJellyfish;

        private static void DesenharEtapaDaJellyfish(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(155f, area.width), area.height + 7f);
            Color borda = final ? Moldura : Color.Lerp(ZappyVisual.Yellow, ZappyVisual.Telas.destaqueNoGrupo, 0.50f);
            DesenharMolduraArredondada(placa, ZappyVisual.Yellow, borda, 9f);
            DesenharAguaViva(new Rect(placa.x + 8f, placa.y, 24f, placa.height));

            const float larguraDoNumero = 42f;
            float xDoNumero = placa.xMax - larguraDoNumero - 2f;
            float xDaLegenda = placa.x + 37f;
            float limiteDaLegenda = final ? placa.xMax - 6f : xDoNumero - 3f;
            var legenda = new Rect(xDaLegenda, placa.y, limiteDaLegenda - xDaLegenda, placa.height);
            legendaDaEtapaDaJellyfish ??= CriarRotulo(ZappyVisual.SecondaryFont, 14, TextAnchor.MiddleLeft);
            Rotulo(legenda, final ? "FINAL STAGE" : "STAGE", legendaDaEtapaDaJellyfish, ZappyVisual.Background);
            if (final)
                return;

            var quadro = new Rect(xDoNumero, placa.y + 2f, larguraDoNumero, placa.height - 4f);
            DesenharMolduraArredondada(quadro, ZappyVisual.White, ZappyVisual.White, 8f);
            numeroDaEtapaDaJellyfish ??= CriarRotulo(ZappyVisual.ScoreFont, 21, TextAnchor.MiddleCenter);
            Rotulo(quadro, etapa.ToString(), numeroDaEtapaDaJellyfish, ZappyVisual.Telas.destaqueNoGrupo);
        }

        private static void DesenharClassificacaoDaJellyfish(Rect area, int classificadas, int vagas)
        {
            float largura = Mathf.Min(222f, area.width);
            var placa = new Rect(area.xMax - largura, area.y, largura, area.height + 7f);
            DesenharCapsulaDaJellyfish(placa, vagas > 0 && classificadas == vagas);
            float divisoria = placa.x + largura * 0.53f;
            Textura(new Rect(divisoria, placa.y + 9f, 1f, placa.height - 18f), Texture2D.whiteTexture, Moldura);

            totalDaJellyfish ??= CriarRotulo(ZappyVisual.ScoreFont, 24, TextAnchor.MiddleCenter);
            legendaDaClassificacaoDaJellyfish ??= CriarRotulo(ZappyVisual.SecondaryFont, 13, TextAnchor.MiddleCenter);
            Rotulo(new Rect(placa.x + 7f, placa.y, divisoria - placa.x - 11f, placa.height),
                $"{classificadas}/{vagas}", totalDaJellyfish, ZappyVisual.Blue);
            Rotulo(new Rect(divisoria + 5f, placa.y, placa.xMax - divisoria - 13f, placa.height),
                "QUALIFIED", legendaDaClassificacaoDaJellyfish, ZappyVisual.White);
        }

        private static void DesenharCapsulaDaJellyfish(Rect area, bool completo = false)
        {
            Color fundo = Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Brand, completo ? 0.38f : 0.20f);
            DesenharMolduraArredondada(area, fundo, completo ? ZappyVisual.Yellow : Moldura, area.height * 0.5f);
        }

        private static void DesenharCartaoDaJellyfish(Rect area, bool emDestaque, float opacidade)
        {
            Color faixa = emDestaque ? ZappyVisual.Telas.destaqueNoGrupo : ZappyVisual.Brand;
            Color fundo = Color.Lerp(ZappyVisual.Surface, faixa, 0.25f);
            DesenharMolduraArredondada(area, fundo, emDestaque ? ZappyVisual.Yellow : Moldura, 10f, opacidade);
        }

        private static void DesenharEtiquetaDaJellyfish(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            Color fundo = resultado ? ZappyVisual.ScoreWell : ZappyVisual.Telas.destaqueNoGrupo;
            Color borda = resultado ? Moldura : Color.Lerp(ZappyVisual.Telas.destaqueNoGrupo, ZappyVisual.White, 0.65f);
            DesenharMolduraArredondada(area, fundo, borda, area.height * 0.5f);
            RotuloComNumeroEmDestaque(area, rotulo.ToUpperInvariant(), estilo, ZappyVisual.White, ZappyVisual.Yellow);
        }

        private static void DesenharEmblemaDaJellyfish(Rect area)
        {
            DesenharMolduraArredondada(area, ZappyVisual.Yellow, Moldura, 10f);
            DesenharAguaViva(new Rect(area.x + 7f, area.y + 7f, area.width - 14f, area.height - 14f));
        }

        private static void DesenharAguaViva(Rect area)
        {
            if (ArteDaJellyfish.AguaViva == null)
                return;

            float lado = Mathf.Min(area.width, area.height);
            var icone = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            Textura(icone, ArteDaJellyfish.AguaViva, Color.white);
        }

        private static void DesenharMarcaDaJellyfish(Rect area, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            estilo ??= marcaDaJellyfish ??= CriarRotulo(ZappyVisual.HeadingFont, 27, TextAnchor.MiddleCenter);
            string marca = ZappyVisual.Telas.NomeDoCanal;
            int tamanho = estilo.fontSize;
            float largura = estilo.CalcSize(new GUIContent(marca)).x;
            if (largura > area.width)
                estilo.fontSize = Mathf.Max(8, Mathf.FloorToInt(tamanho * area.width / largura));
            try
            {
                RotuloComNumeroEmDestaque(area, marca, estilo, ZappyVisual.Background, ZappyVisual.Telas.destaqueNoGrupo);
            }
            finally
            {
                estilo.fontSize = tamanho;
            }
        }
    }
}
