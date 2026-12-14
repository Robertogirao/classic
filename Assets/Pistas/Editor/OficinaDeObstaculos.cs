using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    internal sealed class OficinaDeObstaculos : EditorWindow
    {
        private enum Ferramenta { Mover, Inserir, Remover, Curvar }

        private const string Menu = "Pistas/Oficina de obstáculos";
        private const string NomeInicial = "Novo obstáculo";
        private const float EscalaInicial = 64f;
        private const float PassoDaGrade = 0.25f;
        private const float RaioDoClique = 10f;
        private static readonly int ControleDaTela = "Pistas.Oficina".GetHashCode();
        private static readonly string[] Ferramentas = { "Mover", "Inserir", "Remover", "Curvar" };
        private static readonly MontadorDePistas.FormaPronta[] FormasProntas = MontadorDePistas.ObterFormasProntas();
        private static readonly string[] NomesDasFormas = FormasProntas.Select(forma => forma.Nome).ToArray();
        private static readonly string[] OpcoesDaSegundaForma = new[] { "Nenhuma" }.Concat(NomesDasFormas).ToArray();
        private static readonly Color CorInicial = new Color32(15, 142, 250, 255);
        private static readonly Color CorDaSegundaForma = new Color32(255, 178, 82, 255);

        [SerializeField] private List<Vector2> pontos = new List<Vector2>();
        [SerializeField] private List<Vector2> curvas = new List<Vector2>();
        [SerializeField] private bool fechado;
        [SerializeField] private string nome = NomeInicial;
        [SerializeField] private Color cor = CorInicial;
        [SerializeField] private int indiceDaFormaPronta;
        [SerializeField] private FormaGeometrica modelo;
        [SerializeField] private bool encaixarNaGrade;
        [SerializeField] private Ferramenta ferramenta;
        [SerializeField] private float escala = EscalaInicial;
        [SerializeField] private Vector2 centro;
        [SerializeField] private FormaGeometrica.Composicao composicao;
        [SerializeField] private Vector2 rolagemDoInspector;
        [SerializeField] private bool adicionarMovimento;
        [SerializeField] private MovimentoDeObstaculo.Configuracao movimento = new MovimentoDeObstaculo.Configuracao();

        private readonly List<Vector2> contorno = new List<Vector2>();
        private readonly List<int> triangulos = new List<int>();
        private readonly List<Vector2> verticesCompostos = new List<Vector2>();
        private readonly List<int> triangulosCompostos = new List<int>();
        private Vector2[][] partesCompostas;
        private Vector2[] contornoDaSegunda = Array.Empty<Vector2>();
        private Vector2[] furoDaPrimeira = Array.Empty<Vector2>();
        private Vector2[] furoDaSegunda = Array.Empty<Vector2>();
        private GeometriaDaOficina geometria;
        private string avisoDaComposicao;
        private bool contornoValido;
        private bool enquadrar;
        private int selecionado = -1;
        private int arestaSelecionada = -1;
        private int arrastando = -1;
        private bool registrouArraste;
        private bool movendoVista;
        private bool arrastandoSegundaForma;
        private bool marcandoTrajeto;
        private SerializedObject dadosDoMovimento;
        private string mensagem;
        private MessageType tipoDaMensagem;

        private bool TemTrajeto => adicionarMovimento && movimento != null &&
            (movimento.predefinicao == MovimentoDeObstaculo.Movimento.TrajetoPorPontos ||
                (movimento.predefinicao == MovimentoDeObstaculo.Movimento.Personalizado && movimento.ajustes is { } ajustes &&
                    (ajustes.efeitosAdicionais & MovimentoDeObstaculo.EfeitosAdicionais.TrajetoPorPontos) != 0));

        [MenuItem(Menu, false, 11)]
        private static void Abrir()
        {
            var janela = GetWindow<OficinaDeObstaculos>("Oficina de obstáculos");
            janela.minSize = new Vector2(710f, 450f);
        }

        [MenuItem(Menu, true)]
        private static bool PodeEditar() => !EditorApplication.isPlayingOrWillChangePlaymode;

        private void OnEnable()
        {
            wantsMouseMove = true;
            movimento ??= new MovimentoDeObstaculo.Configuracao();
            dadosDoMovimento = new SerializedObject(this);
            Undo.undoRedoPerformed += RestaurarAposUndo;
            AtualizarContorno();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= RestaurarAposUndo;
            dadosDoMovimento?.Dispose();
            dadosDoMovimento = null;
            geometria?.Dispose();
            geometria = null;
        }

        private void RestaurarAposUndo()
        {
            selecionado = -1;
            arestaSelecionada = -1;
            arrastando = -1;
            arrastandoSegundaForma = false;
            marcandoTrajeto = false;
            AtualizarContorno();
        }

        private void OnGUI()
        {
            using (new EditorGUI.DisabledScope(!PodeEditar()))
            {
                DesenharBarra();
                using (new EditorGUILayout.HorizontalScope())
                {
                    Rect area = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                    DesenharArea(area);
                    using (new EditorGUILayout.VerticalScope(GUILayout.Width(226f)))
                    using (var rolagem = new EditorGUILayout.ScrollViewScope(rolagemDoInspector))
                    {
                        rolagemDoInspector = rolagem.scrollPosition;
                        DesenharInspector();
                    }
                }
            }
            EditorGUILayout.LabelField("Roda para ampliar · Botão do meio para mover a vista", EditorStyles.miniLabel);
        }

        private void DesenharBarra()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("Novo desenho", EditorStyles.toolbarButton))
                    NovoDesenho();

                if (fechado)
                {
                    ferramenta = (Ferramenta)GUILayout.Toolbar((int)ferramenta, Ferramentas, EditorStyles.toolbarButton);
                }
                else
                {
                    using (new EditorGUI.DisabledScope(pontos.Count < 3))
                        if (GUILayout.Button("Fechar forma", EditorStyles.toolbarButton))
                            FecharForma();
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("WATER", EditorStyles.toolbarButton))
                    OficinaWater.Abrir();
                if (GUILayout.Button("FIRE", EditorStyles.toolbarButton))
                    OficinaFire.Abrir();
                if (GUILayout.Button("Enquadrar", EditorStyles.toolbarButton))
                    enquadrar = true;
                encaixarNaGrade = GUILayout.Toggle(encaixarNaGrade, "Encaixar na grade", EditorStyles.toolbarButton);
            }
        }

        private void DesenharInspector()
        {
            indiceDaFormaPronta = EditorGUILayout.Popup("Forma pronta", indiceDaFormaPronta, NomesDasFormas);
            if (GUILayout.Button("Usar forma pronta"))
                UsarFormaPronta(FormasProntas[indiceDaFormaPronta]);

            DesenharOpcoesDaComposicao();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Peça", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            string novoNome = EditorGUILayout.TextField("Nome", nome);
            Color novaCor = EditorGUILayout.ColorField("Cor", cor);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(this, "Alterar peça");
                nome = novoNome;
                cor = novaCor;
                mensagem = null;
            }

            if (selecionado >= 0 && selecionado < pontos.Count)
            {
                EditorGUI.BeginChangeCheck();
                Vector2 posicao = EditorGUILayout.Vector2Field("Vértice selecionado", pontos[selecionado]);
                if (EditorGUI.EndChangeCheck() && PosicaoValida(posicao))
                {
                    Undo.RecordObject(this, "Ajustar vértice");
                    pontos[selecionado] = posicao;
                    AtualizarContorno();
                }
            }

            if (ferramenta == Ferramenta.Curvar && arestaSelecionada >= 0 && arestaSelecionada < curvas.Count)
            {
                using (new EditorGUI.DisabledScope(curvas[arestaSelecionada].Equals(Vector2.zero)))
                {
                    if (GUILayout.Button("Endireitar aresta"))
                    {
                        Undo.RecordObject(this, "Endireitar aresta");
                        curvas[arestaSelecionada] = Vector2.zero;
                        AtualizarContorno();
                    }
                }
            }

            EditorGUILayout.Space();
            modelo = (FormaGeometrica)EditorGUILayout.ObjectField("Forma de base", modelo, typeof(FormaGeometrica), true);
            using (new EditorGUI.DisabledScope(modelo == null))
                if (GUILayout.Button("Copiar para o desenho"))
                    CopiarModelo();

            DesenharOpcoesDoMovimento();

            EditorGUILayout.Space();
            if (fechado && !contornoValido)
                EditorGUILayout.HelpBox("Ajuste os vértices ou as curvas até o contorno ter área e bordas que não se cruzem.",
                    MessageType.Warning);
            else if (avisoDaComposicao != null)
                EditorGUILayout.HelpBox(avisoDaComposicao, MessageType.Warning);
            else
                EditorGUILayout.HelpBox(DicaDaFerramenta(), MessageType.Info);

            bool temArea = contornoValido && (!composicao.Ativa || triangulosCompostos.Count > 0);
            using (new EditorGUI.DisabledScope(!temArea || string.IsNullOrWhiteSpace(nome)))
                if (GUILayout.Button("Salvar em Obstáculos", GUILayout.Height(29f)))
                    Salvar();

            if (!string.IsNullOrEmpty(mensagem))
                EditorGUILayout.HelpBox(mensagem, tipoDaMensagem);
        }

        private void DesenharOpcoesDoMovimento()
        {
            EditorGUILayout.Space();
            dadosDoMovimento.Update();
            SerializedProperty adicionar = dadosDoMovimento.FindProperty(nameof(adicionarMovimento));
            EditorGUILayout.PropertyField(adicionar, new GUIContent("Adicionar movimento"));
            if (adicionar.boolValue)
            {
                SerializedProperty configuracao = dadosDoMovimento.FindProperty(nameof(movimento));
                EditorDoMovimentoDeObstaculo.DesenharCampos(configuracao.FindPropertyRelative);
            }
            if (dadosDoMovimento.ApplyModifiedProperties())
            {
                mensagem = null;
                Repaint();
            }

            if (TemTrajeto)
                marcandoTrajeto = GUILayout.Toggle(marcandoTrajeto, "Marcar pontos na grade", "Button");
            else
                marcandoTrajeto = false;
        }

        private void DesenharOpcoesDaComposicao()
        {
            if (composicao.ProporcaoDoFuro > 0f)
            {
                float proporcao = EditorGUILayout.Slider("Tamanho do furo", composicao.ProporcaoDoFuro, 0.15f, 0.9f);
                if (proporcao != composicao.ProporcaoDoFuro)
                {
                    Undo.RecordObject(this, "Ajustar furo do anel");
                    composicao.ProporcaoDoFuro = proporcao;
                    AtualizarContorno();
                }
            }

            int indice = Array.IndexOf(NomesDasFormas, composicao.SegundaForma) + 1;
            using (new EditorGUI.DisabledScope(!fechado))
            {
                int novaForma = EditorGUILayout.Popup("Segunda forma", indice, OpcoesDaSegundaForma);
                if (novaForma != indice)
                {
                    Undo.RecordObject(this, "Escolher segunda forma");
                    composicao.SegundaForma = novaForma == 0 ? null : NomesDasFormas[novaForma - 1];
                    if (indice == 0)
                    {
                        composicao.PosicaoDaSegunda = new Vector2(0.65f, 0f);
                        composicao.AnguloDaSegunda = 0f;
                        composicao.EscalaDaSegunda = 1f;
                        composicao.SubtrairSegunda = false;
                    }
                    AtualizarContorno();
                }
            }

            if (string.IsNullOrEmpty(composicao.SegundaForma))
                return;

            EditorGUI.BeginChangeCheck();
            bool subtrair = EditorGUILayout.ToggleLeft(new GUIContent("Subtrair da primeira",
                "Recorta da primeira forma apenas a área coberta pela segunda."), composicao.SubtrairSegunda);
            Vector2 posicao = EditorGUILayout.Vector2Field("Posição", composicao.PosicaoDaSegunda);
            float angulo = EditorGUILayout.FloatField("Rotação (°)", composicao.AnguloDaSegunda);
            float tamanho = EditorGUILayout.FloatField("Escala", composicao.EscalaDaSegunda);
            if (EditorGUI.EndChangeCheck() && PosicaoValida(posicao) && NumeroValido(angulo) &&
                NumeroValido(tamanho) && tamanho > 0f)
            {
                Undo.RecordObject(this, "Ajustar segunda forma");
                composicao.SubtrairSegunda = subtrair;
                composicao.PosicaoDaSegunda = posicao;
                composicao.AnguloDaSegunda = angulo;
                composicao.EscalaDaSegunda = tamanho;
                AtualizarContorno();
            }
            GUILayout.Label("Arraste o marcador laranja para mover.", EditorStyles.wordWrappedMiniLabel);
        }

        private string DicaDaFerramenta()
        {
            if (marcandoTrajeto && TemTrajeto)
                return "Clique na grade para acrescentar pontos ao trajeto da peça.";

            if (!fechado)
                return "Marque os vértices no desenho e clique no primeiro para fechar. Você também pode usar Fechar forma.";

            switch (ferramenta)
            {
                case Ferramenta.Inserir: return "Clique numa aresta para inserir um vértice.";
                case Ferramenta.Remover: return "Clique no vértice que quer remover. A forma precisa de pelo menos três.";
                case Ferramenta.Curvar: return "Arraste o marcador roxo no meio da aresta para dobrá-la para dentro ou para fora.";
                default: return "Arraste um vértice ou selecione-o para informar X e Y.";
            }
        }

        private void DesenharArea(Rect area)
        {
            var tela = new Rect(Vector2.zero, area.size);
            if (enquadrar && tela.width > 80f && tela.height > 80f)
            {
                Enquadrar(tela);
                enquadrar = false;
            }

            GUI.BeginGroup(area);
            try
            {
                if (GUI.enabled)
                    TratarMouse(tela);
                if (Event.current.type == EventType.Repaint)
                    DesenharTela(tela);
            }
            finally
            {
                GUI.EndGroup();
            }
        }

        private void DesenharTela(Rect tela)
        {
            PaletaDeCores.CoresDaOficina cores = JanelaPaletas.CoresDaOficina;
            EditorGUI.DrawRect(tela, cores.fundo);
            Vector2 origem = ParaTela(Vector2.zero, tela);
            float passo = escala * PassoDaGrade;
            if (passo < 9f)
                passo *= 4f;
            for (float x = Mathf.Repeat(origem.x, passo); x < tela.width; x += passo)
                EditorGUI.DrawRect(new Rect(x, 0f, 1f, tela.height), cores.grade);
            for (float y = Mathf.Repeat(origem.y, passo); y < tela.height; y += passo)
                EditorGUI.DrawRect(new Rect(0f, y, tela.width, 1f), cores.grade);
            EditorGUI.DrawRect(new Rect(origem.x, 0f, 1f, tela.height), cores.eixos);
            EditorGUI.DrawRect(new Rect(0f, origem.y, tela.width, 1f), cores.eixos);

            if (pontos.Count == 0)
            {
                DesenharTrajeto(tela, cores.controlesDeCurva);
                return;
            }

            Vector2 mouse = Event.current.mousePosition;
            bool mostrarProximoPonto = !fechado && tela.Contains(mouse);
            IReadOnlyList<Vector2> borda = fechado ? contorno : pontos;
            int quantidadeDaLinha = borda.Count + (fechado || mostrarProximoPonto ? 1 : 0);
            var linha = new Vector3[quantidadeDaLinha];
            for (int i = 0; i < borda.Count; i++)
                linha[i] = ParaTela(borda[i], tela);
            if (fechado)
                linha[borda.Count] = linha[0];
            else if (mostrarProximoPonto)
                linha[borda.Count] = ParaTela(PosicaoNoDesenho(mouse, tela), tela);

            var faces = composicao.Ativa ? triangulosCompostos : triangulos;
            Vector3[] preenchimento = linha;
            if (composicao.Ativa)
            {
                preenchimento = new Vector3[verticesCompostos.Count];
                for (int i = 0; i < preenchimento.Length; i++)
                    preenchimento[i] = ParaTela(verticesCompostos[i], tela);
            }

            Handles.BeginGUI();
            using (new Handles.DrawingScope(cor, Matrix4x4.identity))
            {
                var face = new Vector3[3];
                for (int i = 0; i < faces.Count; i += 3)
                {
                    face[0] = preenchimento[faces[i]];
                    face[1] = preenchimento[faces[i + 1]];
                    face[2] = preenchimento[faces[i + 2]];
                    Handles.DrawAAConvexPolygon(face);
                }
                Handles.color = fechado && !contornoValido ? cores.contornoDeErro : cores.contorno;
                if (linha.Length >= 2)
                    Handles.DrawAAPolyLine(2f, linha);
                DesenharContornoFechado(furoDaPrimeira, tela);
                Handles.color = CorDaSegundaForma;
                DesenharContornoFechado(contornoDaSegunda, tela);
                DesenharContornoFechado(furoDaSegunda, tela);
            }
            Handles.EndGUI();

            for (int i = 0; i < pontos.Count; i++)
            {
                float lado = selecionado == i ? 10f : 7f;
                Color corDoPonto = selecionado == i || (!fechado && i == 0) ? cores.vertices : cores.contorno;
                DesenharMarcador(ParaTela(pontos[i], tela), lado, corDoPonto);
            }
            if (fechado && ferramenta == Ferramenta.Curvar)
                for (int i = 0; i < pontos.Count; i++)
                    DesenharMarcador(ParaTela(MeioDaAresta(i) + curvas[i], tela),
                        arestaSelecionada == i ? 12f : 8f, cores.controlesDeCurva);
            if (contornoDaSegunda.Length > 0)
                DesenharMarcador(ParaTela(composicao.PosicaoDaSegunda, tela), 12f, CorDaSegundaForma);
            DesenharTrajeto(tela, cores.controlesDeCurva);
        }

        private void DesenharTrajeto(Rect tela, Color corDoTrajeto)
        {
            if (!TemTrajeto || movimento.ajustes?.pontosDoTrajeto is not { Count: > 0 } trajeto)
                return;

            var linha = new Vector3[trajeto.Count + 2];
            linha[0] = linha[linha.Length - 1] = ParaTela(Vector2.zero, tela);
            for (int i = 0; i < trajeto.Count; i++)
                linha[i + 1] = PosicaoValida(trajeto[i]) ? ParaTela(trajeto[i], tela) : linha[0];

            Handles.BeginGUI();
            using (new Handles.DrawingScope(corDoTrajeto, Matrix4x4.identity))
                Handles.DrawAAPolyLine(2f, linha);
            Handles.EndGUI();
            for (int i = 0; i <= trajeto.Count; i++)
            {
                Vector2 posicao = linha[i];
                DesenharMarcador(posicao, i == 0 ? 11f : 8f, corDoTrajeto);
                GUI.Label(new Rect(posicao.x + 7f, posicao.y - 14f, 40f, 20f),
                    i == 0 ? "Início" : i.ToString(), EditorStyles.miniLabel);
            }
        }

        private void DesenharContornoFechado(Vector2[] pontosDoContorno, Rect tela)
        {
            if (pontosDoContorno.Length < 3)
                return;

            var linha = new Vector3[pontosDoContorno.Length + 1];
            for (int i = 0; i < pontosDoContorno.Length; i++)
                linha[i] = ParaTela(pontosDoContorno[i], tela);
            linha[linha.Length - 1] = linha[0];
            Handles.DrawAAPolyLine(2f, linha);
        }

        private static void DesenharMarcador(Vector2 posicao, float lado, Color corDoPonto) =>
            EditorGUI.DrawRect(new Rect(posicao.x - lado * 0.5f, posicao.y - lado * 0.5f, lado, lado), corDoPonto);

        private void TratarMouse(Rect tela)
        {
            Event evento = Event.current;
            Vector2 mouse = evento.mousePosition;
            int controle = GUIUtility.GetControlID(ControleDaTela, FocusType.Passive, tela);
            switch (evento.GetTypeForControl(controle))
            {
                case EventType.MouseMove:
                    Repaint();
                    break;
                case EventType.ScrollWheel when tela.Contains(mouse):
                    Vector2 antes = ParaForma(mouse, tela);
                    escala = Mathf.Clamp(escala * Mathf.Pow(1.12f, -evento.delta.y), 10f, 420f);
                    centro += antes - ParaForma(mouse, tela);
                    evento.Use();
                    Repaint();
                    break;
                case EventType.MouseDown when tela.Contains(mouse):
                    if (evento.button == 2 && GUIUtility.hotControl == 0)
                    {
                        movendoVista = true;
                        GUIUtility.hotControl = controle;
                        evento.Use();
                    }
                    else if (evento.button == 0 && GUIUtility.hotControl == 0)
                    {
                        GUIUtility.keyboardControl = 0;
                        ClicarNaTela(mouse, tela, controle);
                        evento.Use();
                        Repaint();
                    }
                    break;
                case EventType.MouseDrag when GUIUtility.hotControl == controle:
                    if (movendoVista)
                        centro += new Vector2(-evento.delta.x, evento.delta.y) / escala;
                    else if (arrastandoSegundaForma)
                        MoverSegundaForma(PosicaoNoDesenho(mouse, tela));
                    else if (ferramenta == Ferramenta.Curvar)
                        MoverCurva(PosicaoNoDesenho(mouse, tela));
                    else
                        MoverVertice(PosicaoNoDesenho(mouse, tela));
                    evento.Use();
                    Repaint();
                    break;
                case EventType.MouseUp when GUIUtility.hotControl == controle:
                    GUIUtility.hotControl = 0;
                    arrastando = -1;
                    movendoVista = false;
                    arrastandoSegundaForma = false;
                    evento.Use();
                    break;
            }
        }

        private void ClicarNaTela(Vector2 mouse, Rect tela, int controle)
        {
            if (marcandoTrajeto && TemTrajeto)
            {
                Vector2 destino = PosicaoNoDesenho(mouse, tela);
                if (PosicaoValida(destino))
                {
                    Undo.RecordObject(this, "Marcar ponto do trajeto");
                    movimento.ajustes ??= new MovimentoDeObstaculo.Ajustes();
                    movimento.ajustes.pontosDoTrajeto ??= new List<Vector2>();
                    movimento.ajustes.pontosDoTrajeto.Add(destino);
                    mensagem = null;
                }
                return;
            }

            if (contornoDaSegunda.Length > 0 &&
                (mouse - ParaTela(composicao.PosicaoDaSegunda, tela)).sqrMagnitude <= RaioDoClique * RaioDoClique)
            {
                arrastandoSegundaForma = true;
                IniciarArraste(-1, controle);
                return;
            }

            int indice = EncontrarMarcador(mouse, tela, curva: fechado && ferramenta == Ferramenta.Curvar);
            if (!fechado)
            {
                Vector2 posicao = PosicaoNoDesenho(mouse, tela);
                if (indice < 0)
                    indice = pontos.IndexOf(posicao);
                if (indice == 0 && pontos.Count >= 3)
                {
                    FecharForma();
                }
                else if (indice < 0)
                {
                    Undo.RecordObject(this, "Desenhar vértice");
                    pontos.Add(posicao);
                    curvas.Add(Vector2.zero);
                    selecionado = pontos.Count - 1;
                    AtualizarContorno();
                }
                return;
            }

            switch (ferramenta)
            {
                case Ferramenta.Inserir:
                    if (indice < 0)
                        InserirVertice(mouse, tela);
                    break;
                case Ferramenta.Remover:
                    if (indice >= 0 && pontos.Count > 3)
                    {
                        Undo.RecordObject(this, "Remover vértice");
                        curvas[(indice + pontos.Count - 1) % pontos.Count] = Vector2.zero;
                        curvas.RemoveAt(indice);
                        pontos.RemoveAt(indice);
                        selecionado = -1;
                        arestaSelecionada = -1;
                        AtualizarContorno();
                    }
                    break;
                case Ferramenta.Curvar:
                    selecionado = -1;
                    arestaSelecionada = indice;
                    if (arestaSelecionada >= 0)
                        IniciarArraste(arestaSelecionada, controle);
                    break;
                default:
                    selecionado = indice;
                    if (indice >= 0)
                        IniciarArraste(indice, controle);
                    break;
            }
        }

        private void InserirVertice(Vector2 mouse, Rect tela)
        {
            int aresta = -1;
            float parametro = 0f;
            float distancia = RaioDoClique * RaioDoClique;
            for (int i = 0; i < pontos.Count; i++)
            {
                Vector2 inicio = pontos[i];
                Vector2 fim = pontos[(i + 1) % pontos.Count];
                Vector2 anterior = ParaTela(inicio, tela);
                float passoAnterior = 0f;
                foreach (var (ponto, passo) in ContornoComCurvas.AmostrasDaAresta(inicio, fim, curvas[i]))
                {
                    Vector2 proximo = ParaTela(ponto, tela);
                    Vector2 trecho = proximo - anterior;
                    if (trecho.sqrMagnitude > 0f)
                    {
                        float t = Mathf.Clamp01(Vector2.Dot(mouse - anterior, trecho) / trecho.sqrMagnitude);
                        float naAresta = Mathf.Lerp(passoAnterior, passo, t);
                        float atual = (mouse - (anterior + t * trecho)).sqrMagnitude;
                        if (atual < distancia && naAresta > 0f && naAresta < 1f)
                        {
                            distancia = atual;
                            aresta = i;
                            parametro = naAresta;
                        }
                    }
                    anterior = proximo;
                    passoAnterior = passo;
                }
            }
            if (aresta < 0)
                return;

            Undo.RecordObject(this, "Inserir vértice");
            Vector2 curvatura = curvas[aresta];
            Vector2 posicao = ContornoComCurvas.PontoNaAresta(pontos[aresta], pontos[(aresta + 1) % pontos.Count],
                curvatura, parametro);
            selecionado = aresta + 1;
            pontos.Insert(selecionado, posicao);
            // Dividir a Bézier mantém seu formato. O desvio acompanha o quadrado do intervalo.
            curvas[aresta] = curvatura * (parametro * parametro);
            float restante = 1f - parametro;
            curvas.Insert(selecionado, curvatura * (restante * restante));
            arestaSelecionada = -1;
            AtualizarContorno();
        }

        private int EncontrarMarcador(Vector2 mouse, Rect tela, bool curva)
        {
            int indice = -1;
            float distancia = RaioDoClique * RaioDoClique;
            for (int i = 0; i < pontos.Count; i++)
            {
                Vector2 posicao = curva ? MeioDaAresta(i) + curvas[i] : pontos[i];
                float atual = (mouse - ParaTela(posicao, tela)).sqrMagnitude;
                if (atual < distancia)
                {
                    distancia = atual;
                    indice = i;
                }
            }
            return indice;
        }

        private Vector2 MeioDaAresta(int indice) =>
            (pontos[indice] + pontos[(indice + 1) % pontos.Count]) * 0.5f;

        private void IniciarArraste(int indice, int controle)
        {
            arrastando = indice;
            registrouArraste = false;
            movendoVista = false;
            GUIUtility.hotControl = controle;
        }

        private void MoverVertice(Vector2 posicao)
        {
            if (arrastando < 0 || arrastando >= pontos.Count || pontos[arrastando].Equals(posicao))
                return;

            RegistrarArraste("Mover vértice");
            pontos[arrastando] = posicao;
            AtualizarContorno();
        }

        private void MoverSegundaForma(Vector2 posicao)
        {
            if (!PosicaoValida(posicao) || composicao.PosicaoDaSegunda.Equals(posicao))
                return;

            RegistrarArraste("Mover segunda forma");
            composicao.PosicaoDaSegunda = posicao;
            AtualizarContorno();
        }

        private void MoverCurva(Vector2 posicao)
        {
            if (arrastando < 0 || arrastando >= curvas.Count || !PosicaoValida(posicao))
                return;

            Vector2 desvio = posicao - MeioDaAresta(arrastando);
            if (curvas[arrastando].Equals(desvio))
                return;

            RegistrarArraste("Curvar aresta");
            curvas[arrastando] = desvio;
            AtualizarContorno();
        }

        private void RegistrarArraste(string acao)
        {
            if (registrouArraste)
                return;

            Undo.RegisterCompleteObjectUndo(this, acao);
            registrouArraste = true;
        }

        private void NovoDesenho()
        {
            Undo.RecordObject(this, "Novo desenho");
            pontos.Clear();
            curvas.Clear();
            fechado = false;
            composicao = default;
            adicionarMovimento = false;
            movimento = new MovimentoDeObstaculo.Configuracao();
            marcandoTrajeto = false;
            selecionado = -1;
            arestaSelecionada = -1;
            nome = NomeInicial;
            cor = JanelaPaletas.CoresDaOficina.novasPecas;
            enquadrar = true;
            AtualizarContorno();
        }

        private void FecharForma()
        {
            if (pontos.Count < 3)
                return;
            Undo.RecordObject(this, "Fechar forma");
            fechado = true;
            ferramenta = Ferramenta.Mover;
            AtualizarContorno();
        }

        private void UsarFormaPronta(MontadorDePistas.FormaPronta forma)
        {
            Undo.RecordObject(this, "Usar forma pronta");
            pontos.Clear();
            pontos.AddRange(forma.Pontas);
            curvas.Clear();
            curvas.AddRange(forma.Curvas);
            nome = forma.Nome;
            cor = forma.Cor;
            composicao.ProporcaoDoFuro = forma.ProporcaoDoFuro;
            PrepararDesenho();
        }

        private void CopiarModelo()
        {
            var colisor = modelo.GetComponent<PolygonCollider2D>();
            FormaGeometrica.Composicao configuracao = modelo.ComposicaoDaOficina;
            var novosPontos = new List<Vector2>();
            var novasCurvas = new List<Vector2>();
            if (!modelo.TentarCopiarDesenhoDaOficina(novosPontos, novasCurvas))
            {
                if (configuracao.Ativa || colisor.pathCount != 1)
                {
                    mensagem = "Escolha um desenho salvo na Oficina ou uma forma com um único contorno.";
                    tipoDaMensagem = MessageType.Warning;
                    return;
                }
                colisor.GetPath(0, novosPontos);
            }

            Undo.RecordObject(this, "Copiar forma de base");
            pontos.Clear();
            pontos.AddRange(novosPontos);
            curvas.Clear();
            curvas.AddRange(novasCurvas);
            for (int i = 0; i < pontos.Count; i++)
                pontos[i] += colisor.offset;
            composicao = configuracao;
            composicao.PosicaoDaSegunda += colisor.offset;
            nome = modelo.name + " - cópia";
            cor = modelo.Cor;
            var movimentoDoModelo = modelo.GetComponent<MovimentoDeObstaculo>();
            adicionarMovimento = movimentoDoModelo != null && movimentoDoModelo.enabled;
            movimento = movimentoDoModelo != null ? movimentoDoModelo.CopiarConfiguracao() : new MovimentoDeObstaculo.Configuracao();
            PrepararDesenho();
        }

        private void PrepararDesenho()
        {
            fechado = pontos.Count >= 3;
            selecionado = -1;
            arestaSelecionada = -1;
            arrastando = -1;
            arrastandoSegundaForma = false;
            marcandoTrajeto = false;
            ferramenta = Ferramenta.Mover;
            enquadrar = true;
            AtualizarContorno();
        }

        private void Salvar()
        {
            try
            {
                GameObject prefab = MontadorDePistas.SalvarFormaDaOficina(nome, cor, pontos.ToArray(), curvas.ToArray(),
                    composicao, partesCompostas, adicionarMovimento ? movimento : null);
                if (prefab == null)
                    throw new InvalidOperationException("O Unity ainda não conseguiu importar a peça salva.");
                mensagem = $"Peça salva em Obstáculos como {prefab.name}.";
                tipoDaMensagem = MessageType.Info;
                EditorGUIUtility.PingObject(prefab);
            }
            catch (Exception erro)
            {
                mensagem = erro.Message;
                tipoDaMensagem = MessageType.Error;
            }
        }

        private void AtualizarContorno()
        {
            while (curvas.Count < pontos.Count)
                curvas.Add(Vector2.zero);
            if (curvas.Count > pontos.Count)
                curvas.RemoveRange(pontos.Count, curvas.Count - pontos.Count);
            triangulos.Clear();
            if (fechado)
                ContornoComCurvas.Amostrar(pontos, curvas, contorno);
            else
                contorno.Clear();
            contornoValido = fechado && TriangulacaoDaForma.Tentar(contorno, triangulos);
            AtualizarComposicao();
            mensagem = null;
            Repaint();
        }

        private void AtualizarComposicao()
        {
            verticesCompostos.Clear();
            triangulosCompostos.Clear();
            partesCompostas = null;
            contornoDaSegunda = Array.Empty<Vector2>();
            furoDaPrimeira = Array.Empty<Vector2>();
            furoDaSegunda = Array.Empty<Vector2>();
            avisoDaComposicao = null;
            if (!contornoValido || !composicao.Ativa)
                return;

            try
            {
                Vector2[] primeira = contorno.ToArray();
                furoDaPrimeira = GeometriaDaOficina.ContornoDoFuro(primeira, composicao.ProporcaoDoFuro);
                if (!string.IsNullOrEmpty(composicao.SegundaForma))
                    PrepararSegundaForma();

                geometria ??= new GeometriaDaOficina();
                Vector2[][] partes = geometria.ComFuro(primeira, furoDaPrimeira);
                if (contornoDaSegunda.Length > 0)
                {
                    Vector2[][] segunda = geometria.ComFuro(contornoDaSegunda, furoDaSegunda);
                    partes = geometria.Combinar(partes, segunda, composicao.SubtrairSegunda);
                }

                foreach (Vector2[] parte in partes)
                    TriangulacaoDaForma.AdicionarParteConvexa(parte, verticesCompostos, triangulosCompostos);
                partesCompostas = partes;
                if (triangulosCompostos.Count == 0)
                    avisoDaComposicao = "A composição ficou sem área. Ajuste o furo ou a posição da segunda forma.";
            }
            catch (Exception erro)
            {
                avisoDaComposicao = erro.Message;
            }
        }

        private void PrepararSegundaForma()
        {
            int indice = Array.IndexOf(NomesDasFormas, composicao.SegundaForma);
            if (indice < 0)
                throw new InvalidOperationException("Escolha novamente a segunda forma da composição.");

            MontadorDePistas.FormaPronta forma = FormasProntas[indice];
            var amostras = new List<Vector2>();
            ContornoComCurvas.Amostrar(forma.Pontas, forma.Curvas, amostras);
            float angulo = composicao.AnguloDaSegunda * Mathf.Deg2Rad;
            float cosseno = Mathf.Cos(angulo) * composicao.EscalaDaSegunda;
            float seno = Mathf.Sin(angulo) * composicao.EscalaDaSegunda;
            var segunda = new Vector2[amostras.Count];
            for (int i = 0; i < amostras.Count; i++)
            {
                Vector2 ponto = amostras[i];
                segunda[i] = composicao.PosicaoDaSegunda + new Vector2(
                    ponto.x * cosseno - ponto.y * seno, ponto.x * seno + ponto.y * cosseno);
            }

            if (!TriangulacaoDaForma.Tentar(segunda, new List<int>()))
                throw new InvalidOperationException("A segunda forma precisa ter área e vértices separados. Ajuste a escala.");

            contornoDaSegunda = segunda;
            furoDaSegunda = GeometriaDaOficina.ContornoDoFuro(segunda, forma.ProporcaoDoFuro);
        }

        private void Enquadrar(Rect tela)
        {
            centro = Vector2.zero;
            escala = EscalaInicial;
            if (pontos.Count == 0)
                return;

            IReadOnlyList<Vector2> borda = fechado ? contorno : pontos;
            Vector2 min = borda[0];
            Vector2 max = borda[0];
            foreach (Vector2 ponto in borda.Concat(contornoDaSegunda))
            {
                min = Vector2.Min(min, ponto);
                max = Vector2.Max(max, ponto);
            }
            centro = (min + max) * 0.5f;
            Vector2 tamanho = max - min;
            escala = Mathf.Clamp(Mathf.Min((tela.width - 60f) / Mathf.Max(tamanho.x, 0.01f),
                (tela.height - 60f) / Mathf.Max(tamanho.y, 0.01f)), 10f, 420f);
        }

        private Vector2 ParaTela(Vector2 ponto, Rect tela) =>
            tela.center + new Vector2(ponto.x - centro.x, centro.y - ponto.y) * escala;

        private Vector2 ParaForma(Vector2 ponto, Rect tela) =>
            centro + new Vector2(ponto.x - tela.center.x, tela.center.y - ponto.y) / escala;

        private Vector2 PosicaoNoDesenho(Vector2 mouse, Rect tela)
        {
            Vector2 ponto = ParaForma(mouse, tela);
            if (!encaixarNaGrade)
                return ponto;
            return new Vector2(Mathf.Round(ponto.x / PassoDaGrade), Mathf.Round(ponto.y / PassoDaGrade)) * PassoDaGrade;
        }

        private static bool PosicaoValida(Vector2 ponto) => NumeroValido(ponto.x) && NumeroValido(ponto.y);

        private static bool NumeroValido(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
