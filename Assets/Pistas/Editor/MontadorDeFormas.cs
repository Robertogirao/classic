using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace PistasModulares
{
    internal static partial class MontadorDePistas
    {
        private const string Formas = Raiz + "/Prefabs/Formas";
        private const string MenuFormas = "Pistas/Mostrar formas geométricas";

        internal readonly struct FormaPronta
        {
            internal readonly string Nome;
            internal readonly Color Cor;
            internal readonly Vector2[] Pontas;
            internal readonly Vector2[] Curvas;
            internal readonly float ProporcaoDoFuro;

            internal FormaPronta(string nome, Color cor, params Vector2[] pontas)
                : this(nome, cor, pontas, new Vector2[pontas.Length]) { }

            internal FormaPronta(string nome, Color cor, Vector2[] pontas, Vector2[] curvas, float proporcaoDoFuro = 0f)
            {
                Nome = nome;
                Cor = cor;
                Pontas = pontas;
                Curvas = curvas;
                ProporcaoDoFuro = proporcaoDoFuro;
            }
        }

        [MenuItem(MenuFormas, false, 10)]
        private static void MostrarFormas()
        {
            MostrarPasta(Formas);
        }

        private static void PrepararFormas()
        {
            Material material = PrepararMaterialDasFormas();
            foreach (FormaPronta forma in FormasDaBiblioteca())
                CriarPrefab($"{Formas}/{forma.Nome}.prefab", () => MontarForma(forma.Nome, material, forma.Cor, new[] { forma.Pontas }));
        }

        private static FormaPronta[] FormasDaBiblioteca()
        {

            Color azul = new Color32(109, 145, 251, 255);
            Color violeta = new Color32(142, 114, 251, 255);
            return new FormaPronta[]
            {
                new("Triângulo", Fixa, new Vector2(-1f, -0.48f), new Vector2(1f, -0.48f), new Vector2(0f, 0.7f)),
                new("Quadrado", azul,
                    new Vector2(-0.65f, -0.65f), new Vector2(0.65f, -0.65f),
                    new Vector2(0.65f, 0.65f), new Vector2(-0.65f, 0.65f)),
                new("Retângulo", Fixa,
                    new Vector2(-1.2f, -0.27f), new Vector2(1.2f, -0.27f),
                    new Vector2(1.2f, 0.27f), new Vector2(-1.2f, 0.27f)),
                new("Losango", violeta,
                    new Vector2(-0.9f, 0f), new Vector2(0f, -0.52f), new Vector2(0.9f, 0f), new Vector2(0f, 0.52f)),
                new("Trapézio", azul,
                    new Vector2(-1.14f, -0.45f), new Vector2(1.14f, -0.45f),
                    new Vector2(0.67f, 0.45f), new Vector2(-0.67f, 0.45f)),
                new("Pentágono", violeta, PontasEmCirculo(5, 0.82f)),
                new("Hexágono", Fixa, PontasEmCirculo(6, 0.87f)),
                new("Octógono", azul, PontasEmCirculo(8, 0.85f)),
                new("Estrela", MarcaDeLargada, PontasEmCirculo(10, 1f, 0.48f)),
                new("Seta", violeta,
                    new Vector2(-1.2f, -0.24f), new Vector2(0.12f, -0.24f), new Vector2(0.12f, -0.63f),
                    new Vector2(1.2f, 0f), new Vector2(0.12f, 0.63f), new Vector2(0.12f, 0.24f),
                    new Vector2(-1.2f, 0.24f))
            };
        }

        internal static FormaPronta[] ObterFormasProntas()
        {
            const float raio = 0.85f;
            Vector2[] circulo = PontasEmCirculo(8, raio);
            var curvasDoCirculo = new Vector2[circulo.Length];
            for (int i = 0; i < circulo.Length; i++)
            {
                Vector2 meio = (circulo[i] + circulo[(i + 1) % circulo.Length]) * 0.5f;
                curvasDoCirculo[i] = meio.normalized * raio - meio;
            }

            Vector2[] rampa =
            {
                new(-1.65f, -0.72f), new(1.65f, -0.72f), new(1.65f, -0.40f), new(-1.65f, 0.72f)
            };
            var modelos = new List<FormaPronta>
            {
                new("Círculo", Fixa, circulo, curvasDoCirculo),
                new("Rampa reta", Fixa, rampa),
                new("Rampa curva", Fixa, rampa, new[] { Vector2.zero, Vector2.zero, new Vector2(0f, -0.26f), Vector2.zero })
            };
            modelos.AddRange(FormasDaBiblioteca());
            modelos.Add(new FormaPronta("Anel", Fixa, circulo, curvasDoCirculo, proporcaoDoFuro: 0.58f));
            return modelos.ToArray();
        }

        private static Vector2[] PontasEmCirculo(int quantidade, float raio, float? raioInterno = null)
        {
            var pontas = new Vector2[quantidade];
            for (int i = 0; i < quantidade; i++)
            {
                float angulo = Mathf.PI * (0.5f + 2f * i / quantidade);
                float distancia = i % 2 == 0 ? raio : raioInterno ?? raio;
                pontas[i] = new Vector2(Mathf.Cos(angulo), Mathf.Sin(angulo)) * distancia;
            }
            return pontas;
        }

        internal static GameObject SalvarFormaDaOficina(string nome, Color cor, Vector2[] pontas, Vector2[] curvas,
            FormaGeometrica.Composicao composicao, Vector2[][] partesCompostas, MovimentoDeObstaculo.Configuracao movimento = null)
        {
            var contorno = new List<Vector2>();
            ContornoComCurvas.Amostrar(pontas, curvas, contorno);
            if (!TriangulacaoDaForma.Tentar(contorno, new List<int>()))
                throw new ArgumentException("Feche uma forma com área e bordas que não se cruzem.");
            if (composicao.Ativa && (partesCompostas == null || partesCompostas.Length == 0))
                throw new ArgumentException("A composição precisa ter área para ser salva.");
            Vector2[][] caminhos = composicao.Ativa ? partesCompostas : new[] { contorno.ToArray() };

            nome ??= "";
            foreach (char caractere in Path.GetInvalidFileNameChars())
                nome = nome.Replace(caractere, '_');
            nome = nome.Trim().TrimEnd(' ', '.');
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Dê um nome à peça.");

            if (!AssetDatabase.IsValidFolder(Pecas) || !AssetDatabase.IsValidFolder(Materiais))
            {
                Directory.CreateDirectory(Pecas);
                Directory.CreateDirectory(Materiais);
                AssetDatabase.Refresh();
            }
            CriarMaterial("Liso", 0.035f, 0.14f);
            Material material = PrepararMaterialDasFormas();
            string caminho = AssetDatabase.GenerateUniqueAssetPath($"{Pecas}/{nome}.prefab");

            EmCenaTemporaria(() => CriarPrefab(caminho, () =>
            {
                GameObject objeto = MontarForma(Path.GetFileNameWithoutExtension(caminho), material, cor, caminhos);
                if (movimento != null)
                {
                    objeto.AddComponent<MovimentoDeObstaculo>().Configurar(movimento);
                    objeto.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                }
                Physics2D.SyncTransforms();
                var colisor = objeto.GetComponent<PolygonCollider2D>();
                if (colisor.shapeCount == 0 || colisor.errorState != ColliderErrorState2D.None)
                    throw new InvalidOperationException("O Unity não conseguiu gerar a colisão. Separe os vértices muito próximos.");
                objeto.GetComponent<FormaGeometrica>().GuardarDesenhoDaOficina(pontas, curvas, composicao);
                return objeto;
            }));
            return AssetDatabase.LoadAssetAtPath<GameObject>(caminho);
        }

        private static Material PrepararMaterialDasFormas()
        {
            string caminho = Materiais + "/Formas Geometricas.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (material == null)
            {
                Shader acabamento = AssetDatabase.LoadAssetAtPath<Shader>(Materiais + "/Facetas Zappy.shader");
                material = new Material(acabamento != null ? acabamento : Shader.Find("Sprites/Default"));
                if (acabamento != null)
                    material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Materiais + "/Facetas Zappy.png");
                AssetDatabase.CreateAsset(material, caminho);
            }
            return material;
        }

        private static GameObject MontarForma(string nome, Material material, Color cor, Vector2[][] caminhos)
        {
            GameObject objeto = Novo(nome);
            var colisor = objeto.AddComponent<PolygonCollider2D>();
            colisor.pathCount = caminhos.Length;
            for (int i = 0; i < caminhos.Length; i++)
                colisor.SetPath(i, caminhos[i]);
            colisor.sharedMaterial = Material("Liso");

            var visual = objeto.AddComponent<MeshRenderer>();
            visual.sharedMaterial = material;
            visual.sortingOrder = 1;
            visual.shadowCastingMode = ShadowCastingMode.Off;
            visual.receiveShadows = false;
            var grupo = objeto.AddComponent<SortingGroup>();
            grupo.sortingLayerID = visual.sortingLayerID;
            grupo.sortingOrder = visual.sortingOrder;
            objeto.AddComponent<FormaGeometrica>().DefinirCor(cor);
            objeto.GetComponent<MeshFilter>().sharedMesh = null;
            return objeto;
        }
    }
}
