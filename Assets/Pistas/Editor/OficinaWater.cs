using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed class OficinaWater : EditorWindow
    {
        private const string Pecas = "Assets/Pistas/Elementos/WATER/Obstaculos";
        private const string Especial = CatalogoDeElementos.PastaReservada;
        private const string Principal = Especial + "WATER - Flooded Arena.unity";
        [SerializeField] private CatalogoDeElementos catalogo;
        [SerializeField] private Vector2 rolagem;
        private GameObject[] modelos;
        private SceneAsset[] pistas;

        [MenuItem("Pistas/WATER/Oficina e quadros", false, 12)]
        internal static void Abrir()
        {
            var janela = GetWindow<OficinaWater>("WATER");
            janela.minSize = new Vector2(330, 410);
            janela.Atualizar();
        }

        [MenuItem("Pistas/WATER/Mostrar biblioteca de obstáculos", false, 13)]
        private static void Biblioteca()
        {
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(Pecas);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        private void OnEnable() => Atualizar();
        private void OnProjectChange() => Atualizar();
        private void OnHierarchyChange() => Repaint();

        private static T[] Buscar<T>(string pasta, string filtro) where T : UnityEngine.Object =>
            AssetDatabase.FindAssets(filtro, new[] { pasta.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(c => c, StringComparer.OrdinalIgnoreCase).Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(x => x != null).ToArray();

        private void Atualizar()
        {
            if (catalogo == null) catalogo = AssetDatabase.LoadAssetAtPath<CatalogoDeElementos>(
                AssetDatabase.GUIDToAssetPath(CatalogoDeElementos.GuidPadrao));
            modelos = Buscar<GameObject>(Pecas, "t:Prefab");
            pistas = Buscar<SceneAsset>(Especial, "t:Scene");
            Repaint();
        }

        private static ArenaWater Ambiente(Scene cena) => cena.GetRootGameObjects()
            .SelectMany(r => r.GetComponentsInChildren<ArenaWater>(true)).FirstOrDefault();

        private void OnGUI()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorGUILayout.HelpBox("Encerre o Play para editar e cadastrar quadros.", MessageType.Info);
                return;
            }
            if (modelos == null) Atualizar();
            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || !cena.isLoaded || PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                EditorGUILayout.HelpBox("Volte para a cena principal.", MessageType.Info);
                return;
            }
            ArenaWater arena = Ambiente(cena);
            bool valida = arena != null && arena.isActiveAndEnabled && cena.path.StartsWith(Especial, StringComparison.Ordinal);
            using var scroll = new EditorGUILayout.ScrollViewScope(rolagem);
            rolagem = scroll.scrollPosition;
            EditorGUILayout.LabelField("WATER    /    Quadros especiais", EditorStyles.boldLabel);
            if (GUILayout.Button("Abrir Flooded Arena", GUILayout.Height(26))) AbrirCena(Principal);
            foreach (var item in pistas)
            {
                if (item == null) continue;
                string caminho = AssetDatabase.GetAssetPath(item);
                if (caminho != Principal && GUILayout.Button("Abrir   ·   " + item.name)) AbrirCena(caminho);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Novo vazio")) Copiar(false, cena);
                using (new EditorGUI.DisabledScope(!valida))
                    if (GUILayout.Button("Salvar cópia e abrir")) Copiar(true, cena);
            }
            EditorGUILayout.Space();
            if (!valida)
            {
                EditorGUILayout.HelpBox("Abra Flooded Arena ou crie um quadro vazio. O protótipo e os quadros Classic ficam protegidos.", MessageType.Info);
                if (GUILayout.Button("Ver prefabs WATER")) Biblioteca();
                return;
            }
            EditorGUILayout.LabelField(cena.name, EditorStyles.boldLabel);
            if (GUILayout.Button("Editar ambiente no Inspector", GUILayout.Height(26))) Selecionar(arena.gameObject);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("+ Corrente local")) Regiao(cena, TipoWater.CorrenteLocal);
                if (GUILayout.Button("+ Saída de ar")) Regiao(cena, TipoWater.SaidaDeAr);
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Obstáculos    /    WATER", EditorStyles.boldLabel);
            for (int i = 0; i < modelos.Length; i += 2)
                using (new EditorGUILayout.HorizontalScope())
                    for (int j = i; j < Mathf.Min(i + 2, modelos.Length); j++)
                    {
                        GameObject modelo = modelos[j];
                        if (modelo == null) continue;
                        Sprite sprite = modelo.GetComponentInChildren<SpriteRenderer>()?.sprite;
                        var botao = new GUIContent("  " + modelo.name, sprite != null ? sprite.texture : null);
                        if (GUILayout.Button(botao, GUILayout.Height(36), GUILayout.ExpandWidth(true)))
                        {
                            var obj = (GameObject)PrefabUtility.InstantiatePrefab(modelo, cena);
                            Adicionar(obj, cena);
                        }
                    }
            EditorGUILayout.HelpBox("W, E, R movem, giram e escalonam na Scene. Ctrl+D duplica. Delete remove. Ative Gizmos para ver as regiões. Use o Inspector para movimento e comportamento.", MessageType.None);
            if (GUILayout.Button("Mostrar pasta dos prefabs")) Biblioteca();
            EditorGUILayout.Space();
            if (GUILayout.Button("Verificar estrutura da cena")) Conferir(cena, arena, false);
            if (GUILayout.Button("Salvar este quadro", GUILayout.Height(26))) EditorSceneManager.SaveScene(cena);
            catalogo = (CatalogoDeElementos)EditorGUILayout.ObjectField("Catálogo de destino", catalogo, typeof(CatalogoDeElementos), false);
            if (catalogo == null) return;
            var so = new SerializedObject(catalogo);
            SerializedProperty ficha = so.FindProperty("WATER");
            var atual = ficha.FindPropertyRelative("cena");
            var ativa = ficha.FindPropertyRelative("disponivel");
            EditorGUILayout.LabelField("Cena WATER cadastrada", atual.objectReferenceValue != null ?
                atual.objectReferenceValue.name : "Nenhuma");
            EditorGUILayout.HelpBox("Uma cena WATER ativa por catálogo. Ao cadastrar, os limites de participantes e os outros elementos são preservados.", MessageType.Info);
            if (GUILayout.Button("Salvar e usar como WATER neste catálogo", GUILayout.Height(26)) &&
                Conferir(cena, arena, true) && EditorSceneManager.SaveScene(cena))
            {
                atual.objectReferenceValue = AssetDatabase.LoadAssetAtPath<SceneAsset>(cena.path);
                ativa.boolValue = true;
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssetIfDirty(catalogo);
            }
        }

        private static bool Conferir(Scene cena, ArenaWater arena, bool silencioso)
        {
            GameObject[] raizes = cena.GetRootGameObjects();
            T[] Itens<T>() where T : Component =>
                raizes.SelectMany(r => r.GetComponentsInChildren<T>()).ToArray();
            var erros = new System.Collections.Generic.List<string>();
            var pecas = Itens<PecaWater>().Where(p => p.isActiveAndEnabled).ToArray();
            if (Itens<ArenaWater>().Count(a => a.isActiveAndEnabled) != 1 ||
                Itens<TesteDaPista>().Count(p => p.Configurada) != 1 || !arena.GetComponent<TesteDaPista>().Configurada)
                erros.Add("Mantenha um único ambiente e uma pista ativa com modelo e largada.");
            if (!Itens<Chegada>().Any(c => c.isActiveAndEnabled &&
                c.GetComponents<Collider2D>().Any(b => b.enabled && b.isTrigger)))
                erros.Add("A chegada precisa de um gatilho ativo.");
            if (!Itens<Camera>().Any(c => c.isActiveAndEnabled && c.orthographic && c.CompareTag("MainCamera")))
                erros.Add("Falta a câmera principal 2D.");
            var paredes = Itens<BoxCollider2D>().Where(b => b.enabled && !b.isTrigger).ToArray();
            if (!paredes.Any(e => e.name == "Parede esquerda" && paredes.Any(d =>
                    d.name == "Parede direita" && d.transform.parent == e.transform.parent)))
                erros.Add("Confira as paredes esquerda e direita da arena.");
            foreach (var p in pecas)
            {
                if (p.tipo == TipoWater.CorrenteLocal || p.tipo == TipoWater.SaidaDeAr) continue;
                if (!p.TryGetComponent(out SpriteRenderer sr) || sr.sprite == null)
                    erros.Add(p.name + " sem sprite.");
                if (p.tipo != TipoWater.Whirlpool && !p.GetComponents<Collider2D>().Any(c => c.enabled && !c.isTrigger))
                    erros.Add(p.name + " sem colisor sólido.");
            }
            int fontes = pecas.Count(p => p.Fonte);
            if (arena.ambiente.bolhas && fontes > 0 && arena.arteDaBolha == null)
                erros.Add("Atribua a textura BolhaDeAr ou desligue as bolhas.");
            if (erros.Count > 0)
            {
                EditorUtility.DisplayDialog("Confira o quadro WATER", string.Join("\n", erros), "OK");
                return false;
            }
            if (!silencioso)
            {
                string aviso = fontes == 0 && arena.ambiente.bolhas ? "\nAdicione uma saída de ar para gerar bolhas." : "";
                EditorUtility.DisplayDialog("WATER", $"Estrutura válida. {pecas.Length} peças e regiões ativas. " +
                    $"{fontes} fontes de ar.\nTeste as trajetórias no Play." + aviso, "OK");
            }
            return true;
        }


        private static void AbrirCena(string path)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            GUIUtility.ExitGUI();
        }

        private static void Copiar(bool usarAtual, Scene atual)
        {
            string nome = usarAtual ? atual.name + " - Copia" : "WATER - Novo";
            string pasta = Especial.TrimEnd('/');
            string path = EditorUtility.SaveFilePanelInProject("Novo quadro WATER", nome, "unity",
                "Escolha um nome novo em Quadros Especiais.", pasta);
            if (string.IsNullOrEmpty(path)) return;
            if (!path.StartsWith(Especial, StringComparison.Ordinal) || System.IO.File.Exists(path))
            {
                EditorUtility.DisplayDialog("WATER", "Use um nome inédito na pasta Quadros Especiais.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            bool ok = usarAtual ? EditorSceneManager.SaveScene(atual, path, true) : AssetDatabase.CopyAsset(Principal, path);
            if (!ok)
            {
                EditorUtility.DisplayDialog("WATER", "Não foi possível criar a cópia. Confira a pasta e a cena base.", "OK");
                return;
            }
            Scene criada = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (!usarAtual)
            {
                // Só a cópia nova perde as peças. Largada, arena e chegada permanecem.
                foreach (GameObject raiz in criada.GetRootGameObjects())
                    if (raiz.name == "Obstaculos")
                        for (int i = raiz.transform.childCount - 1; i >= 0; i--)
                            Undo.DestroyObjectImmediate(raiz.transform.GetChild(i).gameObject);
                EditorSceneManager.SaveScene(criada);
            }
            ArenaWater arena = Ambiente(criada);
            if (arena != null) Selecionar(arena.gameObject);
            GUIUtility.ExitGUI();
        }

        private static void Regiao(Scene cena, TipoWater tipo)
        {
            var obj = new GameObject(tipo == TipoWater.SaidaDeAr ? "WATER - Saída de ar" : "WATER - Corrente local");
            SceneManager.MoveGameObjectToScene(obj, cena);
            var p = obj.AddComponent<PecaWater>();
            p.tipo = tipo;
            if (p.Fonte) p.larguraDaSaida = 1f;
            Adicionar(obj, cena);
        }

        private static void Adicionar(GameObject obj, Scene cena)
        {
            GameObject pai = cena.GetRootGameObjects().FirstOrDefault(o => o.name == "Obstaculos");
            Undo.RegisterCreatedObjectUndo(obj, "Adicionar WATER");
            if (pai != null) Undo.SetTransformParent(obj.transform, pai.transform, "Agrupar WATER");
            EditorSceneManager.MarkSceneDirty(cena);
            Selecionar(obj);
        }

        private static void Selecionar(GameObject obj)
        {
            Selection.activeGameObject = obj;
            EditorGUIUtility.PingObject(obj);
            Tools.current = Tool.Move;
            SceneView.RepaintAll();
        }
    }
}
