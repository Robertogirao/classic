using System;
using UnityEngine;

namespace PistasModulares
{
    public enum EstiloDaVitoria
    {
        Atual,
        [InspectorName("Coroação Dourada")] CoroacaoDourada,
        [InspectorName("Holofote do Campeão")] HolofoteDoCampeao,
        [InspectorName("Festa de Confetes")] FestaDeConfetes
    }

    internal sealed class AnimacaoDaVitoria
    {
        private const int QuadrosDoHaloPorLado = 4;
        private const string PastaDaArte = "Zappy/Vitoria/";
        private static readonly Color Dourado = new Color32(255, 209, 105, 255);
        private static readonly Color Luz = new Color32(255, 235, 197, 255);
        private static readonly Color Sombra = new Color32(10, 13, 29, 255);
        private static bool UsaLuzDaPaleta => ZappyVisual.UsaDerbyNight || ZappyVisual.UsaHardwoodClassic
            || ZappyVisual.UsaOceanCup || ZappyVisual.UsaPaineisClaros || ZappyVisual.UsaTrophyRoom
            || ZappyVisual.UsaJellyfishFields;
        private static Color CorDoHalo => UsaLuzDaPaleta ? ZappyVisual.Yellow : Dourado;
        private static Color CorDaLuz => UsaLuzDaPaleta
            ? Color.Lerp(ZappyVisual.White, ZappyVisual.Yellow, 0.45f) : Luz;

        private readonly EstiloDaVitoria estilo;
        private readonly GUIContent nome;
        private readonly string titulo;
        private readonly Action<Rect> desenharCampea;
        private readonly Texture2D coroa;
        private readonly Texture2D halo;
        private readonly Texture2D brilho;
        private readonly Texture2D feixe;
        private readonly Texture2D silhueta;
        private readonly Confete[] confetes;
        private GUIStyle estiloDoTitulo;
        private GUIStyle estiloDoNome;
        private float larguraDaTela;
        private float larguraDoNome;

        private struct Confete
        {
            public bool direita;
            public float atraso;
            public float alcance;
            public float impulso;
            public float giro;
            public float tamanho;
            public Color cor;
        }

        internal AnimacaoDaVitoria(EstiloDaVitoria estilo, string nome, string titulo, int semente, Action<Rect> desenharCampea)
        {
            this.estilo = estilo;
            this.nome = new GUIContent(nome ?? string.Empty);
            this.titulo = titulo;
            this.desenharCampea = desenharCampea;

            switch (estilo)
            {
                case EstiloDaVitoria.CoroacaoDourada:
                    coroa = Resources.Load<Texture2D>(PastaDaArte + "Coroa");
                    halo = Resources.Load<Texture2D>(PastaDaArte + "Halo");
                    brilho = Resources.Load<Texture2D>(PastaDaArte + "Brilho");
                    break;
                case EstiloDaVitoria.HolofoteDoCampeao:
                    feixe = Resources.Load<Texture2D>(PastaDaArte + "Feixe");
                    brilho = Resources.Load<Texture2D>(PastaDaArte + "Brilho");
                    silhueta = Resources.Load<Texture2D>(PastaDaArte + "Silhueta");
                    break;
                case EstiloDaVitoria.FestaDeConfetes:
                    halo = Resources.Load<Texture2D>(PastaDaArte + "Halo");
                    confetes = CriarConfetes(semente);
                    break;
            }
        }

