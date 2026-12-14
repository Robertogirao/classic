using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    internal sealed partial class AguaDoQuadro
    {
        private const int Segmentos = 96;
        private const int PontosPorColuna = 4;
        private const int LimiteDeOndas = 24;
        private const int BolhasPorOnda = 3;
        private const float DuracaoDaOnda = 0.76f;
        private const float DuracaoDasBolhas = 0.78f;
        private const int FilaDaAgua = 3150;
        private static readonly int TempoDaAgua = Shader.PropertyToID("_TempoDaAgua");
        private static readonly Color32[] CoresDaAgua =
        {
            new Color32(13, 52, 106, 127),
            new Color32(20, 125, 155, 102),
            new Color32(60, 183, 199, 88),
            new Color32(195, 249, 248, 230)
        };

        private static class ArteDaAgua
        {
            internal static readonly Shader SpriteShader = Shader.Find("Sprites/Default");
            internal static readonly Shader Agua = Resources.Load<Shader>("Zappy/AguaDoQuadro");
            internal static readonly Texture2D Reflexos = Resources.Load<Texture2D>("Zappy/ReflexosDaAgua");
            internal static readonly Texture2D Bolha = Resources.Load<Texture2D>("Zappy/BolhaDaAgua");
        }

        private struct OndaDeEntrada
        {
            internal float x;
            internal float y;
            internal float raio;
            internal float instante;
            internal float intensidade;
        }

        private readonly Vector3[] vertices = new Vector3[(Segmentos + 1) * PontosPorColuna];
        private readonly Vector2[] profundidade = new Vector2[(Segmentos + 1) * PontosPorColuna];
        private readonly OndaDeEntrada[] ondas = new OndaDeEntrada[LimiteDeOndas];
        private readonly HashSet<Bolinha> submersas = new HashSet<Bolinha>();
        private readonly Vector3[] verticesDasBolhas = new Vector3[LimiteDeOndas * BolhasPorOnda * 4];
        private readonly Color32[] coresDasBolhas = new Color32[LimiteDeOndas * BolhasPorOnda * 4];
        private int proximaOnda;
        private Mesh malha;
        private Mesh malhaDasBolhas;
        private Material material;
        private Material materialDasBolhas;
        private MeshRenderer visual;
        private MeshRenderer visualDasBolhas;
        private bool usaShaderDaAgua;

        private void CriarVisual(Shader shaderWater = null)
        {
            var triangulos = new int[Segmentos * (PontosPorColuna - 1) * 6];
            var cores = new Color32[vertices.Length];
            int indice = 0;
            for (int coluna = 0; coluna <= Segmentos; coluna++)
            {
                for (int linha = 0; linha < PontosPorColuna; linha++)
                {
                    int ponto = coluna * PontosPorColuna + linha;
                    cores[ponto] = CoresDaAgua[linha];
                    if (coluna < Segmentos && linha < PontosPorColuna - 1)
                        PreencherQuadricula(triangulos, ref indice, ponto, ponto + 1,
                            ponto + PontosPorColuna, ponto + PontosPorColuna + 1);
                }
            }

            malha = new Mesh { name = "Superfície da água" };
            malha.MarkDynamic();
            malha.vertices = vertices;
            malha.colors32 = cores;
            malha.triangles = triangulos;

            usaShaderDaAgua = shaderWater == null && ArteDaAgua.Agua != null && ArteDaAgua.Agua.isSupported;
            material = new Material(shaderWater != null ? shaderWater : (usaShaderDaAgua ? ArteDaAgua.Agua : ArteDaAgua.SpriteShader))
            {
                mainTexture = usaShaderDaAgua ? (ArteDaAgua.Reflexos ?? Texture2D.blackTexture) : Texture2D.whiteTexture,
                renderQueue = FilaDaAgua
            };
            visual = PrepararRenderizador(gameObject, malha, material, short.MaxValue - 1);
            if (shaderWater == null && ArteDaAgua.Bolha != null)
                CriarVisualDasBolhas();
        }

        private void CriarVisualDasBolhas()
        {
            var uv = new Vector2[verticesDasBolhas.Length];
            var indices = new int[LimiteDeOndas * BolhasPorOnda * 6];
            int indice = 0;
            for (int i = 0; i < uv.Length; i += 4)
            {
                uv[i] = Vector2.zero;
                uv[i + 1] = Vector2.up;
                uv[i + 2] = Vector2.right;
                uv[i + 3] = Vector2.one;
                PreencherQuadricula(indices, ref indice, i, i + 1, i + 2, i + 3);
            }

            malhaDasBolhas = new Mesh { name = "Bolhas do mergulho" };
            malhaDasBolhas.MarkDynamic();
            malhaDasBolhas.vertices = verticesDasBolhas;
            malhaDasBolhas.uv = uv;
            malhaDasBolhas.triangles = indices;
            materialDasBolhas = new Material(ArteDaAgua.SpriteShader)
            {
                mainTexture = ArteDaAgua.Bolha,
                renderQueue = FilaDaAgua + 1
            };
            var objeto = new GameObject("Bolhas da água") { layer = gameObject.layer };
            objeto.transform.SetParent(transform, false);
            visualDasBolhas = PrepararRenderizador(objeto, malhaDasBolhas, materialDasBolhas, short.MaxValue);
        }

        private static MeshRenderer PrepararRenderizador(GameObject objeto, Mesh malha, Material material, int ordem)
        {
            objeto.AddComponent<MeshFilter>().sharedMesh = malha;
            var renderizador = objeto.AddComponent<MeshRenderer>();
            renderizador.sharedMaterial = material;
            SortingLayer[] camadas = SortingLayer.layers;
            renderizador.sortingLayerID = camadas[camadas.Length - 1].id;
            renderizador.sortingOrder = ordem;
            renderizador.enabled = false;
            return renderizador;
        }

        private static void PreencherQuadricula(int[] indices, ref int indice, int a, int b, int c, int d)
        {
            indices[indice++] = a;
            indices[indice++] = b;
            indices[indice++] = c;
            indices[indice++] = b;
            indices[indice++] = d;
            indices[indice++] = c;
        }

        private float TempoDaSuperficie => pista != null ? pista.RelogioDoAmbiente : Time.unscaledTime;

        private void LateUpdate()
        {
            visual.enabled = alturaDaAgua > 0.001f;
            if (!visual.enabled)
                return;

            float tempo = TempoDaSuperficie;
            RegistrarEntradas(tempo);
            if (usaShaderDaAgua)
                material.SetFloat(TempoDaAgua, tempo);

            for (int coluna = 0; coluna <= Segmentos; coluna++)
            {
                float x = area.width * coluna / Segmentos;
                float topo = AlturaDaSuperficie(x, tempo);
                float limiteDoBrilho = Mathf.Max(topo * 0.72f, topo - 0.046f);
                int indice = coluna * PontosPorColuna;
                DefinirVertice(indice, x, 0f, topo);
                DefinirVertice(indice + 1, x, topo * 0.65f, topo);
                DefinirVertice(indice + 2, x, limiteDoBrilho, topo);
                DefinirVertice(indice + 3, x, topo, topo);
            }
            malha.vertices = vertices;
            malha.uv = profundidade;
            malha.RecalculateBounds();
            AtualizarBolhas(tempo);
            DesenharBolhasDeAr();
        }

        private void DefinirVertice(int indice, float x, float y, float topo)
        {
            vertices[indice] = new Vector3(x, y);
            profundidade[indice] = new Vector2(topo - y, 0f);
        }

        private void RegistrarEntradas(float tempo)
        {
            if (pista == null || pista.RodadaConcluida)
                return;

            foreach (Bolinha bolinha in pista.BolinhasEmPista)
            {
                if (bolinha == null || !bolinha.gameObject.activeInHierarchy)
                    continue;

                CircleCollider2D circulo = bolinha.Circulo;
                Vector3 centro = circulo.transform.TransformPoint(circulo.offset);
                Vector3 escala = circulo.transform.lossyScale;
                float raio = circulo.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.y));
                float x = centro.x - area.xMin;
                float y = centro.y - area.yMin;
                float nivel = AlturaNatural(x, tempo);
                if (x < 0f || x > area.width || y < -raio || y - raio >= nivel)
                {
                    submersas.Remove(bolinha);
                    continue;
                }

                float queda = bolinha.Corpo.simulated ? -bolinha.Corpo.linearVelocity.y : 0f;
                float margem = Mathf.Max(0.1f, queda * Time.deltaTime);
                if (submersas.Add(bolinha) && (!aplicarForcas || queda > 0.35f) && y + raio >= nivel - margem)
                {
                    ondas[proximaOnda] = new OndaDeEntrada
                    {
                        x = x, y = nivel, raio = raio, instante = tempo,
                        intensidade = Mathf.Clamp(queda * 0.18f, 0.18f, 1f)
                    };
                    proximaOnda = (proximaOnda + 1) % ondas.Length;
                }
            }
        }

        private float AlturaNatural(float x, float tempo)
        {
            float onda = 0.044f * Mathf.Sin(x * 1.23f + tempo * 3.8f)
                + 0.019f * Mathf.Sin(x * 2.30f - tempo * 2.7f);
            return alturaDaAgua + onda * Mathf.Min(1f, alturaDaAgua * 3f);
        }

        private float AlturaDaSuperficie(float x, float tempo)
        {
            float deslocamento = 0f;
            foreach (OndaDeEntrada onda in ondas)
            {
                float idade = tempo - onda.instante;
                if (onda.intensidade <= 0f || idade >= DuracaoDaOnda)
                    continue;

                float distancia = Mathf.Abs(x - onda.x) - idade * 2.25f;
                float faixa = Mathf.Clamp01(1f - Mathf.Abs(distancia) / 0.52f);
                deslocamento -= 0.13f * Mathf.Cos(distancia * 8.5f) * faixa * onda.intensidade * (1f - idade / DuracaoDaOnda);
            }
            return Mathf.Max(0.001f, AlturaNatural(x, tempo) + Mathf.Clamp(deslocamento, -0.17f, 0.17f));
        }

        private void AtualizarBolhas(float tempo)
        {
            if (visualDasBolhas == null)
                return;

            bool temBolhas = false;
            for (int i = 0; i < ondas.Length; i++)
            {
                OndaDeEntrada onda = ondas[i];
                for (int j = 0; j < BolhasPorOnda; j++)
                {
                    float idade = tempo - onda.instante - j * 0.04f;
                    float raio = onda.raio * (0.23f + j * 0.04f);
                    float x = onda.x + onda.raio * (j - 1f) + 0.09f * Mathf.Sin(idade * 8f + j);
                    float y = onda.y - onda.raio * (1.3f + j * 0.65f) + idade * (0.53f + j * 0.07f);
                    int indice = (i * BolhasPorOnda + j) * 4;
                    bool visivel = onda.intensidade > 0f && idade >= 0f && idade < DuracaoDasBolhas &&
                        x - raio > 0f && x + raio < area.width && y - raio > 0f && y + raio < AlturaDaSuperficie(x, tempo);
                    if (visivel)
                    {
                        verticesDasBolhas[indice] = new Vector3(x - raio, y - raio);
                        verticesDasBolhas[indice + 1] = new Vector3(x - raio, y + raio);
                        verticesDasBolhas[indice + 2] = new Vector3(x + raio, y - raio);
                        verticesDasBolhas[indice + 3] = new Vector3(x + raio, y + raio);
                        temBolhas = true;
                    }
                    byte opacidade = visivel ? (byte)(210f * (1f - idade / DuracaoDasBolhas)) : (byte)0;
                    var cor = new Color32(211, 255, 252, opacidade);
                    for (int v = 0; v < 4; v++)
                        coresDasBolhas[indice + v] = cor;
                }
            }

            visualDasBolhas.enabled = temBolhas;
            if (!temBolhas)
                return;

            malhaDasBolhas.vertices = verticesDasBolhas;
            malhaDasBolhas.colors32 = coresDasBolhas;
            malhaDasBolhas.RecalculateBounds();
        }

        private void OnDestroy()
        {
            setas?.Descartar();
            ZappyVisual.Descartar(spriteDaBolhaDeAr);
            ZappyVisual.Descartar(materialDaBolhaDeAr);
            ZappyVisual.Descartar(material);
            ZappyVisual.Descartar(materialDasBolhas);
            ZappyVisual.Descartar(malha);
            ZappyVisual.Descartar(malhaDasBolhas);
        }
    }
}
