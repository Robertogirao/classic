using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    [CustomEditor(typeof(ArenaWater))]
    internal sealed class InspectorArenaWater : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("WATER    /    Flooded Arena", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("A água sobe antes da largada. As bolinhas esperam até o nível final. Nível 0,5 ocupa metade da arena. Freio na descida reduz a velocidade vertical na água. Use 1 para o ritmo anterior.", MessageType.Info);
            SerializedProperty ambiente = serializedObject.FindProperty("ambiente");
            SerializedProperty it = ambiente.Copy();
            var fim = it.GetEndProperty();
            bool entrar = true;
            while (it.NextVisible(entrar) && !SerializedProperty.EqualContents(it, fim))
            {
                EditorGUILayout.PropertyField(it, true);
                entrar = false;
            }
            SerializedProperty arte = serializedObject.FindProperty("arteDaBolha");
            EditorGUILayout.PropertyField(arte);
            if (arte.objectReferenceValue == null)
                EditorGUILayout.HelpBox("Atribua Resources/Zappy/BolhaDeAr para habilitar as capturas.", MessageType.Warning);
            EditorGUILayout.HelpBox("Inclua um Bubble Vent ou uma saída de ar. As emissões locais respeitam o limite total. A atração do Whirlpool é independente das correntes.", MessageType.None);
            if (serializedObject.ApplyModifiedProperties()) SceneView.RepaintAll();
            if (GUILayout.Button("Oficina WATER")) OficinaWater.Abrir();
        }

        private void OnSceneGUI()
        {
            var a = (ArenaWater)target;
            Scene s = a.gameObject.scene;
            if (a.ambiente == null || !s.IsValid() || !s.isLoaded) return;
            foreach (GameObject raiz in s.GetRootGameObjects())
            {
                if (raiz.name != "Arena") continue;
                var esq = raiz.transform.Find("Parede esquerda")?.GetComponent<BoxCollider2D>();
                var dir = raiz.transform.Find("Parede direita")?.GetComponent<BoxCollider2D>();
                if (esq == null || dir == null) continue;
                float x = esq.bounds.max.x;
                float x2 = dir.bounds.min.x;
                float baseY = Mathf.Min(esq.bounds.min.y, dir.bounds.min.y);
                float topo = raiz.transform.TransformPoint(0, 5.03f, 0).y;
                var teto = raiz.transform.Find("Teto")?.GetComponent<BoxCollider2D>();
                if (teto != null) topo = teto.bounds.min.y;
                void Linha(float v, string texto, Color cor)
                {
                    float y = Mathf.Lerp(baseY, topo, v);
                    using var scope = new Handles.DrawingScope(cor);
                    Handles.DrawLine(new Vector3(x,y), new Vector3(x2,y), 2f);
                    Handles.Label(new Vector3(x+.1f,y), texto + v.ToString("P0"));
                }
                Linha(a.ambiente.Nivel(0), "Inicial  ", Color.white);
                if (a.ambiente.inundar) Linha(a.ambiente.Nivel(60), "Máximo  ", Color.cyan);
                return;
            }
        }
    }

    [CustomEditor(typeof(PecaWater)), CanEditMultipleObjects]
    internal sealed class InspectorPecaWater : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            void Campo(string campo) => EditorGUILayout.PropertyField(serializedObject.FindProperty(campo), true);
            Campo("tipo");
            if (!serializedObject.FindProperty("tipo").hasMultipleDifferentValues)
            {
                var tipo = (TipoWater)serializedObject.FindProperty("tipo").enumValueIndex;
                if (tipo == TipoWater.Propeller) Campo("gerarCorrente");
                if (tipo == TipoWater.CorrenteLocal || tipo == TipoWater.Propeller)
                {
                    Campo("raio");
                    Campo("corrente");
                    EditorGUILayout.HelpBox("Esquerda e direita são relativas à tela, mesmo se a hélice girar.", MessageType.None);
                }
                if (tipo == TipoWater.BubbleVent || tipo == TipoWater.SaidaDeAr)
                {
                    Campo("boca");
                    Campo("larguraDaSaida");
                    Campo("emissaoPropria");
                    if (serializedObject.FindProperty("emissaoPropria").boolValue) Campo("emissao");
                    EditorGUILayout.HelpBox("Mantenha a saída de ar submersa e livre de colisores. As bolhas sempre sobem.", MessageType.Info);
                }
                if (tipo == TipoWater.Whirlpool)
                {
                    Campo("raio");
                    Campo("atracao");
                    Campo("segundosDeInfluencia");
                }
                if (tipo == TipoWater.Jellyfish)
                {
                    Campo("rebatedor");
                    Campo("materialElastico");
                    Campo("materialNormal");
                }
            }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox("Use Movimento de Obstáculo para girar, oscilar ou combinar efeitos. Desative esse componente para deixar a peça fixa.", MessageType.None);
        }
    }
}
