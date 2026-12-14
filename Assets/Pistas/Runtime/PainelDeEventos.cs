using System;
using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    // IMGUI no mesmo espaço lógico do torneio. Nada é desenhado sobre a esteira.
    public sealed partial class PainelDeEventos : IDisposable
    {
        private readonly Dictionary<string, Texture2D> imagens = new Dictionary<string, Texture2D>();
        private readonly Dictionary<int, GUIStyle> estilos = new Dictionary<int, GUIStyle>();
        private readonly ArteDeEvento[] entradas = new ArteDeEvento[7];
        private readonly ArteDeEvento[] elementos = new ArteDeEvento[6];
        private readonly Texture2D[] setores = new Texture2D[6], simbolos = new Texture2D[6];
        private readonly Texture2D b2, circuloDeRetorno;
        private static readonly string[] RecursosFixos = {
            "B2", "Medalha", "Seta", "Luz", "Sombra", "Brilho", "Concluido", "Roleta",
            "Asas", "Faixa", "Pulso", "Lateral", "Centro", "Aro", "Ponteiro", "Agua", "Fluxo"
        };
        internal readonly AparenciaDosEventos Cores;
        internal Texture2D Simbolo => b2;
        internal Texture2D Iluminacao => Imagem("Lateral");
        internal float Penumbra { get; }
        private static readonly Color Ouro = new Color32(255, 228, 141, 255);
        private static readonly Color Menta = new Color32(113, 255, 207, 255);
        private static readonly Color Marfim = new Color32(255, 247, 217, 255);
        private static readonly Color Tinta = new Color32(6, 24, 34, 255);
        private static readonly Color[] Luzes = {
            new Color32(255,173,85,255), new Color32(106,234,255,255), new Color32(213,251,255,255),
            new Color32(255,233,118,255), new Color32(173,251,155,255), new Color32(255,209,144,255)
        };

        public PainelDeEventos(PaletaDeCores paleta = null)
        {
            Cores = AparenciaDosEventos.Resolver(paleta);
            Color baseDaPista = (paleta != null ? paleta.Pista : PaletaDeCores.PistaOriginal).fundoDaCamera;
            Color linear = baseDaPista.linear;
            float luz = linear.r * .2126f + linear.g * .7152f + linear.b * .0722f;
            Penumbra = Mathf.Clamp(.47f + .66f * Mathf.Sqrt(luz), .50f, .83f);
            // Todas as texturas ficam prontas antes da primeira cena. Nenhum Resources.Load no Repaint.
            foreach (string recurso in RecursosFixos) Carregar(recurso);
            b2 = ComporSimbolo(Imagem("B2"));
            circuloDeRetorno = Torneio.CriarTexturaCircular("Bolinha dos retornados", 0f);
            for (int i = 2; i <= 6; i++) entradas[i] = ArteDeEvento.Buscar("Entradas/" + i);
            for (int i = 0; i < 6; i++)
            {
                elementos[i] = ArteDeEvento.Buscar("Elementos/" + RodaElemental.Nomes[i]);
                setores[i] = Carregar("Setor" + i);
                simbolos[i] = Carregar("Simbolo" + i);
            }
        }

        internal bool EntradaPronta(int indice) => indice == 1 ||
            (indice > 1 && indice <= 6 && entradas[indice] != null && entradas[indice].Pronta);

        private Texture2D Imagem(string nome) => imagens[nome];

        private Texture2D Carregar(string nome)
        {
            if (!imagens.TryGetValue(nome, out Texture2D textura))
            {
                textura = Resources.Load<Texture2D>("Zappy/Eventos/" + nome);
                if (textura == null) Debug.LogError("[Eventos] Recurso ausente: " + nome);
                imagens.Add(nome, textura);
            }
            return textura;
        }

        // O JPG oficial fica intacto. Converte o fundo preto em cobertura para SpriteRenderer e IMGUI.
        private static Texture2D ComporSimbolo(Texture2D foto)
        {
            if (foto == null || !foto.isReadable) return foto;
            Color32[] pixels = foto.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color32 p = pixels[i];
                int m = Math.Max(Math.Max((int)p.r, p.g), p.b);
                int a = Mathf.Clamp((m - 14) * 255 / 241, 0, 255);
                pixels[i] = a == 0 ? new Color32(0, 0, 0, 0) :
                    new Color32((byte)(255 * p.r / m), (byte)(255 * p.g / m),
                        (byte)(255 * p.b / m), (byte)a);
            }
            var tex = new Texture2D(foto.width, foto.height, TextureFormat.RGBA32, true)
            {
                name = "B2 · Second Chance", wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(pixels);
            tex.Apply(true, true);
            return tex;
        }

        public void Dispose()
        {
            if (imagens.TryGetValue("B2", out Texture2D original) && b2 != original)
                ZappyVisual.Descartar(b2);
            LimparRetornos();
            ZappyVisual.Descartar(circuloDeRetorno);
            imagens.Clear();
            estilos.Clear();
        }

        private static Color Alfa(Color cor, float alfa) { cor.a *= Mathf.Clamp01(alfa); return cor; }
        private static Rect Centro(float x, float y, float w, float h) => new Rect(x - w / 2f, y - h / 2f, w, h);
        private static float Suave(float t) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
        private static float EntradaRapida(float t) { float f = 1f - Mathf.Clamp01(t); return 1f - f * f * f; }

        private static void Pintar(Rect r, Texture imagem, Color cor, float raio = 0f)
        {
            if (imagem == null || cor.a <= 0f || r.width <= 0 || r.height <= 0) return;
            var anterior = GUI.color;
            GUI.color = Color.white;
            try { GUI.DrawTexture(r, imagem, ScaleMode.StretchToFill, true, 0f, cor * anterior, 0f, raio); }
            finally { GUI.color = anterior; }
        }

        private static void Caixa(Rect r, Color fundo, Color borda, float espessura, float raio)
        {
            if (espessura > 0f)
            {
                Pintar(r, Texture2D.whiteTexture, borda, raio);
                r = new Rect(r.x + espessura, r.y + espessura, r.width - 2 * espessura, r.height - 2 * espessura);
            }
            Pintar(r, Texture2D.whiteTexture, fundo, Mathf.Max(0f, raio - espessura));
        }

        private void Luz(float x, float y, float tamanho, Color cor) =>
            Pintar(Centro(x, y, tamanho, tamanho), Imagem("Luz"), cor);

        private void Texto(Rect r, string valor, int tamanho, Color cor, bool daFaixa = false)
        {
            int chave = daFaixa ? -tamanho : tamanho;
            if (!estilos.TryGetValue(chave, out GUIStyle estilo))
            {
                estilo = new GUIStyle(GUI.skin.label)
                {
                    font = daFaixa ? Cores.fonte : ZappyVisual.ScoreFont,
                    alignment = TextAnchor.MiddleCenter, fontSize = tamanho, wordWrap = false,
                    padding = new RectOffset(), margin = new RectOffset(), clipping = TextClipping.Clip,
                    richText = false
                };
                estilos.Add(chave, estilo);
            }
            estilo.normal.textColor = cor;
            float largura = estilo.CalcSize(new GUIContent(valor)).x;
            if (largura > r.width) estilo.fontSize = Mathf.Max(7, Mathf.FloorToInt(tamanho * r.width / largura));
            GUI.Label(r, valor, estilo);
            estilo.fontSize = tamanho;
        }

        internal void Faixa(Rect contador, AgendaVisual agenda, int etapa, float tempo)
        {
            float alpha = agenda.Opacidade(tempo) * Cores.opacidade;
            if (alpha <= 0f) return;
            float y = contador.yMax + 4f;
            if (ZappyVisual.UsaJellyfishFields) y += 7f;
            if (ZappyVisual.UsaPlaybookClassic) y += 18f;
            if (ZappyVisual.UsaDerbyNight) y += 10f;
            if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive || ZappyVisual.UsaMatchdayAtlas) y += 14f;
            float passo = (ZappyVisual.UsaJellyfishFields ? 222f : contador.width) / 5f;
            float largura = passo * agenda.Marcos.Count;
            float x = contador.xMax - largura;
            var faixa = new Rect(x, y, largura, 31f);
            Color anterior = GUI.color;
            GUI.color = Alfa(anterior, alpha);
            try
            {
                Caixa(faixa, Cores.fundo, Cores.moldura, Cores.borda, Cores.arredondamento);
                for (int i = 0; i < agenda.Marcos.Count; i++)
                {
                    var e = agenda.Marcos[i];
                    EstadoDoEvento estado = agenda.Estado(e.Etapa, etapa);
                    float cx = x + (i + .5f) * passo, cy = y + 15.5f;
                    bool atual = estado == EstadoDoEvento.Atual;
                    bool feito = estado == EstadoDoEvento.Concluido;
                    bool proximo = estado == EstadoDoEvento.Proximo;
                    if (atual || proximo)
                    {
                        float intensidade = atual ? 1f : .53f + .40f * Mathf.Sin(tempo * 5f);
                        Color cor = atual ? Cores.atual : Cores.proximo;
                        Luz(cx, cy, 61f, Alfa(cor, .48f * intensidade * Cores.brilho));
                        Caixa(Centro(cx, cy, passo - 3f, 28f), Color.Lerp(Cores.fundo, cor, .23f * intensidade),
                            Color.Lerp(Cores.moldura, cor, intensidade), 1f + .86f * intensidade,
                            Mathf.Min(10, Cores.arredondamento));
                        if (atual) Pintar(Centro(cx, y + 28.5f, 17, 2), Texture2D.whiteTexture, Marfim);
                    }
                    else if (i > 0)
                        Pintar(new Rect(cx - passo / 2, y + 7f, .9f, 17f), Texture2D.whiteTexture, Alfa(Cores.moldura, .42f));
                    float a = feito ? .48f : 1f;
                    var simbolo = e.Repescagem ? b2 : Imagem("Roleta");
                    Pintar(Centro(cx - 10, cy, e.Repescagem ? 20 : 18, e.Repescagem ? 16.2f : 18f), simbolo, Alfa(Color.white, a));
                    Texto(Centro(cx + 9.8f, cy, 20f, 23f), e.Etapa.ToString(), e.Etapa >= 100 ? 11 : 13,
                        Alfa(atual || proximo ? Ouro : Cores.texto, a), true);
                    if (feito) Pintar(Centro(cx - 13, y + 25, 12, 12), Imagem("Concluido"), Color.white);
                }
            }
            finally { GUI.color = anterior; }
        }

        internal void Moldura(float largura, float altura, float tempo)
        {
            float h = altura * 430f / 454f;
            float k = Cores.molduraDark;
            Color energia = Color.Lerp(Cores.luzDaDark, Color.white, .27f);
            Pintar(new Rect(0, 0, largura, h), Imagem("Pulso"), Alfa(Color.white, k));
            if (k > 0f)
            {
                float y = (1f - Mathf.Repeat(tempo * .19f, 1f)) * (h - 90f) + 45f;
                for (int i = 0; i < 2; i++)
                {
                    float x = i == 0 ? 3f : largura - 3f;
                    Luz(x, y, 58, Alfa(energia, .50f * k));
                    Pintar(Centro(x, y, 4, 64), Imagem("Luz"), Alfa(Color.white, k));
                }
            }
            int quantidade = Mathf.RoundToInt(34 * Cores.particulas);
            for (int i = 0; i < quantidade; i++)
            {
                float progresso = Mathf.Repeat(i * .75487766f + tempo * (.038f + .0057f * (i % 8)), 1f);
                float dist = 23 + Mathf.Repeat(i * 153.45f, largura * .44f) * (i % 3 == 1 ? 1 : .38f);
                float x = (i % 2 == 0 ? dist : largura - dist) + 4 * Mathf.Sin(tempo * 1.42f + i);
                float y = h - 15 - progresso * (h - 96);
                float r = 2f + i % 4;
                Pintar(Centro(x,y,r,r), Imagem(i % 3 == 1 ? "Brilho" : "Luz"),
                    Alfa(energia, .55f * Mathf.Sin(Mathf.PI * progresso)));
            }
            // A placa permanece visível mesmo com a moldura desligada.
            Pintar(Centro(largura / 2, 20, 360, 40), Imagem("Faixa"), Color.white);
            Pintar(Centro(largura / 2 - 86, 17, 34, 27.54f), b2, Color.white);
        }
    }
}
