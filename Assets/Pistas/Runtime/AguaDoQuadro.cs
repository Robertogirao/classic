using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    [Serializable]
    public struct EnchimentoDaPista
    {
        [Min(0.1f), Tooltip("Segundos que a água leva para atingir o nível final antes da largada.")]
        public float segundos;
        [Range(0f, 1f), Tooltip("Fração da altura da arena ocupada pela água ao terminar de encher.")]
        public float nivelFinal;
        [Range(0f, 0.9f), Tooltip("Fração da gravidade compensada em uma bolinha totalmente submersa.")]
        public float empuxo;
        [Min(0f), Tooltip("Quanto a água desacelera as bolinhas submersas.")]
        public float resistencia;

        public static EnchimentoDaPista Padrao => new EnchimentoDaPista
        {
            segundos = 3.2f,
            nivelFinal = 0.86f,
            empuxo = 0.36f,
            resistencia = 1.2f
        };

        public bool Ativo => segundos > 0f && !float.IsInfinity(segundos) && nivelFinal > 0f;
    }

    [AddComponentMenu("")]
    internal sealed class AguaDoQuadro : MonoBehaviour
    {
        private const int Segmentos = 64;
        private const int PontosPorColuna = 4;
        private static readonly Color32[] Cores =
        {
            new Color32(17, 75, 151, 133),
            new Color32(24, 129, 194, 111),
            new Color32(59, 182, 221, 124),
            new Color32(177, 245, 255, 218)
        };

        private readonly Vector3[] vertices = new Vector3[(Segmentos + 1) * PontosPorColuna];
        private TesteDaPista pista;
        private Rect area;
        private EnchimentoDaPista ajustes;
        private Mesh malha;
        private Material material;
        private MeshRenderer visual;
        private float alturaDaAgua;
        private bool aplicarForcas;

        internal static AguaDoQuadro Criar(TesteDaPista pista, Camera camera, EnchimentoDaPista ajustes)
        {
            if (camera == null || !camera.orthographic)
                return null;

            Scene cena = pista.gameObject.scene;
            SpriteRenderer fundo = EnquadramentoDaPista.ObterFundoVisivel(camera, cena);
            Rect area = AreaDaAgua(camera, cena, fundo);
            Shader shader = Shader.Find("Sprites/Default");
            if (area.width <= 0f || area.height <= 0f || shader == null)
                return null;

            var objeto = new GameObject("Água do quadro")
            {
                layer = fundo != null ? fundo.gameObject.layer : pista.gameObject.layer
            };
            SceneManager.MoveGameObjectToScene(objeto, cena);
            objeto.transform.position = new Vector3(area.xMin, area.yMin,
                fundo != null ? fundo.transform.position.z : pista.transform.position.z);

            var agua = objeto.AddComponent<AguaDoQuadro>();
            agua.pista = pista;
            agua.area = area;
            agua.ajustes = ajustes;
            agua.CriarVisual(fundo, shader);
            return agua;
        }

        private static Rect AreaDaAgua(Camera camera, Scene cena, SpriteRenderer fundo)
        {
            if (ContencaoDaArena.EncontrarArena(cena, out BoxCollider2D esquerda, out BoxCollider2D direita) is Transform arena)
            {
                Bounds e = esquerda.bounds;
                Bounds d = direita.bounds;
                float topo = ContencaoDaArena.ObterTetoDaArena(arena, out BoxCollider2D teto)
                    ? teto.bounds.min.y : Mathf.Min(e.max.y, d.max.y);
                float baseDaPista = fundo != null ? fundo.bounds.min.y : Mathf.Min(e.min.y, d.min.y);
                if (d.min.x > e.max.x && topo > baseDaPista)
                    return Rect.MinMaxRect(e.max.x, baseDaPista, d.min.x, topo);
            }

            if (fundo != null && fundo.bounds.size.x > 0f && fundo.bounds.size.y > 0f)
                return Rect.MinMaxRect(fundo.bounds.min.x, fundo.bounds.min.y, fundo.bounds.max.x, fundo.bounds.max.y);

            Vector3 centro = camera.transform.position;
            float meiaAltura = camera.orthographicSize;
            float meiaLargura = meiaAltura * camera.aspect;
            return Rect.MinMaxRect(centro.x - meiaLargura, centro.y - meiaAltura,
                centro.x + meiaLargura, centro.y + meiaAltura);
        }

        internal IEnumerator EncherAntesDaLargada(float esperaNaLargada)
        {
            float inicio = Time.unscaledTime;
            float duracao = Mathf.Max(ajustes.segundos, esperaNaLargada);
            float alturaFinal = area.height * Mathf.Clamp01(ajustes.nivelFinal);
            while (this != null && pista != null && pista.isActiveAndEnabled)
            {
                float tempo = Time.unscaledTime - inicio;
                alturaDaAgua = Mathf.SmoothStep(0f, alturaFinal, Mathf.Clamp01(tempo / ajustes.segundos));
                if (tempo >= duracao)
                    break;
                yield return null;
            }
            // Mostra o nível já completo com as bolinhas ainda presas por um quadro.
            yield return null;
            aplicarForcas = true;
        }

        private void FixedUpdate()
        {
            if (!aplicarForcas || pista == null || !pista.isActiveAndEnabled || pista.RodadaConcluida)
                return;

            float nivel = area.yMin + alturaDaAgua;
            float empuxo = Mathf.Clamp(ajustes.empuxo, 0f, 0.9f);
            float resistencia = Mathf.Clamp(ajustes.resistencia, 0f, 1f / Time.fixedDeltaTime);
            foreach (Bolinha bolinha in pista.BolinhasEmPista)
            {
                if (bolinha == null || !bolinha.Corpo.simulated)
                    continue;

                Bounds esfera = bolinha.Circulo.bounds;
                if (esfera.size.y <= 0f || esfera.center.x < area.xMin || esfera.center.x > area.xMax || esfera.max.y < area.yMin)
                    continue;

                float submersao = Mathf.Clamp01((nivel - esfera.min.y) / esfera.size.y);
                if (submersao <= 0f)
                    continue;

                Rigidbody2D corpo = bolinha.Corpo;
                Vector2 aceleracao = -Physics2D.gravity * (corpo.gravityScale * empuxo)
                    - corpo.linearVelocity * resistencia;
                corpo.AddForce(aceleracao * (corpo.mass * submersao), ForceMode2D.Force);
            }
        }

        private void CriarVisual(SpriteRenderer fundo, Shader shader)
        {
            var triangulos = new int[Segmentos * (PontosPorColuna - 1) * 6];
            var cores = new Color32[vertices.Length];
            int indice = 0;
            for (int coluna = 0; coluna <= Segmentos; coluna++)
            {
                for (int linha = 0; linha < PontosPorColuna; linha++)
                {
                    int ponto = coluna * PontosPorColuna + linha;
                    cores[ponto] = Cores[linha];
                    if (coluna == Segmentos || linha == PontosPorColuna - 1)
                        continue;

                    triangulos[indice++] = ponto;
                    triangulos[indice++] = ponto + 1;
                    triangulos[indice++] = ponto + PontosPorColuna;
                    triangulos[indice++] = ponto + 1;
                    triangulos[indice++] = ponto + PontosPorColuna + 1;
                    triangulos[indice++] = ponto + PontosPorColuna;
                }
            }

            malha = new Mesh { name = "Superfície da água" };
            malha.MarkDynamic();
            malha.vertices = vertices;
            malha.colors32 = cores;
            malha.triangles = triangulos;
            gameObject.AddComponent<MeshFilter>().sharedMesh = malha;

            material = new Material(shader) { mainTexture = Texture2D.whiteTexture };
            visual = gameObject.AddComponent<MeshRenderer>();
            visual.sharedMaterial = material;
            visual.sortingLayerID = fundo != null ? fundo.sortingLayerID : SortingLayer.layers[0].id;
            visual.sortingOrder = fundo != null ? Mathf.Min(short.MaxValue, fundo.sortingOrder + 2) : short.MinValue + 1;
            visual.enabled = false;
        }

        private void LateUpdate()
        {
            visual.enabled = alturaDaAgua > 0.001f;
            if (!visual.enabled)
                return;

            float tempo = Time.unscaledTime;
            float tamanhoDaOnda = Mathf.Min(1f, alturaDaAgua * 3f);
            for (int coluna = 0; coluna <= Segmentos; coluna++)
            {
                float x = area.width * coluna / Segmentos;
                float onda = 0.047f * Mathf.Sin(x * 1.23f + tempo * 3.9f)
                    + 0.023f * Mathf.Sin(x * 2.30f - tempo * 2.7f);
                float topo = alturaDaAgua + onda * tamanhoDaOnda;
                int indice = coluna * PontosPorColuna;
                vertices[indice] = new Vector3(x, 0f);
                vertices[indice + 1] = new Vector3(x, topo * 0.65f);
                vertices[indice + 2] = new Vector3(x, Mathf.Max(topo * 0.72f, topo - 0.046f));
                vertices[indice + 3] = new Vector3(x, topo);
            }
            malha.vertices = vertices;
            malha.RecalculateBounds();
        }

        private void OnDestroy()
        {
            ZappyVisual.Descartar(material);
            ZappyVisual.Descartar(malha);
        }
    }
}
