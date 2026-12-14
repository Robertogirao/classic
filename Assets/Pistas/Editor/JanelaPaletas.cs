using System;
using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    internal sealed class JanelaPaletas : EditorWindow
    {
        private static readonly string[] Abas = { "Telas", "Pista", "Oficina", "Eventos" };
        private static readonly string[] Propriedades = { "telas", "pista", "oficina", "eventos" };
        private static readonly PaletaDeCores.CoresDaOficina OficinaOriginal = new PaletaDeCores.CoresDaOficina();
        private static string guidEmCache;
        private static PaletaDeCores paletaEmCache;

        [SerializeField] private PaletaDeCores paleta;
        [SerializeField] private int aba;
        private SerializedObject dados;
        private Vector2 rolagem;
        private bool editarMapeamento;

        internal static PaletaDeCores PaletaSelecionada
        {
            get
            {
                string guid = PreferenciasDoTorneio.instance.guidDaPaleta ?? "";
                if (guid != guidEmCache)
                {
                    guidEmCache = guid;
                    paletaEmCache = string.IsNullOrEmpty(guid) ? null
                        : AssetDatabase.LoadAssetAtPath<PaletaDeCores>(AssetDatabase.GUIDToAssetPath(guid));
                }
                return paletaEmCache;
            }
        }

        internal static PaletaDeCores.CoresDaOficina CoresDaOficina =>
            PaletaSelecionada != null ? PaletaSelecionada.Oficina : OficinaOriginal;

        [MenuItem("Pistas/Paletas de cores", false, 27)]
        private static void Abrir()
        {
            Mostrar(Selection.activeObject as PaletaDeCores ?? PaletaSelecionada);
        }

        internal static void Mostrar(PaletaDeCores selecionada)
        {
            var janela = GetWindow<JanelaPaletas>("Paletas de cores");
            janela.minSize = new Vector2(480f, 360f);
            if (selecionada != null)
                janela.Selecionar(selecionada);
        }

        internal static void AtualizarOficina()
        {
            foreach (OficinaDeObstaculos oficina in Resources.FindObjectsOfTypeAll<OficinaDeObstaculos>())
                oficina.Repaint();
            SceneView.RepaintAll();
        }

        private void OnEnable()
        {
            Selecionar(paleta);
        }

        private void OnGUI()
        {
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                var selecionada = (PaletaDeCores)EditorGUILayout.ObjectField("Paleta", paleta, typeof(PaletaDeCores), false);
                if (selecionada != paleta)
                    Selecionar(selecionada);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Nova paleta"))
                        SalvarNova(false);
                    using (new EditorGUI.DisabledScope(paleta == null))
                        if (GUILayout.Button("Duplicar paleta"))
                            SalvarNova(true);
                }

                if (paleta == null)
                {
                    EditorGUILayout.HelpBox("Crie ou selecione uma paleta. Para usar as cores, escolha a paleta em Torneio → Abrir painel.",
                        MessageType.Info);
                    return;
                }

                int novaAba = GUILayout.Toolbar(aba, Abas);
                if (novaAba != aba)
                {
                    aba = novaAba;
                    rolagem = Vector2.zero;
                }

                dados.Update();
                using (var area = new EditorGUILayout.ScrollViewScope(rolagem))
                {
                    rolagem = area.scrollPosition;
                    if (aba == 3)
                        EditorGUILayout.HelpBox("Sem personalização, o HUD herda a paleta e a DARK usa verde-esmeralda. " +
                            "Ative cada grupo para substituir os padrões só neste tema. Intensidade 1 = referência aprovada.",
                            MessageType.Info);
                    DesenharCampos(dados.FindProperty(Propriedades[aba]));
                }
                if (dados.ApplyModifiedProperties())
                {
                    AssetDatabase.SaveAssetIfDirty(paleta);
                    AtualizarOficina();
                }
            }
        }

        private void DesenharCampos(SerializedProperty categoria)
        {
            SerializedProperty campo = categoria.Copy();
            SerializedProperty fim = campo.GetEndProperty();
            if (!campo.NextVisible(true))
                return;

            do
            {
                if (campo.name == "pecas")
                    DesenharPecas(campo);
                else
                    EditorGUILayout.PropertyField(campo, true);
            }
            while (campo.NextVisible(false) && !SerializedProperty.EqualContents(campo, fim));
        }

        private void DesenharPecas(SerializedProperty pecas)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Peças da biblioteca", EditorStyles.boldLabel);
            float larguraAnterior = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = position.width * 0.70f;
            try
            {
                for (int i = 0; i < pecas.arraySize; i++)
                {
                    SerializedProperty peca = pecas.GetArrayElementAtIndex(i);
                    string nome = peca.FindPropertyRelative("peca").stringValue;
                    Color corOriginal = peca.FindPropertyRelative("corOriginal").colorValue;
                    EditorGUILayout.PropertyField(peca.FindPropertyRelative("novaCor"),
                        new GUIContent(string.IsNullOrEmpty(nome) ? "Peça" : nome,
                            $"{nome}\nCor original #{ColorUtility.ToHtmlStringRGB(corOriginal)}"));
                }
            }
            finally
            {
                EditorGUIUtility.labelWidth = larguraAnterior;
            }

            editarMapeamento = EditorGUILayout.Foldout(editarMapeamento, "Adicionar ou editar cores de origem", true);
            if (editarMapeamento)
                EditorGUILayout.PropertyField(pecas, new GUIContent("Mapeamento das peças"), true);
        }

        private void SalvarNova(bool copiar)
        {
            string nome = copiar ? paleta.name + " cópia" : "Nova paleta";
            string caminho = EditorUtility.SaveFilePanelInProject("Salvar paleta", nome, "asset",
                "Escolha onde salvar a paleta.", "Assets/Pistas");
            if (string.IsNullOrEmpty(caminho))
                return;

            PaletaDeCores nova = copiar ? Instantiate(paleta) : CreateInstance<PaletaDeCores>();
            if (!copiar)
            {
                Color contorno = PreferenciasDoTorneio.instance.apresentacao?.CorDoContorno ?? nova.Pista.renascimento;
                nova.Pista.renascimento = contorno;
                nova.Telas.destaqueNoGrupo = contorno;
            }
            AssetDatabase.CreateAsset(nova, AssetDatabase.GenerateUniqueAssetPath(caminho));
            AssetDatabase.SaveAssetIfDirty(nova);
            Selecionar(nova);
            Selection.activeObject = nova;
            EditorGUIUtility.PingObject(nova);
        }

        private void Selecionar(PaletaDeCores selecionada)
        {
            paleta = selecionada;
            dados = paleta != null ? new SerializedObject(paleta) : null;
            rolagem = Vector2.zero;
        }
    }
}
