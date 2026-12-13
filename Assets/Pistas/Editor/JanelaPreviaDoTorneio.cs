using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using static PistasModulares.PlanejadorDeEventos;

namespace PistasModulares
{
    internal sealed class JanelaPreviaDoTorneio : EditorWindow
    {
        private static readonly string[] Titulos =
        {
            "STAGE", "Tipo", "Quadro", "Elemento", "Largada", "Vagas", "Eliminações", "Retornos", "Ativos", "Fora"
        };
        private static readonly float[] Larguras = { 60, 130, 235, 103, 74, 64, 96, 80, 66, 56 };
        private const float Altura = 25f;
        private Plano plano;
        private Vector2 rolagem;
        private GUIStyle texto, numero, titulo, destaque;

        internal static void Mostrar(Plano resultado)
        {
            var janela = GetWindow<JanelaPreviaDoTorneio>(true, "Prévia do torneio");
            janela.minSize = new Vector2(620f, 410f);
            if (janela.plano == null)
            {
                Rect editor = EditorGUIUtility.GetMainWindowPosition();
                Vector2 tamanho = new Vector2(Mathf.Min(1050f, editor.width), Mathf.Min(590f, editor.height));
                janela.position = new Rect(editor.center - tamanho * 0.5f, tamanho);
            }
            janela.plano = resultado;
            janela.rolagem = Vector2.zero;
            janela.Repaint();
        }

        private void OnGUI()
        {
            if (plano == null)
            {
                EditorGUILayout.HelpBox("Gere uma nova prévia em Torneio > Abrir painel.", MessageType.Info);
                return;
            }

            var c = plano.Config;
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                string origem = c.Simulacao ? "SIMULAÇÃO" : "PRÉVIA";
                GUILayout.Label($"{origem}   /   Semente {c.Semente}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Copiar semente", EditorStyles.toolbarButton))
                    GUIUtility.systemCopyBuffer = c.Semente.ToString();
                using (new EditorGUI.DisabledScope(!plano.Valido))
                    if (GUILayout.Button("Copiar tabela", EditorStyles.toolbarButton))
                        GUIUtility.systemCopyBuffer = CopiarTabela();
            }
            string selecao = c.Especiais && c.Repescagens ? "Classic + Special Stages + Second Chance" :
                c.Especiais ? "Classic + Special Stages" : c.Repescagens ? "Classic + Second Chance" : "Classic";
            EditorGUILayout.Space(5f);
            EditorGUILayout.LabelField($"  {selecao}    /    {c.Participantes} bolinhas    /    {c.Eliminacoes} elim. por rodada",
                EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"  Base Classic  {c.BaseClassic}    ·    {(c.SoPacote ? "Só o pacote de 20" : "Biblioteca normal")}" +
                $"    ·    {(c.Repetir ? "Com repetição" : "Sem repetição")}");
            if (!plano.Valido)
            {
                EditorGUILayout.HelpBox(plano.Erro, MessageType.Error);
                return;
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUILayout.Label($"  STAGES   {plano.Etapas.Count}", EditorStyles.boldLabel);
                GUILayout.Label($"Special Stages   {plano.Especiais}", EditorStyles.boldLabel);
                GUILayout.Label($"Second Chance   {plano.Repescagens}", EditorStyles.boldLabel);
                GUILayout.Label($"Retornos   {plano.Etapas.Sum(e => e.Retornos)}", EditorStyles.boldLabel);
            }
            if (!string.IsNullOrEmpty(plano.Observacao))
                EditorGUILayout.HelpBox(plano.Observacao, MessageType.Info);
            if (c.Simulacao)
                EditorGUILayout.HelpBox("Simulação lógica com elementos em desenvolvimento. Este plano não vai para o Play. " +
                    "Use Gerar prévia para ver o plano executável.", MessageType.Warning);
            else if (c.Especiais || c.Repescagens)
            {
                string nota = "Para reproduzir esta sequência, use a mesma semente manual, os mesmos ajustes e bibliotecas.";
                if (plano.Especiais > 0)
                    nota += " Cada Special Stage elimina o dobro e deixa pelo menos dois ativos. Um elemento único pode se repetir.";
                if ((c.Especiais && plano.Especiais == 0) || (c.Repescagens && plano.Repescagens == 0))
                    nota += " A tabela permite zero eventos do tipo indicado nesta faixa do Classic.";
                EditorGUILayout.HelpBox(nota, MessageType.Info);
            }

