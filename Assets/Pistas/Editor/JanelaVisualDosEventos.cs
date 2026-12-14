using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    internal sealed class JanelaVisualDosEventos : EditorWindow
    {
        private static readonly string[] elementos = Enumerable.Range(0,6).Select(PainelDeEventos.NomeDoElemento).ToArray();
        private PainelDeEventos painel;
        private double inicio;
        private float giro = 2.5f, revelacao = 2.28f, posicao;
        private bool tocando;
        private int indice = 1;
        private float Total => giro + .32f + revelacao;

        internal static void Controles(OpcoesDeEventos opcoes, bool chance, bool especial)
        {
            if (chance)
            {
                EditorGUILayout.LabelField("B1 · Second Chance", EditorStyles.boldLabel);
                opcoes.entrada = Duracao("Entrada (s)", opcoes.entrada, 2.19f);
                opcoes.retornos = Duracao("Retornados (s)", opcoes.retornos, 2.91f);
                opcoes.retornoSimples = EditorGUILayout.ToggleLeft(
                    new GUIContent("Retorno simples (diagnóstico)",
                        "Mostra apenas os números das bolinhas que voltaram. Mantém as vagas, o ranking e o tempo da tela."),
                    opcoes.retornoSimples);
                var rotulos = new List<string> { "Automática" };
                var valores = new List<int> { 0 };
                for (int i=1;i<=6;i++)
                {
                    var arte = i == 1 ? null : ArteDeEvento.Buscar("Entradas/" + i);
                    bool pronta = i == 1 || arte != null;
                    string rotulo = i + " · " + (i == 1 ? "Asas de luz" : pronta ? arte.name : "Sem apresentação pronta");
                    using (new EditorGUI.DisabledScope(!pronta))
                    {
                        bool ativa = EditorGUILayout.ToggleLeft(rotulo, pronta && opcoes.Ativa(i));
                        if (pronta) opcoes.Ativar(i, ativa);
                        if (pronta && ativa) { rotulos.Add(rotulo); valores.Add(i); }
                    }
                }
                if (!valores.Contains(opcoes.entradaManual)) opcoes.entradaManual = 0;
                opcoes.entradaManual = EditorGUILayout.IntPopup("Seleção", opcoes.entradaManual, rotulos.ToArray(), valores.ToArray());
                if (valores.Count == 1)
                    EditorGUILayout.HelpBox("Sem entradas ativas. Será exibido um aviso estático com o B2 e as vagas.",MessageType.Info);
                EditorGUILayout.LabelField("D1 · Ajuste a DARK em Pistas > Paletas de cores > Eventos.", EditorStyles.wordWrappedMiniLabel);
            }
            if (!especial) return;
            EditorGUILayout.LabelField("C1 · Special Stages", EditorStyles.boldLabel);
            opcoes.giro = Duracao("Giro (s)", opcoes.giro, 2.5f);
            opcoes.revelacao = Duracao("Revelação (s)", opcoes.revelacao, 2.28f);
            if (GUILayout.Button("Prévia visual dos seis elementos"))
            {
                var janela = Abrir();
                janela.giro = opcoes.giro;
                janela.revelacao = opcoes.revelacao;
                janela.Reiniciar();
            }
        }

        private static float Duracao(string nome, float segundos, float padrao) =>
            EditorGUILayout.Slider(nome,OpcoesDeEventos.Tempo(segundos,padrao),.7f,15f);

        [MenuItem("Torneio/Prévia visual dos eventos", false, 6)]
        private static void Mostrar() => Abrir();

        private static JanelaVisualDosEventos Abrir()
        {
            var janela = GetWindow<JanelaVisualDosEventos>("Eventos · Prévia");
            janela.minSize = new Vector2(480,390);
            janela.Reiniciar();
            return janela;
        }

        private void Reiniciar()
        {
            inicio = EditorApplication.timeSinceStartup;
            posicao = 0;
            tocando = true;
            Repaint();
        }

        private void Update()
        {
            if (!tocando) return;
            posicao = (float)(EditorApplication.timeSinceStartup - inicio);
            if (posicao >= Total)
            {
                tocando = false;
                posicao = giro + .32f + .74f * revelacao;
            }
            Repaint();
        }

        private void OnDisable()
        {
            painel?.Dispose();
            painel = null;
            tocando = false;
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("Simulação visual dos seis elementos. Só o catálogo do torneio define o que pode correr.", MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUI.BeginChangeCheck();
                indice = EditorGUILayout.Popup(indice, elementos);
                if (EditorGUI.EndChangeCheck()) Reiniciar();
                if (GUILayout.Button(tocando ? "Pausar" : "Continuar", GUILayout.Width(88)))
                {
                    tocando = !tocando;
                    inicio = EditorApplication.timeSinceStartup - posicao;
                }
                if (GUILayout.Button("Reiniciar",GUILayout.Width(79))) Reiniciar();
            }
            EditorGUI.BeginChangeCheck();
            posicao = EditorGUILayout.Slider("Tempo (s)", posicao, 0, Total);
            if (EditorGUI.EndChangeCheck()) tocando = false;
            Rect area = GUILayoutUtility.GetRect(0,10000,0,10000,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));
            if (Event.current.type != EventType.Repaint || area.height <= 1) return;
            EditorGUI.DrawRect(area, new Color32(7,25,35,255));
            painel ??= new PainelDeEventos();
            painel.PreviaElemento(area, indice, posicao, giro, revelacao);
        }
    }
}