        internal void Desenhar(float largura, float altura, float tempo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            var tela = new Rect(0f, 0f, largura, altura);
            var tituloNaTela = Centralizar(largura * 0.5f, altura * 0.13f, 308f, 42f);
            var centro = new Vector2(tela.center.x, altura * 0.53f);
            const float diametroDaCampea = 154f;
            Rect retrato = Centralizar(centro.x, centro.y, diametroDaCampea, diametroDaCampea);
            bool usaHolofote = estilo == EstiloDaVitoria.HolofoteDoCampeao;

            GUI.BeginGroup(tela);
            try
            {
                switch (estilo)
                {
                    case EstiloDaVitoria.CoroacaoDourada:
                        DesenharCoroacao(tituloNaTela, retrato, tempo);
                        break;
                    case EstiloDaVitoria.HolofoteDoCampeao:
                        DesenharHolofote(tela, retrato, tempo);
                        break;
                    case EstiloDaVitoria.FestaDeConfetes:
                        DesenharFesta(tela, centro, diametroDaCampea, tempo);
                        break;
                }

                estiloDoTitulo ??= ZappyVisual.Style(GUI.skin.label, ZappyVisual.HeadingFont, 20,
                    TextoLegivel(ZappyVisual.Yellow, ZappyVisual.Background), TextAnchor.MiddleCenter);
                if (ZappyVisual.UsaInterfaceComMoldura)
                    InterfaceComMoldura.DesenharEtiqueta(tituloNaTela, titulo, estiloDoTitulo, resultado: true);
                else
                {
                    ZappyVisual.DrawClayChip(tituloNaTela, ZappyVisual.Yellow);
                    GUI.Label(tituloNaTela, titulo, estiloDoTitulo);
                }
                DesenharNome(tela, tempo, usaHolofote);
            }
            finally
            {
                GUI.EndGroup();
            }
        }

        private void DesenharCoroacao(Rect tituloNaTela, Rect retrato, float tempo)
        {
            Vector2 centro = retrato.center;
            float progresso = Suavizar(tempo, 0.45f, 1.5f);
            DesenharHalo(centro, retrato.width + 26f, progresso, 1f);
            desenharCampea(retrato);

            float topoDaCoroa = Mathf.Lerp(tituloNaTela.yMax + 6f, retrato.y - 46f, Suavizar(tempo, 0.08f, 1.05f));
            DesenharTextura(new Rect(centro.x - 40f, topoDaCoroa, 80f, 48f), coroa, Color.white);
            float luz = Suavizar(tempo, 0.70f, 1.15f) * (1f - Suavizar(tempo, 1.55f, 2.25f));
            DesenharCintilacao(new Vector2(retrato.x + 5f, retrato.y + 12f), 30f, luz);
            DesenharCintilacao(new Vector2(retrato.xMax - 4f, retrato.yMax - 13f), 23f, luz * 0.75f);
        }

        private void DesenharHolofote(Rect tela, Rect retrato, float tempo)
        {
            float entrada = Suavizar(tempo, 0.12f, 1.18f);
            float centroDaLuz = Mathf.Lerp(tela.width * 0.16f, retrato.center.x, entrada);
            Color corDoFundo = ZappyVisual.UsaInterfaceComMoldura ? ZappyVisual.Background : Color.Lerp(Sombra, ZappyVisual.Background, 0.28f);
            DesenharTextura(tela, Texture2D.whiteTexture, PaletaDeCores.ComAlpha(corDoFundo, ZappyVisual.UsaInterfaceComMoldura ? 0.48f : 0.94f));
            DesenharTextura(new Rect(centroDaLuz - 185f, 0f, 370f, retrato.yMax + 18f), feixe,
                PaletaDeCores.ComAlpha(CorDaLuz, 0.82f), ScaleMode.StretchToFill);
            DesenharTextura(Centralizar(centroDaLuz, retrato.yMax + 4f, 226f, 52f), brilho,
                PaletaDeCores.ComAlpha(CorDaLuz, 0.92f), ScaleMode.StretchToFill);

            desenharCampea(retrato);
            float opacidadeDaSombra = 0.97f * (1f - Suavizar(tempo, 0.58f, 1.02f));
            DesenharTextura(retrato, silhueta, PaletaDeCores.ComAlpha(Sombra, opacidadeDaSombra));
        }