            DesenharTabela();
            GUILayout.Label("  Ativos e Fora indicam os totais após cada etapa. As eliminações são novas saídas.", EditorStyles.wordWrappedMiniLabel);
            if (plano.Repescagens > 0)
                GUILayout.Label("  Na Second Chance, largam os eliminados. As vagas são retornos. Quem perde continua fora.",
                    EditorStyles.wordWrappedMiniLabel);
            GUILayout.Label("  Esta prévia é uma cópia do sorteio. Gere outra depois de mudar os ajustes.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space(4f);
        }

        private void DesenharTabela()
        {
            texto ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            numero ??= new GUIStyle(texto) { alignment = TextAnchor.MiddleCenter };
            titulo ??= new GUIStyle(numero) { fontStyle = FontStyle.Bold };
            destaque ??= new GUIStyle(texto) { fontStyle = FontStyle.Bold };

            Rect area = GUILayoutUtility.GetRect(0, 10000, 0, 10000, GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(true));
            if (area.height <= Altura)
                return;
            float largura = Mathf.Max(Larguras.Sum(), area.width - 17f);
            float extra = largura - Larguras.Sum();
            var cabecalho = new Rect(area.x, area.y, area.width, Altura);
            area.yMin += Altura;

            rolagem = GUI.BeginScrollView(area, rolagem, new Rect(0, 0, largura, plano.Etapas.Count * Altura));
            int primeira = Mathf.Max(0, Mathf.FloorToInt(rolagem.y / Altura));
            int fim = Mathf.Min(plano.Etapas.Count, primeira + Mathf.CeilToInt(area.height / Altura) + 1);
            for (int i = primeira; i < fim; i++)
            {
                Etapa e = plano.Etapas[i];
                Rect linha = new Rect(0, i * Altura, largura, Altura);
                if (e.Tipo == Tipo.SpecialStage)
                    EditorGUI.DrawRect(linha, new Color(1f, 0.56f, 0.10f, 0.22f));
                else if (e.Tipo == Tipo.SecondChance)
                    EditorGUI.DrawRect(linha, new Color(0.08f, 0.76f, 0.53f, 0.25f));
                else if (i % 2 != 0)
                    EditorGUI.DrawRect(linha, new Color(0, 0, 0, 0.06f));
                string[] valores = Valores(e);
                for (int j = 0; j < valores.Length; j++)
                {
                    linha.width = Larguras[j] + (j == 2 ? extra : 0);
                    string dica = j == 2 ? e.Quadro.Caminho ?? "Quadro exclusivo ainda não desenvolvido" : valores[j];
                    if (j == 4 && e.Tipo == Tipo.SecondChance)
                        dica = $"{e.Largada} de {plano.Config.Participantes} eliminados ({100.0 * e.Largada / plano.Config.Participantes:0.##}%)";
                    GUIStyle estilo = j == 1 && e.Tipo != Tipo.Classic ? destaque : j == 1 || j == 2 ? texto :
                        j == 0 || j == 8 ? titulo : numero;
                    GUI.Label(linha, new GUIContent(valores[j], dica), estilo);
                    linha.x += linha.width;
                }
            }
            GUI.EndScrollView();

            // Cabeçalho fixo, inclusive ao percorrer torneios longos.
            EditorGUI.DrawRect(cabecalho, new Color(0, 0, 0, 0.14f));
            GUI.BeginGroup(cabecalho);
            Rect celula = new Rect(-rolagem.x, 0, 0, Altura);
            for (int j = 0; j < Titulos.Length; j++)
            {
                celula.width = Larguras[j] + (j == 2 ? extra : 0);
                GUI.Label(celula, Titulos[j], j == 1 || j == 2 ? destaque : titulo);
                celula.x += celula.width;
            }
            GUI.EndGroup();
        }

        private static string[] Valores(Etapa e) => new[]
        {
            e.Numero.ToString(), e.NomeDoTipo, e.Quadro.Nome, e.Quadro.Elemento ?? "—", e.Largada.ToString(),
            e.Vagas.ToString(), e.Eliminacoes.ToString(), e.Retornos.ToString(), e.Ativos.ToString(), e.Fora.ToString()
        };

        private string CopiarTabela()
        {
            var tabela = new StringBuilder();
            string origem = plano.Config.Simulacao ? "Simulação sem execução" : "Prévia";
            tabela.AppendLine($"{origem}\tSemente\t{plano.Config.Semente}\tBase Classic\t{plano.Config.BaseClassic}");
            tabela.AppendLine($"STAGES\t{plano.Etapas.Count}\tSpecial Stages\t{plano.Especiais}\tSecond Chance\t{plano.Repescagens}");
            tabela.AppendLine(string.Join("\t", Titulos));
            foreach (Etapa e in plano.Etapas)
                tabela.AppendLine(string.Join("\t", Valores(e)));
            return tabela.ToString();
        }
    }
}
