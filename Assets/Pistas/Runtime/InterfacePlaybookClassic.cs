using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoPlaybook
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/PlaybookClassicBackdrop");
            internal static readonly Font Titulos = Font.CreateDynamicFontFromOSFont(
                new[] { "Georgia", "Liberation Serif", "Times New Roman", "DejaVu Serif" }, 26);
            internal static readonly Texture2D Bola = CriarForma("Playbook Classic football", (x, y) =>
            {
                var ponto = new Vector2(x - 0.5f, y - 0.5f);
                float longitudinal = 0.94f * ponto.x - 0.34f * ponto.y;
                float transversal = 0.34f * ponto.x + 0.94f * ponto.y;
                float raioSuperior = new Vector2(longitudinal, transversal - 0.30f).magnitude;
                float raioInferior = new Vector2(longitudinal, transversal + 0.30f).magnitude;
                float couro = 0.52f - Mathf.Max(raioSuperior, raioInferior);
                float linha = Mathf.Min(0.20f - Mathf.Abs(longitudinal), 0.023f - Mathf.Abs(transversal));
                float dente = Mathf.Min(Mathf.Abs(longitudinal), Mathf.Abs(Mathf.Abs(longitudinal) - 0.12f));
                float costura = Mathf.Max(linha, Mathf.Min(0.022f - dente, 0.085f - Mathf.Abs(transversal)));
                return Mathf.Min(couro, -costura);
            });
        }

        private static GUIStyle legendaDaEtapaDoPlaybook;
        private static GUIStyle numeroDaEtapaDoPlaybook;
        private static GUIStyle marcaDoPlaybook;

        internal static Font FonteDosTitulosDoPlaybook => ArteDoPlaybook.Titulos;

        private static void DesenharEtapaDoPlaybook(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(154f, area.width), area.height + 6f);
            DesenharMolduraArredondada(placa, ZappyVisual.Blue, final ? ZappyVisual.Yellow : ZappyVisual.White, 5f);
            DesenharBolaDoPlaybook(new Rect(placa.x + 8f, placa.y, 23f, placa.height));

            const float larguraDoNumero = 42f;
            float xDoNumero = placa.xMax - larguraDoNumero - 2f;
            float xDaLegenda = placa.x + 36f;
            float limiteDaLegenda = final ? placa.xMax - 5f : xDoNumero - 3f;
            legendaDaEtapaDoPlaybook ??= CriarRotulo(ZappyVisual.SecondaryFont, 14, TextAnchor.MiddleLeft);
            Rotulo(new Rect(xDaLegenda, placa.y, limiteDaLegenda - xDaLegenda, placa.height),
                final ? "FINAL STAGE" : "STAGE", legendaDaEtapaDoPlaybook, ZappyVisual.White);
            if (final)
                return;

            var numero = new Rect(xDoNumero, placa.y + 2f, larguraDoNumero, placa.height - 4f);
            DesenharMolduraArredondada(numero, ZappyVisual.ScoreWell, ZappyVisual.ScoreWell, 3f);
            numeroDaEtapaDoPlaybook ??= CriarRotulo(ZappyVisual.ScoreFont, 21, TextAnchor.MiddleCenter);
            Rotulo(numero, etapa.ToString(), numeroDaEtapaDoPlaybook, ZappyVisual.Blue);
        }

        private static void DesenharEtiquetaDoPlaybook(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            Color papel = resultado ? ZappyVisual.ScoreWell : ZappyVisual.Blue;
            Color texto = resultado ? ZappyVisual.Background : ZappyVisual.White;
            Color destaque = resultado ? ZappyVisual.Blue : ZappyVisual.Yellow;
            DesenharMolduraArredondada(area, papel, Moldura, 4f);
            DesenharFileteInferior(area, resultado ? ZappyVisual.Blue : ZappyVisual.Telas.destaqueNoGrupo);
            RotuloComNumeroEmDestaque(area, rotulo.ToUpperInvariant(), estilo, texto, destaque);
        }

        private static void DesenharEmblemaDoPlaybook(Rect area)
        {
            DesenharMolduraArredondada(area, ZappyVisual.Blue, Moldura, 5f);
            var interior = new Rect(area.x + 5f, area.y + 5f, area.width - 10f, area.height - 10f);
            DesenharBolaDoPlaybook(interior);
        }

        private static void DesenharBolaDoPlaybook(Rect area)
        {
            float lado = Mathf.Min(area.width, area.height);
            var bola = new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado);
            Textura(bola, ArteDoPlaybook.Bola, ZappyVisual.White);
        }

        private static void DesenharMarcaDoPlaybook(Rect area, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            estilo ??= marcaDoPlaybook ??= CriarRotulo(ZappyVisual.HeadingFont, 27, TextAnchor.MiddleCenter);
            string marca = ZappyVisual.Telas.NomeDoCanal;
            int tamanho = estilo.fontSize;
            float largura = estilo.CalcSize(new GUIContent(marca)).x;
            if (largura > area.width)
                estilo.fontSize = Mathf.Max(8, Mathf.FloorToInt(tamanho * area.width / largura));
            try
            {
                Rotulo(area, marca, estilo, ZappyVisual.Blue);
            }
            finally
            {
                estilo.fontSize = tamanho;
            }
        }
    }
}