        private void DesenharFesta(Rect tela, Vector2 centro, float diametro, float tempo)
        {
            float impulso = Mathf.Clamp01(tempo / 0.72f);
            float tamanho = Mathf.Lerp(50f, diametro, 1f - (1f - impulso) * (1f - impulso)) +
                Mathf.Sin(impulso * Mathf.PI) * 14f;
            float pulso = Suavizar(tempo, 0.04f, 0.8f);
            DesenharHalo(centro, Mathf.Lerp(64f, 238f, pulso), 1f,
                0.9f * (1f - Suavizar(tempo, 0.3f, 1.05f)));
            DesenharConfetes(tela, tempo);
            desenharCampea(Centralizar(centro.x, centro.y, tamanho, tamanho));
        }

        private static Confete[] CriarConfetes(int semente)
        {
            Color[] cores = { CorDoHalo, ZappyVisual.Blue, ZappyVisual.Brand, ZappyVisual.Lavender, Color.white };
            var sorteio = new System.Random(semente);
            var papeis = new Confete[58];
            for (int i = 0; i < papeis.Length; i++)
            {
                papeis[i] = new Confete
                {
                    direita = i % 2 == 0,
                    atraso = 0.46f + 0.36f * (float)sorteio.NextDouble(),
                    alcance = 0.115f + 0.20f * (float)sorteio.NextDouble(),
                    impulso = 0.78f + 0.53f * (float)sorteio.NextDouble(),
                    giro = (float)sorteio.NextDouble() * Mathf.PI * 2f,
                    tamanho = 5f + 5f * (float)sorteio.NextDouble(),
                    cor = cores[i % cores.Length]
                };
            }
            return papeis;
        }

        private void DesenharConfetes(Rect tela, float tempo)
        {
            float opacidade = 1f - Suavizar(tempo, 2.55f, 3.4f);
            if (opacidade <= 0f)
                return;

            foreach (Confete papel in confetes)
            {
                float decorrido = tempo - papel.atraso;
                if (decorrido < 0f)
                    continue;

                float xNormalizado = 0.043f + papel.alcance * Mathf.Clamp01(decorrido * 0.82f);
                float x = tela.width * (papel.direita ? 1f - xNormalizado : xNormalizado);
                float y = tela.height * (0.94f - papel.impulso * decorrido + 0.46f * decorrido * decorrido);
                if (y < 1f || y > tela.height - 2f)
                    continue;

                float giro = papel.giro + decorrido * 8f;
                float largura = papel.tamanho * Mathf.Lerp(0.22f, 1f, Mathf.Abs(Mathf.Cos(giro)));
                Matrix4x4 matriz = GUI.matrix;
                GUIUtility.RotateAroundPivot(giro * 57.29578f, new Vector2(x, y));
                DesenharTextura(Centralizar(x, y, largura, papel.tamanho * 1.55f), Texture2D.whiteTexture,
                    PaletaDeCores.ComAlpha(papel.cor, opacidade), ScaleMode.StretchToFill);
                GUI.matrix = matriz;
            }
        }

