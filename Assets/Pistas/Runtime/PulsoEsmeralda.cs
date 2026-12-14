using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    // Só objetos próprios. Os contornos usam uma cópia dos caminhos locais e seguem os
    // movimentos do quadro pelo transform. Nenhum material ou collider da pista é editado.
    internal sealed class PulsoEsmeralda : IDisposable
    {
        private sealed class Caminho
        {
            internal Collider2D forma;
            internal Renderer visual;
            internal Vector2[] pontos;
            internal bool fechado, visivel;
            internal Matrix4x4 matriz;
        }

        private readonly Camera camera;
        private readonly List<Caminho> caminhos = new List<Caminho>();
        private readonly List<Sprite> sprites = new List<Sprite>();
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color32> cores = new List<Color32>();
        private readonly List<Vector2> uv = new List<Vector2>();
        private readonly List<int> indices = new List<int>();
        private readonly GameObject raiz;
        private readonly Transform fundo;
        private readonly List<(Transform objeto, float largura)> planos = new List<(Transform, float)>();
        private readonly Color luz;
        private float proporcao;
        private readonly int camada;
        private readonly float distancia, intensidade;
        private Mesh malha;
        private Material emissao;
        private Texture2D gradiente;
        private float espessura;
        private bool encerrado;

        internal PulsoEsmeralda(Scene cena, Camera camera, TesteDaPista pista, PainelDeEventos painel)
        {
            if (camera == null || !cena.IsValid() || !cena.isLoaded) return;
            this.camera = camera;
            var original = EnquadramentoDaPista.ObterFundoVisivel(camera, cena);
            int layer = original != null ? original.gameObject.layer : 0;
            for (int i = 0; i < 32 && (camera.cullingMask & (1 << layer)) == 0; i++) layer = i;
            camada = original != null ? original.sortingLayerID : 0;
            distancia = Mathf.Clamp(camera.WorldToViewportPoint(original != null ?
                original.transform.position : pista.transform.position).z,
                camera.nearClipPlane + .01f, camera.farClipPlane - .01f);
            raiz = new GameObject("D1 · Pulso Esmeralda") { hideFlags = HideFlags.DontSave, layer = layer };
            try
            {
                if (raiz.scene != cena) SceneManager.MoveGameObjectToScene(raiz, cena);
                fundo = Filho("Fundo temporário", raiz.transform).transform;
                var estilo = painel.Cores;
                Plano("Penumbra", Texture2D.whiteTexture, -8, 1, 1, 0,
                    new Color(.005f,.026f,.07f,Mathf.Clamp(painel.Penumbra * estilo.escurecimento,0,.95f)));
                Plano("Luz das laterais", painel.Iluminacao, -7, 1, 1, 0,
                    new Color(1,1,1,Mathf.Clamp01(.86f * estilo.molduraDark)));
                Plano("B2", painel.Simbolo, -6, 286f/454f, 232f/454f, 22f/454f,
                    new Color(1,1,1,.26f * estilo.marcaDAgua));
                luz = estilo.luzDaDark;
                intensidade = estilo.contornos;
                if (intensidade > 0f)
                {
                    foreach (var obj in cena.GetRootGameObjects())
                        foreach (var col in obj.GetComponentsInChildren<Collider2D>(true))
                            LerForma(col, pista.TransformDaLargada);
                    if (caminhos.Count != 0) CriarMalha();
                }
                Atualizar();
            }
            catch (Exception e)
            {
                // Uma falha de desenho nunca deve bloquear largada ou deixar um cenário parcial.
                Dispose();
                Debug.LogException(e);
            }
        }

        private GameObject Filho(string nome, Transform pai)
        {
            var filho = new GameObject(nome) { hideFlags = HideFlags.DontSave, layer = raiz.layer };
            filho.transform.SetParent(pai, false);
            return filho;
        }

        private void Plano(string nome, Texture2D imagem, int ordem, float largura, float altura, float y, Color cor)
        {
            if (imagem == null || cor.a <= 0f) return;
            Sprite sprite = Sprite.Create(imagem, new Rect(0,0,imagem.width,imagem.height),
                new Vector2(.5f,.5f), imagem.height, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontSave;
            sprites.Add(sprite);
            var plano = Filho(nome, fundo).AddComponent<SpriteRenderer>();
            plano.sprite = sprite;
            plano.color = cor;
            plano.sortingLayerID = camada;
            plano.sortingOrder = ordem;
            plano.transform.localPosition = new Vector3(0, y, 0);
            plano.transform.localScale = new Vector3(largura / sprite.bounds.size.x, altura, 1);
            if (ordem != -6) planos.Add((plano.transform, sprite.bounds.size.x));
        }

        private void LerForma(Collider2D c, Transform largada)
        {
            if (c.isTrigger || (largada != null && c.transform.IsChildOf(largada)) ||
                c.GetComponentInParent<Bolinha>(true) != null ||
                c.GetComponentInParent<Chegada>(true) != null ||
                c.GetComponentInParent<PontoDeRetorno>(true) != null) return;
            for (Transform t = c.transform; t != null; t = t.parent)
                if (t.name == "Parede esquerda" || t.name == "Parede direita" ||
                    t.name == "Teto" || t.name == "Teto de contenção") return;
            var visual = c.GetComponentInChildren<Renderer>(true) ?? c.GetComponentInParent<Renderer>(true);
            if (visual == null || visual.sortingOrder >= 10) return;
            void Adicionar(Vector2[] pontos, bool fechado = true)
            {
                if (pontos.Length < 2) return;
                for (int i = 0; i < pontos.Length; i++) pontos[i] += c.offset;
                caminhos.Add(new Caminho { forma = c, visual = visual, pontos = pontos, fechado = fechado });
            }
            switch (c)
            {
                case BoxCollider2D caixa:
                    Vector2 s = caixa.size * .5f;
                    Adicionar(new[] { -s, new Vector2(s.x,-s.y), s, new Vector2(-s.x,s.y) });
                    break;
                case PolygonCollider2D poligono:
                    for (int p = 0; p < poligono.pathCount; p++) Adicionar(poligono.GetPath(p));
                    break;
                case EdgeCollider2D linha:
                    Adicionar(linha.points, false);
                    break;
                case CircleCollider2D circulo:
                    Adicionar(Arcos(circulo.radius, Vector2.zero));
                    break;
                case CapsuleCollider2D capsula:
                    float raio = Mathf.Min(capsula.size.x, capsula.size.y) * .5f;
                    Adicionar(Arcos(raio, capsula.size * .5f - raio * Vector2.one));
                    break;
            }
        }

        private static Vector2[] Arcos(float raio, Vector2 trecho)
        {
            var pontos = new Vector2[40];
            for (int i=0;i<pontos.Length;i++)
            {
                float a = 2 * Mathf.PI * (i+.5f) / pontos.Length;
                float x = Mathf.Cos(a), y = Mathf.Sin(a);
                pontos[i] = new Vector2(raio*x+Mathf.Sign(x)*trecho.x, raio*y+Mathf.Sign(y)*trecho.y);
            }
            return pontos;
        }

        private void CriarMalha()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) { Debug.LogWarning("D1 · Sprites/Default indisponível para os contornos."); return; }
            gradiente = new Texture2D(2, 65, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            for (int y=0;y<65;y++)
            {
                float d = Mathf.Abs(y - 32) / 32f;
                float centro = 1f - Mathf.SmoothStep(0,1,Mathf.Clamp01(d * 5.1f));
                Color cor = Color.Lerp(luz, Color.Lerp(luz, Color.white, .52f), centro);
                cor.a = Mathf.Clamp01(intensidade * (.66f * centro + .33f * Mathf.Pow(1f-d,3)));
                gradiente.SetPixel(0,y,cor);
                gradiente.SetPixel(1,y,cor);
            }
            gradiente.Apply(false,true);
            emissao = new Material(shader) { mainTexture = gradiente, hideFlags = HideFlags.DontSave };
            malha = new Mesh { name = "Contornos D1", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32,
                hideFlags = HideFlags.DontSave };
            malha.MarkDynamic();
            GameObject trilhos = Filho("Contornos", raiz.transform);
            trilhos.AddComponent<MeshFilter>().sharedMesh = malha;
            var visual = trilhos.AddComponent<MeshRenderer>();
            visual.sharedMaterial = emissao;
            visual.sortingLayerID = camada;
            visual.sortingOrder = 6;
            visual.receiveShadows = false;
            visual.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        internal void Atualizar()
        {
            if (encerrado || raiz == null || camera == null || fundo == null) return;
            float h = 2f * camera.orthographicSize;
            fundo.SetPositionAndRotation(camera.ViewportToWorldPoint(new Vector3(.5f,.5f,distancia)),camera.transform.rotation);
            fundo.localScale = new Vector3(h, h, 1);
            if (!Mathf.Approximately(camera.aspect, proporcao))
            {
                proporcao = camera.aspect;
                foreach (var plano in planos) plano.objeto.localScale = new Vector3(proporcao / plano.largura,1,1);
            }
            if (malha == null) return;
            float nova = h * 5.1f / 454f;
            bool redesenhar = !Mathf.Approximately(espessura, nova);
            espessura = nova;
            foreach (var p in caminhos)
            {
                bool ativo = p.forma != null && p.forma.isActiveAndEnabled && p.visual != null &&
                    p.visual.enabled && !p.visual.forceRenderingOff && p.visual.gameObject.activeInHierarchy;
                if (ativo != p.visivel) redesenhar = true;
                p.visivel = ativo;
                if (!ativo) continue;
                var matriz = p.forma.transform.localToWorldMatrix;
                if (matriz != p.matriz) redesenhar = true;
                p.matriz = matriz;
            }
            if (!redesenhar) return;
            vertices.Clear(); cores.Clear(); uv.Clear(); indices.Clear();
            foreach (var p in caminhos)
                if (p.visivel) Tracar(p);
            malha.Clear();
            if (vertices.Count == 0) return;
            malha.SetVertices(vertices);
            malha.SetColors(cores);
            malha.SetUVs(0,uv);
            malha.SetTriangles(indices,0);
        }

        // Tira contínua com junções limitadas para não gerar pontas nas curvas fechadas.
        private void Tracar(Caminho p)
        {
            int n = p.pontos.Length;
            int baseDaTira = vertices.Count;
            Vector3 Ponto(int i) => p.matriz.MultiplyPoint3x4(p.pontos[(i+n)%n]);
            for (int i=0;i<n;i++)
            {
                Vector3 v = Ponto(i);
                Vector3 entrada = (v - Ponto(i-1)).normalized, saida = (Ponto(i+1)-v).normalized;
                if (!p.fechado && i == 0) entrada = saida;
                if (!p.fechado && i == n-1) saida = entrada;
                Vector3 tangente = (entrada + saida).normalized;
                Vector3 normal = new Vector3(-tangente.y,tangente.x,0) *
                    (espessura / Mathf.Max(.52f,Vector3.Dot(tangente,saida)));
                int a = vertices.Count, b = i+1 == n ? baseDaTira : a+2;
                vertices.Add(v-normal); vertices.Add(v+normal);
                cores.Add(Color.white); cores.Add(Color.white);
                uv.Add(new Vector2(.5f,0)); uv.Add(new Vector2(.5f,1));
                if (p.fechado || i+1<n)
                {
                    indices.Add(a); indices.Add(a+1); indices.Add(b);
                    indices.Add(b); indices.Add(a+1); indices.Add(b+1);
                }
            }
        }

        public void Dispose()
        {
            if (encerrado) return;
            encerrado = true;
            if (raiz != null) raiz.SetActive(false);
            ZappyVisual.Descartar(raiz);
            foreach (var sprite in sprites) ZappyVisual.Descartar(sprite);
            ZappyVisual.Descartar(malha);
            ZappyVisual.Descartar(emissao);
            ZappyVisual.Descartar(gradiente);
            caminhos.Clear();
        }
    }
}
