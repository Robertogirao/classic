using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed class BibliotecaDeQuadros : EditorWindow
    {
        private const string Pasta = "Assets/Pistas/Quadros";
        private const string PastaCenas = "Assets/Pistas/Cenas";
        private static readonly IComparer<string> OrdemDosNomes = Comparer<string>.Create(EditorUtility.NaturalCompare);
        [SerializeField] private string nome;
        [SerializeField] private string categoria;
        [SerializeField] private int minimo;
        [SerializeField] private int maximo;
        [SerializeField] private bool mostrarDetalhes;
        [SerializeField] private Vector2 rolagem;
        private Scene cenaEditada;

        [MenuItem("Pistas/Salvar quadro na biblioteca", false, 20)]
        private static void Abrir()
        {
            var janela = GetWindow<BibliotecaDeQuadros>("Biblioteca de quadros");
            janela.CarregarCampos(SceneManager.GetActiveScene(), Registros());
            janela.minSize = new Vector2(430f, 300f);
        }

        private void CarregarCampos(Scene cena, QuadroSalvo[] registros)
        {
            cenaEditada = cena;
            QuadroSalvo registro = registros.FirstOrDefault(quadro =>
                quadro.Cena != null && AssetDatabase.GetAssetPath(quadro.Cena) == cena.path);
            nome = registro != null ? registro.Nome : cena.name;
            categoria = registro != null ? registro.Categoria : "Geral";
            minimo = registro != null ? registro.Minimo : 2;
            maximo = registro != null ? registro.Maximo : 20;
        }

        private void OnGUI()
        {
            Scene cena = SceneManager.GetActiveScene();
            QuadroSalvo[] registros = Registros();
            if (cenaEditada != cena)
                CarregarCampos(cena, registros);

            nome = EditorGUILayout.TextField("Nome", nome);
            mostrarDetalhes = EditorGUILayout.Foldout(mostrarDetalhes, "Detalhes do quadro", true);
            if (mostrarDetalhes)
            {
                categoria = EditorGUILayout.TextField("Categoria", categoria);
                minimo = EditorGUILayout.IntSlider("Mínimo recomendado", minimo, 1, TesteDaPista.MaximoDeBolinhas);
                maximo = EditorGUILayout.IntSlider("Máximo recomendado", maximo, minimo, TesteDaPista.MaximoDeBolinhas);
            }

            string proximoNome = ProximoNomeDaCopia(registros);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode || !cena.IsValid()))
            {
                using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(nome)))
                    if (GUILayout.Button(new GUIContent("Cadastrar ou atualizar esta cena", "Salva a cena aberta e atualiza o cadastro dela.")))
                        Salvar(cena, false);

                using (new EditorGUI.DisabledScope(proximoNome == null))
                    if (GUILayout.Button(new GUIContent($"Criar cópia como novo quadro · {proximoNome}",
                            "Cria uma cópia da cena e cadastra o quadro com o próximo número da biblioteca.")))
                        Salvar(cena, true);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Quadros salvos ({registros.Length})", EditorStyles.boldLabel);
            rolagem = EditorGUILayout.BeginScrollView(rolagem);
            foreach (QuadroSalvo quadro in registros.OrderBy(NomeDoQuadro, OrdemDosNomes))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    string caminho = quadro.Cena != null ? AssetDatabase.GetAssetPath(quadro.Cena) : "";
                    string titulo = NomeDoQuadro(quadro);
                    string local = string.IsNullOrEmpty(caminho) ? "Cena ausente" : caminho;
                    EditorGUILayout.LabelField(new GUIContent(titulo, $"{titulo}\n{local}"));
                    if (GUILayout.Button(new GUIContent("Cadastro", "Seleciona o arquivo .asset deste quadro no painel Project."), GUILayout.Width(68f)))
                    {
                        Selection.activeObject = quadro;
                        EditorGUIUtility.PingObject(quadro);
                    }
                    using (new EditorGUI.DisabledScope(quadro.Cena == null || EditorApplication.isPlayingOrWillChangePlaymode))
                    {
                        if (GUILayout.Button("Abrir", GUILayout.Width(65f)) &&
                            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                            EditorSceneManager.OpenScene(caminho);
                    }
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void Salvar(Scene cena, bool comoNovo)
        {
            if (cena.GetRootGameObjects().Any(r => r.GetComponentInChildren<ArenaFire>(true) != null ||
                                                   r.GetComponentInChildren<PecaFire>(true) != null))
            {
                EditorUtility.DisplayDialog("FIRE", "Salve os quadros FIRE em Pistas → FIRE → Oficina e quadros.", "OK");
                return;
            }
            if (cena.GetRootGameObjects().Any(r => r.GetComponentInChildren<ArenaWater>(true) != null ||
                                                   r.GetComponentInChildren<PecaWater>(true) != null))
            {
                EditorUtility.DisplayDialog("WATER", "Salve os quadros WATER em Pistas → WATER → Oficina e quadros.", "OK");
                return;
            }
            if (!cena.GetRootGameObjects().Any(raiz => raiz.GetComponentInChildren<TesteDaPista>() != null))
            {
                EditorUtility.DisplayDialog("Salvar quadro", "Abra uma cena que tenha o objeto Teste da pista.", "OK");
                return;
            }

            string nomeDoQuadro = nome;
            string caminho;
            if (comoNovo)
            {
                if (!AssetDatabase.IsValidFolder(PastaCenas))
                    AssetDatabase.CreateFolder("Assets/Pistas", "Cenas");

                nomeDoQuadro = ProximoNomeDaCopia(Registros());
                if (nomeDoQuadro == null)
                {
                    EditorUtility.DisplayDialog("Salvar quadro", "A sequência chegou ao último número suportado.", "OK");
                    return;
                }

                caminho = $"{PastaCenas}/{nomeDoQuadro}.unity";
                if (!EditorSceneManager.SaveScene(cena, caminho, true))
                    return;
            }
            else
            {
                if (!EditorSceneManager.SaveScene(cena))
                    return;
                caminho = cena.path;
            }

            QuadroSalvo registro = Registrar(caminho, nomeDoQuadro, categoria, minimo, maximo);
            if (registro == null)
                EditorUtility.DisplayDialog("Salvar quadro", "A cena foi salva, mas o Unity não conseguiu cadastrá-la.", "OK");
            else
                EditorGUIUtility.PingObject(registro);
        }

        private static string NomeDoQuadro(QuadroSalvo quadro)
        {
            return string.IsNullOrWhiteSpace(quadro.Nome) ? quadro.name : quadro.Nome.Trim();
        }

        private static string ProximoNomeDaCopia(QuadroSalvo[] registros)
        {
            long numero = registros.Select(quadro => NumeroInicial(NomeDoQuadro(quadro))).DefaultIfEmpty(0L).Max();
            while (numero < long.MaxValue)
            {
                string candidato = (++numero).ToString(CultureInfo.InvariantCulture);
                string cena = $"{PastaCenas}/{candidato}.unity";
                string cadastro = $"{Pasta}/{candidato}.asset";
                if (CaminhoLivre(cena) && CaminhoLivre(cadastro))
                    return candidato;
            }

            return null;
        }

        private static bool CaminhoLivre(string caminho)
        {
            return !File.Exists(caminho) && !File.Exists(caminho + ".meta") &&
                AssetDatabase.GenerateUniqueAssetPath(caminho) == caminho;
        }

        private static long NumeroInicial(string titulo)
        {
            int fim = 0;
            while (fim < titulo.Length && titulo[fim] >= '0' && titulo[fim] <= '9')
                fim++;

            return long.TryParse(titulo.Substring(0, fim), NumberStyles.None, CultureInfo.InvariantCulture,
                out long numero) ? numero : 0L;
        }

        internal static QuadroSalvo Registrar(string caminho, string nome, string categoria, int minimo, int maximo,
            bool atualizarExistente = true)
        {
            var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho);
            if (asset == null)
            {
                AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceSynchronousImport);
                asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho);
            }
            if (asset == null)
                return null;

            if (!AssetDatabase.IsValidFolder(Pasta))
                AssetDatabase.CreateFolder("Assets/Pistas", "Quadros");
            QuadroSalvo registro = Registros().FirstOrDefault(quadro =>
                quadro.Cena != null && AssetDatabase.GetAssetPath(quadro.Cena) == caminho);
            if (registro != null && !atualizarExistente)
                return registro;

            if (registro == null)
            {
                registro = CreateInstance<QuadroSalvo>();
                string destino = $"{Pasta}/{NomeSeguro(nome)}.asset";
                AssetDatabase.CreateAsset(registro, AssetDatabase.GenerateUniqueAssetPath(destino));
            }

            Undo.RecordObject(registro, "Salvar quadro na biblioteca");
            registro.Configurar(asset, nome.Trim(), string.IsNullOrWhiteSpace(categoria) ? "Geral" : categoria.Trim(),
                minimo, maximo);
            EditorUtility.SetDirty(registro);
            AssetDatabase.SaveAssetIfDirty(registro);
            return registro;
        }

        internal static string NomeSeguro(string titulo)
        {
            const string invalidos = "<>:\"/\\|?*";
            string nomeLimpo = new string(titulo.Trim().Select(letra =>
                char.IsControl(letra) || invalidos.Contains(letra) ? '-' : letra).ToArray()).TrimEnd('.', ' ');
            if (nomeLimpo.Length == 0)
                return "Quadro";

            string inicio = nomeLimpo.Split('.')[0].TrimEnd(' ').ToUpperInvariant();
            if (inicio == "CON" || inicio == "PRN" || inicio == "AUX" || inicio == "NUL" ||
                (inicio.Length == 4 && (inicio.StartsWith("COM") || inicio.StartsWith("LPT")) && char.IsDigit(inicio[3])))
                return "_" + nomeLimpo;

            return nomeLimpo;
        }

        private static QuadroSalvo[] Registros()
        {
            if (!AssetDatabase.IsValidFolder(Pasta))
                return System.Array.Empty<QuadroSalvo>();

            return AssetDatabase.FindAssets("t:QuadroSalvo", new[] { Pasta })
                .Select(guid => AssetDatabase.LoadAssetAtPath<QuadroSalvo>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToArray();
        }
    }
}
