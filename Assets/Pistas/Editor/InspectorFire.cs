using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    [CustomEditor(typeof(ArenaFire))]
    internal sealed class InspectorArenaFire : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("FIRE    /    Volcanic Chaos", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("A chegada válida vence no mesmo passo. Uma explosão devolve a bolinha à largada sem eliminá-la. O fogo nunca se propaga entre participantes.", MessageType.Info);
            var it = serializedObject.FindProperty("ambiente").Copy();
            var fim = it.GetEndProperty();
            bool entrar = true;
            while (it.NextVisible(entrar) && !SerializedProperty.EqualContents(it, fim))
            {
                EditorGUILayout.PropertyField(it, true);
                entrar = false;
            }
            var atlas = serializedObject.FindProperty("efeitos");
            EditorGUILayout.PropertyField(atlas);
            if (atlas.objectReferenceValue == null)
                EditorGUILayout.HelpBox("Atribua Elementos/FIRE/Arte/Brasa.", MessageType.Error);
            EditorGUILayout.HelpBox("Selecione uma peça para ver o alcance na Scene. O círculo tracejado mostra a escala de uma explosão. A posição real é a da bolinha.", MessageType.None);
            if (serializedObject.ApplyModifiedProperties()) SceneView.RepaintAll();
            if (GUILayout.Button("Oficina FIRE")) OficinaFire.Abrir();
        }

        internal static void Onda(Vector3 centro, AjustesFire a)
        {
            if (a == null || !a.ondas) return;
            using var cor = new Handles.DrawingScope(new Color(1f, .8f, .25f, .85f));
            for (int i = 0; i < 24; i++)
                Handles.DrawWireArc(centro, Vector3.forward, Quaternion.Euler(0,0,i*15) * Vector3.right, 9, a.raio);
            Handles.Label(centro + Vector3.down * a.raio, "BLAST  •  raio de referência");
        }

        private void OnSceneGUI() => Onda(((ArenaFire)target).transform.position, ((ArenaFire)target).ambiente);
    }

    [CustomEditor(typeof(PecaFire)), CanEditMultipleObjects]
    internal sealed class InspectorPecaFire : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            bool Ligada(string nome) => serializedObject.FindProperty(nome).boolValue;
            void Campo(string nome) => EditorGUILayout.PropertyField(serializedObject.FindProperty(nome), true);
            Campo("tipo");
            Campo("incendiaria");
            if (Ligada("incendiaria"))
            {
                Campo("tempoProprio");
                if (Ligada("tempoProprio")) Campo("segundosEmChamas");
            }
            Campo("impulsoEspecial");
            if (!serializedObject.FindProperty("tipo").hasMultipleDifferentValues)
            {
                var tipo = (TipoFire)serializedObject.FindProperty("tipo").enumValueIndex;
                if (tipo == TipoFire.VolcanicRock)
                {
                    Campo("rachaduras"); Campo("rochaFria"); Campo("rochaAcesa");
                }
                if (tipo == TipoFire.MiniVolcano || tipo == TipoFire.FireGeyser)
                {
                    Campo("atraso"); Campo("erupcaoPropria");
                    if (Ligada("erupcaoPropria")) Campo("erupcao");
                    else EditorGUILayout.HelpBox(tipo == TipoFire.FireGeyser
                        ? "Jato direcional com os valores do ambiente. Ative Erupção Própria para trocar o padrão."
                        : "Erupção herdada do ambiente. Ative Erupção Própria para personalizar.", MessageType.None);
                    if (Ligada("incendiaria")) Campo("incendiarNaErupcao");
                }
                else if (tipo == TipoFire.FireVortex)
                {
                    Campo("raio"); Campo("atracao"); Campo("duracao");
                    EditorGUILayout.HelpBox("Não use colisor sólido. A atração exige Impulso Especial. Só rearma após a saída e a pausa.", MessageType.None);
                }
                else
                {
                    if (Ligada("impulsoEspecial")) Campo("impulso");
                    if (tipo == TipoFire.FireCannon)
                    {
                        Campo("atraso"); Campo("direcao"); Campo("intervalo"); Campo("velocidade");
                        Campo("vida"); Campo("simultaneos");
                        EditorGUILayout.HelpBox("Combustão e impulso valem para o projétil. A linha na Scene mostra o alcance máximo sem obstáculos.", MessageType.None);
                    }
                }
            }
            if (serializedObject.ApplyModifiedProperties())
            {
                foreach (PecaFire p in targets)
                    if (p.tipo == TipoFire.VolcanicRock && p.TryGetComponent(out SpriteRenderer sr))
                    {
                        Sprite imagem = p.rachaduras ? p.rochaAcesa : p.rochaFria;
                        if (imagem == null || sr.sprite == imagem) continue;
                        Undo.RecordObject(sr, "Rachaduras FIRE");
                        sr.sprite = imagem;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                    }
                SceneView.RepaintAll();
            }
        }

        private void OnSceneGUI()
        {
            PecaFire p = (PecaFire)target;
            var cena = p.gameObject.scene;
            if (!cena.IsValid() || !cena.isLoaded) return;
            AjustesFire a = null;
            foreach (var raiz in cena.GetRootGameObjects())
            {
                var fogo = raiz.GetComponentInChildren<ArenaFire>();
                if (fogo != null) { a = fogo.ambiente; break; }
            }
            Vector3 c = p.transform.position;
            if (p.incendiaria) InspectorArenaFire.Onda(c, a);
            using var cor = new Handles.DrawingScope(new Color(1f, .34f, .075f, .96f));
            void Raio(Vector3 inicio, Vector2 eixo, float comprimento)
            {
                Vector3 fim = inicio + (Vector3)eixo * comprimento;
                Handles.DrawLine(inicio, fim, 2);
                Handles.DrawLine(fim, fim - Quaternion.Euler(0,0,26) * (Vector3)eixo * .2f, 2);
                Handles.DrawLine(fim, fim - Quaternion.Euler(0,0,-26) * (Vector3)eixo * .2f, 2);
            }
            if (p.tipo == TipoFire.FireCannon) Raio(p.Boca, p.Eixo(p.direcao), p.velocidade * p.vida);
            if (p.tipo == TipoFire.FireVortex) Handles.DrawWireDisc(c, Vector3.forward, p.Alcance(p.raio));
            if (!p.Emissor) return;
            ErupcaoFire e = p.Configuracao(a);
            if (e == null) return;
            float r = p.Alcance(e.raio);
            if (p.Radial(e)) Handles.DrawWireDisc(c, Vector3.forward, r);
            else
            {
                Vector3 eixo = p.Eixo(e.direcao);
                float angulo = Mathf.Acos(.6f) * Mathf.Rad2Deg;
                Vector3 lado = Quaternion.Euler(0,0,-angulo) * eixo;
                Handles.DrawWireArc(c, Vector3.forward, lado, 2 * angulo, r);
                Handles.DrawLine(c, c + lado * r);
                Handles.DrawLine(c, c + Quaternion.Euler(0,0,angulo) * eixo * r);
                Raio(c, eixo, r);
            }
        }
    }
}