        private void DesenharNome(Rect tela, float tempo, bool usaHolofote)
        {
            float entrada = usaHolofote ? Suavizar(tempo, 0.72f, 1.55f) : Suavizar(tempo, 0.50f, 1.13f);
            if (entrada <= 0f)
                return;

            estiloDoNome ??= ZappyVisual.Style(GUI.skin.label, ZappyVisual.HeadingFont, 34,
                ZappyVisual.White, TextAnchor.MiddleCenter);
            if (larguraDaTela != tela.width)
            {
                larguraDaTela = tela.width;
                float limite = tela.width * 0.78f;
                estiloDoNome.fontSize = 34;
                estiloDoNome.wordWrap = false;
                float medida = estiloDoNome.CalcSize(nome).x;
                estiloDoNome.fontSize = Mathf.Clamp(Mathf.FloorToInt(34f * (limite - 38f) / Mathf.Max(1f, medida)), 16, 34);
                larguraDoNome = Mathf.Clamp(medida * estiloDoNome.fontSize / 34f + 38f, 180f, limite);
                estiloDoNome.wordWrap = true;
                estiloDoNome.clipping = TextClipping.Clip;
            }

            float centroX = tela.center.x - (usaHolofote ? (1f - entrada) * tela.width * 0.33f : 0f);
            var placa = Centralizar(centroX, tela.height * 0.80f, larguraDoNome, 58f);
            Color fundo = usaHolofote ? Color.Lerp(Sombra, ZappyVisual.Background, 0.25f)
                : ZappyVisual.Telas.fundoDasTelas.Avaliar(0.33f);
            if (ZappyVisual.UsaInterfaceComMoldura)
            {
                fundo = ZappyVisual.Surface;
                InterfaceComMoldura.DesenharPainel(placa, fundo, InterfaceComMoldura.Moldura, entrada);
            }
            else if (usaHolofote)
                ZappyVisual.DrawClayChip(placa, fundo, entrada);
            estiloDoNome.normal.textColor = PaletaDeCores.ComAlpha(TextoLegivel(fundo, ZappyVisual.White), entrada);
            GUI.Label(placa, nome, estiloDoNome);
        }

        private void DesenharHalo(Vector2 centro, float tamanho, float progresso, float opacidade)
        {
            if (halo == null || progresso <= 0f || opacidade <= 0f)
                return;

            const int quadros = QuadrosDoHaloPorLado * QuadrosDoHaloPorLado;
            const float passo = 1f / QuadrosDoHaloPorLado;
            int quadro = Mathf.Clamp(Mathf.CeilToInt(progresso * quadros) - 1, 0, quadros - 1);
            var uv = new Rect(quadro % QuadrosDoHaloPorLado * passo, 1f - (quadro / QuadrosDoHaloPorLado + 1) * passo, passo, passo);
            Color anterior = GUI.color;
            GUI.color = PaletaDeCores.ComAlpha(CorDoHalo, opacidade);
            GUI.DrawTextureWithTexCoords(Centralizar(centro.x, centro.y, tamanho, tamanho), halo, uv, true);
            GUI.color = anterior;
        }

        private void DesenharCintilacao(Vector2 centro, float tamanho, float intensidade)
        {
            Color cor = PaletaDeCores.ComAlpha(CorDaLuz, intensidade);
            DesenharTextura(Centralizar(centro.x, centro.y, tamanho * 0.16f, tamanho), brilho, cor, ScaleMode.StretchToFill);
            DesenharTextura(Centralizar(centro.x, centro.y, tamanho, tamanho * 0.16f), brilho, cor, ScaleMode.StretchToFill);
        }

        private static float Suavizar(float tempo, float inicio, float fim) =>
            Mathf.SmoothStep(0f, 1f, (tempo - inicio) / (fim - inicio));

        private static Rect Centralizar(float x, float y, float largura, float altura) =>
            new Rect(x - largura * 0.5f, y - altura * 0.5f, largura, altura);

        private static void DesenharTextura(Rect area, Texture2D textura, Color cor, ScaleMode escala = ScaleMode.StretchToFill)
        {
            if (textura == null || cor.a <= 0f)
                return;

            Color anterior = GUI.color;
            GUI.color = cor;
            GUI.DrawTexture(area, textura, escala, true);
            GUI.color = anterior;
        }

        internal static Color TextoLegivel(Color fundo, Color preferida)
        {
            float luminanciaDoFundo = Luminancia(fundo) + 0.05f;
            float luminanciaDoTexto = Luminancia(preferida) + 0.05f;
            float contraste = Mathf.Max(luminanciaDoFundo, luminanciaDoTexto) / Mathf.Min(luminanciaDoFundo, luminanciaDoTexto);
            if (contraste >= 4.5f)
                return preferida;

            return luminanciaDoFundo >= 0.179f + 0.05f ? Color.black : Color.white;
        }

        private static float Luminancia(Color cor)
        {
            Color linear = cor.linear;
            return 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        }
    }
}
