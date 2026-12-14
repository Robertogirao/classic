using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Planejador = PistasModulares.PlanejadorDeEventos;

namespace PistasModulares
{
    [InitializeOnLoad]
    internal sealed class JanelaTorneio : EditorWindow
    {
        private const string Chave = "Pistas.TorneioPendente";
        private const string Pasta = "Assets/Pistas/Quadros";
        private static readonly string[] Idiomas = { "Do tema", "Português (Brasil)", "Inglês" };
        private static readonly System.Random SorteioDaSessao = new System.Random();

        [SerializeField] private int quantidade = 4;
        [SerializeField] private int eliminacoes = 1;
        [SerializeField] private int semente = 42;
        [SerializeField] private bool usarSementeManual;
        [SerializeField] private int ultimaSementeSorteada;
        [SerializeField] private bool permitirReuso;
        [SerializeField] private bool usarSoPacote;
        [SerializeField] private TemaDeBolinhas tema;
        [SerializeField] private PaletaDeCores paleta;
        [SerializeField] private Texture2D wallpaper;
        [SerializeField] private Torneio.Apresentacao apresentacao = new Torneio.Apresentacao();
        [SerializeField] private string pastaDasMusicas;
        [SerializeField] private bool gravarAutomaticamente;
        [SerializeField] private Vector2 posicaoDaRolagem;
        [SerializeField] private string nomes = "";
        [SerializeField] private string aviso;
        [SerializeField] private QuadroEspecial quadroEspecial;
        [SerializeField] private int etapaDoQuadroEspecial = 1;
        private QuadroSalvo quadroDeAbertura;
        private string guidDoQuadroDeAbertura;

        // Ao Play só vai a sequência já resolvida, nunca o catálogo de elementos.
        [SerializeField] private bool preverSpecialStages;
        [SerializeField] private bool preverSecondChance;
        [SerializeField] private CatalogoDeElementos catalogoDeElementos;
        private int? sementeDaPrevia;
        private bool previaSimulada;
        private bool ComEventos => preverSpecialStages || preverSecondChance;

        private static string ChaveDoQuadroDeAbertura => "Pistas.QuadroDeAbertura." + Application.dataPath;
        private string GuidDoWallpaper => wallpaper == null
            ? "" : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(wallpaper));
        private string GuidDaPaleta => paleta == null
            ? "" : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(paleta));

        [Serializable]
        private sealed class Configuracao
        {
            public Torneio.Quadro[] quadros;
            public string guidDoTema;
            public string guidDaPaleta;
            public string guidDoWallpaper;
            public string guidDaMusica;
            public string[] faixasDaPasta;
            public MusicasDoTorneio.Faixa[] creditosDasMusicas;
            public string nomeDoTema;
            public int quantidade;
            public string[] nomes;
            public int eliminacoes;
            public int semente;
            public bool gravarAutomaticamente;
            public Torneio.Apresentacao apresentacao;
        }

        static JanelaTorneio()
        {
            EditorApplication.playModeStateChanged += AoMudarModo;
            AssemblyReloadEvents.beforeAssemblyReload += GravacaoDoTorneio.Encerrar;
        }

        [MenuItem("Torneio/Abrir painel", false, 0)]
        private static void Abrir()
        {
            var janela = GetWindow<JanelaTorneio>("Torneio");
            janela.minSize = new Vector2(400f, 505f);
            janela.AplicarCorAoQuadroAberto();
        }

        private void OnEnable()
        {
            PreferenciasDoTorneio preferencias = PreferenciasDoTorneio.instance;
            if (preferencias.Gravadas)
            {
                quantidade = preferencias.quantidade;
                eliminacoes = preferencias.eliminacoes;
                semente = preferencias.semente;
                usarSementeManual = preferencias.usarSementeManual;
                ultimaSementeSorteada = preferencias.ultimaSementeSorteada;
                permitirReuso = preferencias.permitirReuso;
                usarSoPacote = preferencias.usarSoPacote;
                tema = CarregarPorGuid<TemaDeBolinhas>(preferencias.guidDoTema);
                paleta = CarregarPorGuid<PaletaDeCores>(preferencias.guidDaPaleta);
                wallpaper = CarregarPorGuid<Texture2D>(preferencias.guidDoWallpaper);
                guidDoQuadroDeAbertura = preferencias.guidDaAbertura;
                quadroEspecial = CarregarPorGuid<QuadroEspecial>(preferencias.guidDoQuadroEspecial);
                etapaDoQuadroEspecial = Mathf.Max(1, preferencias.etapaDoQuadroEspecial);
                apresentacao = preferencias.apresentacao;
                pastaDasMusicas = preferencias.pastaDasMusicas;
                gravarAutomaticamente = preferencias.gravarAutomaticamente;
                nomes = preferencias.nomes ?? "";
            }
            else
            {
                guidDoQuadroDeAbertura = EditorPrefs.GetString(ChaveDoQuadroDeAbertura, "");
            }
            apresentacao ??= new Torneio.Apresentacao();
            apresentacao.ConfigurarRitmoDoGrupo(apresentacao.SegundosPorZoomEmGrupo, apresentacao.SegundosPorEntradaEmGrupo);
            if (!preferencias.wallpaperConfigurado)
                apresentacao.opacidadeDoWallpaper = Torneio.Apresentacao.OpacidadePadraoDoWallpaper;
            if (!preferencias.tempoDaAberturaConfigurado)
                apresentacao.segundosDaAbertura = Torneio.Apresentacao.TempoPadraoDaAbertura;
            if (!preferencias.volumeDaMusicaConfigurado)
                apresentacao.volumeDaMusica = 1f;
            quadroDeAbertura = CarregarPorGuid<QuadroSalvo>(guidDoQuadroDeAbertura);
        }

        private static T CarregarPorGuid<T>(string guid) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(guid))
                return null;

            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            return string.IsNullOrEmpty(caminho) ? null : AssetDatabase.LoadAssetAtPath<T>(caminho);
        }

        private void SalvarPreferencias()
        {
            PreferenciasDoTorneio preferencias = PreferenciasDoTorneio.instance;
            preferencias.quantidade = quantidade;
            preferencias.eliminacoes = eliminacoes;
            preferencias.semente = semente;
            preferencias.usarSementeManual = usarSementeManual;
            preferencias.ultimaSementeSorteada = ultimaSementeSorteada;
            preferencias.permitirReuso = permitirReuso;
            preferencias.usarSoPacote = usarSoPacote;
            preferencias.guidDoTema = tema == null ? "" : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(tema));
            preferencias.guidDaPaleta = GuidDaPaleta;
            preferencias.guidDoWallpaper = GuidDoWallpaper;
            preferencias.wallpaperConfigurado = true;
            preferencias.tempoDaAberturaConfigurado = true;
            preferencias.volumeDaMusicaConfigurado = true;
            preferencias.pastaDasMusicas = pastaDasMusicas;
            preferencias.gravarAutomaticamente = gravarAutomaticamente;
            preferencias.guidDaAbertura = guidDoQuadroDeAbertura;
            preferencias.guidDoQuadroEspecial = quadroEspecial != null
                ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(quadroEspecial)) : "";
            preferencias.etapaDoQuadroEspecial = etapaDoQuadroEspecial;
            preferencias.apresentacao = apresentacao;
            preferencias.nomes = nomes;
            preferencias.Gravar();
        }

        internal static void SalvarPreferenciasParaBackup()
        {
            JanelaTorneio janela = Resources.FindObjectsOfTypeAll<JanelaTorneio>().FirstOrDefault();
            if (janela != null)
            {
                janela.SalvarPreferencias();
                return;
            }

            PreferenciasDoTorneio preferencias = PreferenciasDoTorneio.instance;
            if (!preferencias.Gravadas)
            {
                preferencias.guidDaAbertura = EditorPrefs.GetString(ChaveDoQuadroDeAbertura, "");
                preferencias.Gravar();
            }
        }

        private void OnGUI()
        {
            using var rolagem = new EditorGUILayout.ScrollViewScope(posicaoDaRolagem);
            posicaoDaRolagem = rolagem.scrollPosition;
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                EditorGUI.BeginChangeCheck();
                var paletaAnterior = paleta;
                using (new EditorGUILayout.HorizontalScope())
                {
                    paleta = (PaletaDeCores)EditorGUILayout.ObjectField(new GUIContent("Paleta de cores",
                        "Escolha o visual do HUD e das telas do torneio, como Derby Night. Deixe vazio para usar o visual original do Zappy."),
                        paleta, typeof(PaletaDeCores), false);
                    if (GUILayout.Button("Editar paletas", GUILayout.Width(90f)))
                        JanelaPaletas.Mostrar(paleta);
                }
                var temaEscolhido = (TemaDeBolinhas)EditorGUILayout.ObjectField("Tema de bolinhas", tema,
                    typeof(TemaDeBolinhas), false);
                int maximo = temaEscolhido != null
                    ? Mathf.Clamp(temaEscolhido.Bolinhas.Count, 2, TesteDaPista.MaximoDeBolinhas)
                    : TesteDaPista.MaximoDeBolinhas;
                if (temaEscolhido != tema)
                {
                    tema = temaEscolhido;
                    if (tema != null)
                        quantidade = maximo;
                    aviso = null;
                }

                using (new EditorGUI.DisabledScope(ComEventos))
                    quadroEspecial = (QuadroEspecial)EditorGUILayout.ObjectField("Quadro especial", quadroEspecial,
                        typeof(QuadroEspecial), false);

                apresentacao.finalAleatorio = EditorGUILayout.Toggle(new GUIContent("Final aleatório",
                    "Sorteia uma das três animações ao revelar a campeã."), apresentacao.finalAleatorio);
                using (new EditorGUI.DisabledScope(apresentacao.finalAleatorio))
                    apresentacao.animacaoDaCampea = (EstiloDaVitoria)EditorGUILayout.EnumPopup(
                        "Animação da campeã", apresentacao.animacaoDaCampea);
                bool idiomaDaPaleta = paleta != null && paleta.Telas.ForcaIngles;
                using (new EditorGUI.DisabledScope(idiomaDaPaleta))
                {
                    Torneio.Idioma exibido = idiomaDaPaleta ? Torneio.Idioma.Ingles : apresentacao.idioma;
                    var idiomaEscolhido = (Torneio.Idioma)EditorGUILayout.Popup("Idioma do torneio", (int)exibido, Idiomas);
                    if (!idiomaDaPaleta)
                        apresentacao.idioma = idiomaEscolhido;
                }
                apresentacao.coroa = (Torneio.EstiloDaCoroa)EditorGUILayout.EnumPopup(
                    new GUIContent("Coroa", "Aleatória sorteia uma das seis coroas ao iniciar e usa a escolhida até o fim do torneio."),
                    apresentacao.coroa);
                quantidade = EditorGUILayout.IntSlider("Bolinhas", Mathf.Clamp(quantidade, 2, maximo), 2, maximo);
                eliminacoes = EditorGUILayout.IntSlider("Eliminações por rodada", eliminacoes, 1, quantidade - 1);
                DesenharVelocidadeDaCorrida();
                usarSementeManual = !EditorGUILayout.Toggle("Semente aleatória", !usarSementeManual);
                if (usarSementeManual)
                    semente = EditorGUILayout.IntField("Semente do sorteio", semente);
                if (ultimaSementeSorteada > 0)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.PrefixLabel("Última semente sorteada");
                        EditorGUILayout.SelectableLabel(ultimaSementeSorteada.ToString(), EditorStyles.textField,
                            GUILayout.Height(EditorGUIUtility.singleLineHeight));
                    }
                }
                apresentacao.segundosDaAbertura = LerDuracao("Tempo de abertura (s)",
                    apresentacao.segundosDaAbertura);
                if (paleta != null && paleta.Telas.abertura == PaletaDeCores.ModoDeAbertura.SoBolinhas)
                {
                    var estiloAnterior = apresentacao.estiloDaEntradaDasBolinhas;
                    apresentacao.estiloDaEntradaDasBolinhas = (Torneio.EstiloDaEntrada)EditorGUILayout.EnumPopup(
                        new GUIContent("Estilo da entrada", "Aleatória sorteia um dos seis estilos ao iniciar o torneio."),
                        estiloAnterior);
                    if (estiloAnterior != apresentacao.estiloDaEntradaDasBolinhas && apresentacao.segundosDaEntradaDasBolinhas <= 0f)
                        apresentacao.segundosDaEntradaDasBolinhas = 1.5f;

                    float entrada = LerDuracao("Duração da entrada (s)", apresentacao.segundosDaEntradaDasBolinhas);
                    apresentacao.segundosDaEntradaDasBolinhas = Mathf.Min(entrada, apresentacao.segundosDaAbertura);
                }
                apresentacao.segundosDeEsperaNaLargada = LerDuracao("Espera na largada (s)",
                    apresentacao.segundosDeEsperaNaLargada);
                apresentacao.segundosDoZoomDaEliminacao = LerDuracao("Zoom individual (s)",
                    apresentacao.segundosDoZoomDaEliminacao);
                apresentacao.animarEliminacoes = EditorGUILayout.Toggle(new GUIContent("Animar eliminações",
                    "Anima o zoom na pista e a entrada dos retratos e nomes nas eliminações individuais e em grupo."),
                    apresentacao.animarEliminacoes);
                using (new EditorGUI.DisabledScope(!apresentacao.animarEliminacoes))
                {
                    float zoomDoGrupo = LerDuracao("Zoom por bolinha (s)", apresentacao.SegundosPorZoomEmGrupo,
                        "Tempo de foco em cada bolinha nas eliminações em grupo. Use zero para pular esses focos.");
                    float entradaDoGrupo = LerDuracao("Entrada dos nomes (s)", apresentacao.SegundosPorEntradaEmGrupo,
                        "Duração da entrada de cada participante no grupo. O próximo nome começa na metade da animação anterior. Use zero para exibir todos juntos.");
                    apresentacao.ConfigurarRitmoDoGrupo(zoomDoGrupo, entradaDoGrupo);
                }
                apresentacao.segundosDaEliminacaoIndividual = LerDuracao("Eliminação individual (mín. s)",
                    apresentacao.segundosDaEliminacaoIndividual);
                apresentacao.descolorirEliminadas = EditorGUILayout.Toggle(new GUIContent("Descolorir bolinhas eliminadas",
                    "As bolinhas perdem a cor ao entrar na esteira de eliminação."), apresentacao.descolorirEliminadas);
                if (tema != null)
                    apresentacao.segundosPorPaginaDeEliminadas = LerDuracao("Grupo por página (mín. s)",
                        apresentacao.segundosPorPaginaDeEliminadas);

                Color corDoContorno = EditorGUILayout.ColorField(new GUIContent("Cor do contorno",
                    "Cor dos contornos nas telas do torneio e do ponto de renascimento."), apresentacao.corDoContorno,
                    true, false, false);
                if (!corDoContorno.Equals(apresentacao.corDoContorno))
                {
                    apresentacao.corDoContorno = corDoContorno;
                    AplicarCorAoQuadroAberto();
                }
                apresentacao.mostrarMolduraDaPista = EditorGUILayout.Toggle("Mostrar paredes e moldura",
                    apresentacao.mostrarMolduraDaPista);
                PaletaDeCores.CoresDaPista cores = paleta != null ? paleta.Pista : null;
                if (cores != null && cores.wallpaper != null)
                {
                    using (new EditorGUI.DisabledScope(true))
                        EditorGUILayout.ObjectField(new GUIContent("Wallpaper da paleta", "Edite na aba Pista da paleta."),
                            cores.wallpaper, typeof(Texture2D), false);
                    EditorGUILayout.LabelField("Opacidade da paleta", $"{Mathf.RoundToInt(cores.opacidadeDoWallpaper * 100f)}%");
                }
                else
                {
                    wallpaper = (Texture2D)EditorGUILayout.ObjectField(new GUIContent("Wallpaper",
                        "Arraste uma imagem do painel Project para usá-la atrás de todas as pistas."),
                        wallpaper, typeof(Texture2D), false);
                    using (new EditorGUI.DisabledScope(wallpaper == null))
                    {
                        int opacidade = Mathf.RoundToInt(apresentacao.opacidadeDoWallpaper * 100f);
                        apresentacao.opacidadeDoWallpaper = EditorGUILayout.IntSlider(new GUIContent("Opacidade do wallpaper (%)",
                            "0% mantém o fundo da pista. 100% mostra a imagem na opacidade original."),
                            opacidade, 0, 100) / 100f;
                    }
                }
                permitirReuso = EditorGUILayout.Toggle("Permitir repetir quadros", permitirReuso);
                usarSoPacote = EditorGUILayout.Toggle("Usar só o pacote de 20", usarSoPacote);
                int rodadas = (quantidade + eliminacoes - 2) / eliminacoes;
                EditorGUILayout.LabelField(ComEventos ? "Rodadas de referência (Classic)" : "Rodadas previstas", rodadas.ToString());
                if (quadroEspecial != null)
                    using (new EditorGUI.DisabledScope(ComEventos))
                        etapaDoQuadroEspecial = EditorGUILayout.IntSlider("Etapa do quadro especial", etapaDoQuadroEspecial, 1, rodadas);
                bool limparAbertura = false;
                using (new EditorGUI.DisabledScope(!ComEventos && quadroEspecial != null && etapaDoQuadroEspecial == 1))
                {
                    var aberturaEscolhida = (QuadroSalvo)EditorGUILayout.ObjectField("Quadro de abertura", quadroDeAbertura,
                        typeof(QuadroSalvo), false);
                    if (aberturaEscolhida != quadroDeAbertura)
                        DefinirQuadroDeAbertura(aberturaEscolhida);
                    limparAbertura = quadroDeAbertura == null && !string.IsNullOrEmpty(guidDoQuadroDeAbertura) &&
                        GUILayout.Button("Sortear a abertura");
                    if (limparAbertura)
                        DefinirQuadroDeAbertura(null);
                }
                if (tema == null)
                {
                    EditorGUILayout.LabelField("Nomes dos participantes (opcional, um por linha)");
                    nomes = EditorGUILayout.TextArea(nomes, GUILayout.MinHeight(90f));
                }
                bool alterouPasta = DesenharPastaDasMusicas();
                if (GUILayout.Button("Músicas e créditos"))
                    JanelaMusicasDoTorneio.Abrir();
                int volume = Mathf.RoundToInt(apresentacao.volumeDaMusica * 100f);
                apresentacao.volumeDaMusica = EditorGUILayout.IntSlider(new GUIContent("Volume das músicas (%)",
                    "Ajusta apenas o volume da trilha do torneio."), volume, 0, 100) / 100f;
                apresentacao.desativarAudioDasEliminadas = !EditorGUILayout.Toggle(new GUIContent("Tocar áudio das eliminadas",
                    "Desmarque para manter a trilha tocando durante as eliminações."), !apresentacao.desativarAudioDasEliminadas);
                gravarAutomaticamente = EditorGUILayout.Toggle(new GUIContent("Gravar automaticamente",
                    "Usa as opções salvas no Unity Recorder com a fonte Game View e salva o vídeo 20 s após a animação da campeã."),
                    gravarAutomaticamente);
                if (EditorGUI.EndChangeCheck() || limparAbertura || alterouPasta)
                    SalvarPreferencias();
                if (paleta != paletaAnterior)
                    JanelaPaletas.AtualizarOficina();
                DesenharPlanejador();
                if (GUILayout.Button("Iniciar torneio"))
                    Iniciar(escolherMusica: true);
                if (GUILayout.Button("Iniciar sem música"))
                    Iniciar(escolherMusica: false);
            }

            if (!string.IsNullOrEmpty(aviso))
                EditorGUILayout.HelpBox(aviso, MessageType.Warning);
        }

        private void DesenharVelocidadeDaCorrida()
        {
            EditorGUILayout.LabelField(new GUIContent("Velocidade da corrida (%)",
                "Vale para todas as rodadas do torneio, da largada à última vaga. A música e as apresentações mantêm o ritmo original."),
                EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                int valor = EditorGUILayout.IntSlider(apresentacao.VelocidadeDaCorrida, 50, 100);
                if (GUILayout.Button(new GUIContent("100%", "Restaurar a velocidade normal da corrida."), GUILayout.Width(60f)))
                {
                    valor = 100;
                    GUI.changed = true;
                }
                apresentacao.velocidadeDaCorrida = valor;
            }
            int velocidade = apresentacao.VelocidadeDaCorrida;
            EditorGUILayout.LabelField(velocidade == 100
                ? "Ritmo normal. Em 50%, a corrida dura o dobro."
                : $"A {velocidade}%, 10 s de corrida duram cerca de {1000f / velocidade:0.#} s.",
                EditorStyles.wordWrappedMiniLabel);
        }

        private bool DesenharPastaDasMusicas()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel("Pasta de músicas");
                EditorGUILayout.SelectableLabel(string.IsNullOrEmpty(pastaDasMusicas) ? "Nenhuma" : pastaDasMusicas,
                    EditorStyles.textField, GUILayout.Height(EditorGUIUtility.singleLineHeight));
                if (GUILayout.Button("Escolher…", GUILayout.Width(80f)))
                {
                    string inicial = Directory.Exists(pastaDasMusicas)
                        ? Path.GetFullPath(pastaDasMusicas) : ImportadorDeAudio.PastaInicial;
                    string selecionada = EditorUtility.OpenFolderPanel("Escolher pasta de músicas", inicial, "");
                    if (!string.IsNullOrEmpty(selecionada))
                    {
                        string relativa = FileUtil.GetProjectRelativePath(selecionada);
                        pastaDasMusicas = string.IsNullOrEmpty(relativa) ? selecionada : relativa;
                        aviso = null;
                        return true;
                    }
                }

                if (!string.IsNullOrEmpty(pastaDasMusicas) && GUILayout.Button("Limpar", GUILayout.Width(55f)))
                {
                    pastaDasMusicas = "";
                    aviso = null;
                    return true;
                }
            }

            return false;
        }

        private void AplicarCorAoQuadroAberto()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
                return;

            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || !cena.isLoaded)
                return;

            Color cor = apresentacao.CorDoContorno;
            bool alterou = false;
            foreach (TesteDaPista teste in cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<TesteDaPista>()))
            {
                SpriteRenderer visual = teste.VisualDoRenascimento;
                if (visual == null || visual.gameObject.scene != cena || visual.color.Equals(cor))
                    continue;

                Undo.RecordObject(visual, "Alterar cor do renascimento");
                visual.color = cor;
                if (PrefabUtility.IsPartOfPrefabInstance(visual))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
                alterou = true;
            }
            if (alterou)
            {
                EditorSceneManager.MarkSceneDirty(cena);
                SceneView.RepaintAll();
            }
        }

        private void DefinirQuadroDeAbertura(QuadroSalvo quadro)
        {
            if (QuadrosParaPng.EhSomentePng(quadro))
            {
                aviso = "Esse quadro é exclusivo para exportar PNG. Escolha um quadro da biblioteca do torneio.";
                return;
            }

            quadroDeAbertura = quadro;
            guidDoQuadroDeAbertura = quadro != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(quadro)) : "";
            aviso = null;
        }

        private static float LerDuracao(string rotulo, float valor, string dica = "")
        {
            float segundos = EditorGUILayout.FloatField(new GUIContent(rotulo, dica), valor);
            return float.IsNaN(segundos) || float.IsInfinity(segundos) ? valor : Mathf.Max(0f, segundos);
        }

        private bool abrirVisualDosEventos;

        private void DesenharPlanejador()
        {
            using var painel = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Planejador de eventos", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            preverSpecialStages = EditorGUILayout.Toggle("Special Stages", preverSpecialStages);
            preverSecondChance = EditorGUILayout.Toggle("Second Chance", preverSecondChance);
            if (preverSpecialStages)
            {
                catalogoDeElementos = (CatalogoDeElementos)EditorGUILayout.ObjectField(new GUIContent("Elementos (opcional)",
                    "Vazio usa o catálogo padrão. Para criar outro, use Create > Pistas > Catálogo de elementos."),
                    catalogoDeElementos, typeof(CatalogoDeElementos), false);
            }
            if (EditorGUI.EndChangeCheck())
                aviso = null;
            if (ComEventos)
            {
                abrirVisualDosEventos = EditorGUILayout.Foldout(abrirVisualDosEventos, "Apresentação dos eventos", true);
                if (abrirVisualDosEventos)
                {
                    EditorGUI.BeginChangeCheck();
                    JanelaVisualDosEventos.Controles(apresentacao.eventos ??= new OpcoesDeEventos(),
                        preverSecondChance, preverSpecialStages);
                    if (EditorGUI.EndChangeCheck()) SalvarPreferencias();
                }
            }
            string nota = ComEventos ? "O plano é gerado ao iniciar. A prévia é opcional." : "";
            if (preverSpecialStages)
            {
                if (catalogoDeElementos == null)
                    nota += " Catálogo padrão em Quadros Especiais/Elementos.";
                nota += " Só entram elementos disponíveis. Um elemento único pode se repetir. Corte dobrado.";
            }
            if (ComEventos && quadroEspecial != null)
                nota += $" O quadro manual {quadroEspecial.name} fica reservado ao Classic.";
            if (!usarSementeManual)
                nota += " Cada início sorteia uma nova semente. Para repetir a prévia, use a semente manual.";
            if (nota.Length > 0)
                EditorGUILayout.HelpBox(nota.Trim(), MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                bool gerar = GUILayout.Button("Gerar prévia");
                bool simular = preverSpecialStages && GUILayout.Button(new GUIContent("Simular catálogo",
                    "Inclui elementos em desenvolvimento somente para estudo. Este sorteio não vai para o Play."));
                if (gerar || simular)
                    MostrarPrevia(usarSementeManual ? semente : new System.Random(Guid.NewGuid().GetHashCode()).Next(1, int.MaxValue), simular);
                if (!usarSementeManual && sementeDaPrevia.HasValue && GUILayout.Button($"Repetir {sementeDaPrevia.Value}"))
                    MostrarPrevia(sementeDaPrevia.Value, preverSpecialStages && previaSimulada);
            }
        }

        private void MostrarPrevia(int valor, bool simulacao)
        {
            sementeDaPrevia = valor;
            previaSimulada = simulacao;
            JanelaPreviaDoTorneio.Mostrar(GerarPlano(valor, out _, simulacao));
        }

        private Planejador.Plano GerarPlano(int valor, out Torneio.Quadro[] classic, bool simulacao = false,
            List<Planejador.Quadro> executaveis = null)
        {
            classic = null;
            var config = new Planejador.Opcoes
            {
                Participantes = quantidade, Eliminacoes = eliminacoes, Semente = valor,
                Especiais = preverSpecialStages, Repescagens = preverSecondChance,
                Repetir = permitirReuso, SoPacote = usarSoPacote, Simulacao = preverSpecialStages && simulacao
            };
            Planejador.Plano Falha(string motivo) => new Planejador.Plano(config) { Erro = motivo };
            QuadroSalvo[] registros = CarregarQuadros();
            if (!ComEventos)
            {
                string anterior = aviso;
                try
                {
                    classic = Planejar(registros, valor);
                    if (classic == null)
                        return Falha(aviso);
                    if (quadroEspecial != null && classic.Any(q => q.agua.Ativo &&
                        q.caminho.StartsWith(CatalogoDeElementos.PastaReservada, StringComparison.OrdinalIgnoreCase)))
                        return Falha("O quadro manual do Classic não pode usar uma cena reservada aos elementos.");
                    var plano = Planejador.DescreverClassic(config, classic.Select(q =>
                        new Planejador.Quadro { Nome = q.nome, Caminho = q.caminho }));
                    if (quadroEspecial != null)
                        plano.Observacao = $"O quadro manual {quadroEspecial.name} usa a regra normal do Classic.";
                    return plano;
                }
                finally { aviso = anterior; }
            }

            if (quadroDeAbertura != null || !string.IsNullOrEmpty(guidDoQuadroDeAbertura))
            {
                if (quadroDeAbertura == null || !registros.Contains(quadroDeAbertura))
                    return Falha("Escolha uma abertura da biblioteca ou volte a sortear a abertura.");
                config.Abertura = AssetDatabase.GetAssetPath(quadroDeAbertura.Cena);
            }
            var biblioteca = registros.Select(q =>
            {
                string caminho = AssetDatabase.GetAssetPath(q.Cena);
                return new Planejador.Quadro
                {
                    Nome = q.Nome, Caminho = caminho, Minimo = q.Minimo, Maximo = q.Maximo,
                    Final = EhQuadroFinal(q),
                    Pacote = caminho.StartsWith(MontadorDePistas.PastaDoPacote + "/", StringComparison.Ordinal)
                };
            }).ToList();
            string restricoes = null;
            if (preverSpecialStages)
            {
                var catalogo = catalogoDeElementos != null ? catalogoDeElementos :
                    CarregarPorGuid<CatalogoDeElementos>(CatalogoDeElementos.GuidPadrao);
                restricoes = CatalogoDeElementos.Adicionar(catalogo, biblioteca, config.Simulacao);
                if (!biblioteca.Any(q => q.Especial))
                    return Falha(restricoes);
            }
            if (!config.Simulacao && executaveis != null)
                executaveis.AddRange(biblioteca.Where(q => q.Especial));
            Planejador.Plano resultado = Planejador.Gerar(config, biblioteca);
            if (restricoes != null)
            {
                if (resultado.Valido)
                    resultado.Observacao = (resultado.Observacao == null ? "" : resultado.Observacao + "\n") + restricoes;
                else
                    resultado.Erro += "\n" + restricoes;
            }
            return resultado;
        }

        private QuadroSalvo[] CarregarQuadros()
        {
            return AssetDatabase.IsValidFolder(Pasta)
                ? AssetDatabase.FindAssets("t:QuadroSalvo", new[] { Pasta })
                    .Select(guid => AssetDatabase.LoadAssetAtPath<QuadroSalvo>(AssetDatabase.GUIDToAssetPath(guid)))
                    .Where(registro => registro != null && registro.Cena != null && !QuadrosParaPng.EhSomentePng(registro))
                    .GroupBy(registro => AssetDatabase.GetAssetPath(registro.Cena))
                    .Where(grupo => !grupo.Key.StartsWith(CatalogoDeElementos.PastaReservada, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(grupo => grupo.Key, StringComparer.Ordinal)
                    .Select(grupo => grupo.FirstOrDefault(registro => registro == quadroDeAbertura) ?? grupo.First())
                    .ToArray()
                : Array.Empty<QuadroSalvo>();
        }

        private Torneio.Quadro[] PrepararExecucao(int valor)
        {
            var executaveis = new List<Planejador.Quadro>();
            Planejador.Plano plano = GerarPlano(valor, out Torneio.Quadro[] classic, executaveis: executaveis);
            if (!plano.Valido || plano.Config.Simulacao)
            {
                aviso = plano.Erro ?? "Uma simulação do catálogo não pode ser executada.";
                return null;
            }
            // Congela a cena e o elemento no mesmo plano. O Classic conserva o quadro manual.
            var sequencia = classic ?? new Torneio.Quadro[plano.Etapas.Count];
            for (int i = 0; i < sequencia.Length; i++)
            {
                Planejador.Etapa e = plano.Etapas[i];
                if ((e.Tipo == Planejador.Tipo.SpecialStage) != e.Quadro.Especial ||
                    (e.Quadro.Especial && (!preverSpecialStages || !e.Quadro.Aceita(e.Largada))))
                {
                    aviso = $"STAGE {e.Numero} — o elemento e a largada não conferem com o quadro planejado.";
                    return null;
                }
                Torneio.Quadro q = sequencia[i] ??= new Torneio.Quadro { nome = e.Quadro.Nome, caminho = e.Quadro.Caminho };
                q.numero = e.Numero;
                q.secondChance = e.Tipo == Planejador.Tipo.SecondChance;
                q.elemento = e.Quadro.Elemento;
                if (q.Especial)
                    q.elementosDaRoleta = executaveis.Where(x => x.Aceita(e.Largada))
                        .Select(x => x.Elemento).Distinct().ToArray();
                q.largada = e.Largada;
                q.vagas = e.Vagas;
                q.ativosApos = e.Ativos;
            }
            aviso = Torneio.ErroDoPlano(sequencia, quantidade, eliminacoes);
            if (aviso != null)
                return null;
            if (plano.Observacao != null && ComEventos)
                Debug.LogWarning(plano.Observacao);
            return sequencia;
        }

        private void Iniciar(bool escolherMusica)
        {
            aviso = null;
            string guidDoTema = null;
            string[] nomesDaRodada = null;
            if (tema != null)
            {
                if (!tema.Validar(quantidade, out aviso))
                    return;

                guidDoTema = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(tema));
                if (string.IsNullOrEmpty(guidDoTema))
                {
                    aviso = "Escolha um tema salvo no painel Project.";
                    return;
                }
            }
            else
            {
                var nomesInformados = nomes.Split('\n').Select(item => item.Trim()).Where(item => item.Length > 0).ToArray();
                if (nomesInformados.Length > quantidade)
                {
                    aviso = $"Informe até {quantidade} nomes.";
                    return;
                }

                bool inglesDaPaleta = paleta != null && paleta.Telas.ForcaIngles;
                string nomePadrao = inglesDaPaleta || apresentacao.UsaIngles() ? "Marble" : "Bolinha";
                nomesDaRodada = Enumerable.Range(0, quantidade)
                    .Select(i => i < nomesInformados.Length ? nomesInformados[i] : $"{nomePadrao} {i + 1:00}").ToArray();
            }

            int sementeDoTorneio = semente;
            if (!usarSementeManual)
            {
                do
                {
                    sementeDoTorneio = SorteioDaSessao.Next(1, int.MaxValue);
                } while (sementeDoTorneio == ultimaSementeSorteada);
            }

            // Inspecione a versão salva da cena que será carregada pelo torneio.
            if (preverSpecialStages && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            Torneio.Quadro[] quadros = PrepararExecucao(sementeDoTorneio);
            if (quadros == null || (!preverSpecialStages && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))
                return;

            string guidDaMusica = "";
            string[] faixasDaPasta = null;
            MusicasDoTorneio.Faixa[] creditos = null;
            if (escolherMusica)
            {
                try
                {
                    if (string.IsNullOrEmpty(pastaDasMusicas))
                    {
                        AudioClip musica = ImportadorDeAudio.EscolherMusica(out string origem);
                        if (musica == null)
                            return;
                        guidDaMusica = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(musica));
                        MusicasDoTorneio.Faixa faixa = MusicasDoTorneio.LerFaixa(origem);
                        if (faixa != null)
                        {
                            if (CatalogoNcs.Situacao(faixa.linkNcs)?.suspensa == true)
                                throw new IOException("A faixa está fora da fila após a verificação da NCS. Confira Músicas e créditos.");
                            creditos = new[] { faixa };
                        }
                    }
                    else
                    {
                        MusicasDoTorneio.Faixa[] cadastradas = MusicasDoTorneio.LerPasta(pastaDasMusicas, out int semCreditos);
                        if (cadastradas.Length == 0)
                            throw new IOException("Coloque um TXT preenchido com o mesmo nome ao lado de cada música.");
                        creditos = cadastradas.Where(faixa => CatalogoNcs.Situacao(faixa.linkNcs)?.suspensa != true).ToArray();
                        if (creditos.Length == 0)
                            throw new IOException("As faixas estão fora da fila. Confira o status em Músicas e créditos.");
                        if (semCreditos > 0)
                            Debug.LogWarning($"{semCreditos} arquivo(s) de áudio ficaram fora da fila por falta do TXT de créditos.");
                        if (gravarAutomaticamente)
                            creditos = MusicasDoTorneio.OrdenarParaGravar(creditos);
                        else
                            Embaralhar(creditos, SorteioDaSessao);
                        faixasDaPasta = creditos.Select(faixa => faixa.caminho).ToArray();
                    }
                }
                catch (Exception erro)
                {
                    aviso = $"Não foi possível preparar a trilha. {erro.Message}";
                    return;
                }
            }

            var config = new Configuracao
            {
                quadros = quadros,
                guidDoTema = guidDoTema,
                guidDaPaleta = GuidDaPaleta,
                guidDoWallpaper = GuidDoWallpaper,
                guidDaMusica = guidDaMusica,
                faixasDaPasta = faixasDaPasta,
                creditosDasMusicas = creditos,
                nomeDoTema = tema != null ? tema.name : Application.productName,
                quantidade = quantidade,
                nomes = nomesDaRodada,
                eliminacoes = eliminacoes,
                semente = sementeDoTorneio,
                gravarAutomaticamente = gravarAutomaticamente,
                apresentacao = apresentacao
            };
            if (!usarSementeManual)
                ultimaSementeSorteada = sementeDoTorneio;
            SalvarPreferencias();
            if (preverSpecialStages)
            {
                string[] eventos = quadros.Where(q => q.Especial || q.secondChance)
                    .Select(q => $"STAGE {q.numero} · {(q.Especial ? q.elemento : "Second Chance")} · {q.nome} · " +
                        $"{q.largada} na largada · {q.vagas} vaga(s) · " +
                        (q.Especial ? $"{q.largada - q.vagas} eliminações" : $"{q.vagas} retorno(s)")).ToArray();
                string resumo = eventos.Length == 0 ? "Nenhum evento nesta faixa ou sorteio." : string.Join("\n", eventos);
                Debug.Log($"[Torneio] Semente {sementeDoTorneio} · {quadros.Length} etapas\n{resumo}");
            }
            else if (preverSecondChance)
            {
                string[] chances = quadros.Where(q => q.secondChance)
                    .Select(q => $"STAGE {q.numero} · {q.nome} · {q.largada} na largada · {q.vagas} vaga(s)").ToArray();
                string resumo = chances.Length == 0 ? "Nenhuma repescagem nesta faixa ou sorteio." : string.Join("\n", chances);
                Debug.Log($"[Second Chance] Semente {sementeDoTorneio} · {quadros.Length} etapas\n{resumo}");
            }
            SessionState.SetString(Chave, JsonUtility.ToJson(config));
            EditorApplication.isPlaying = true;
        }

        private static void Embaralhar<T>(T[] itens, System.Random sorteio)
        {
            for (int i = itens.Length - 1; i > 0; i--)
            {
                int outro = sorteio.Next(i + 1);
                (itens[i], itens[outro]) = (itens[outro], itens[i]);
            }
        }

        private Torneio.Quadro[] Planejar(QuadroSalvo[] registros, int sementeDoTorneio)
        {
            int rodadas = (quantidade + eliminacoes - 2) / eliminacoes;
            int rodadaEspecial = quadroEspecial != null ? Mathf.Clamp(etapaDoQuadroEspecial, 1, rodadas) - 1 : -1;
            int indiceEspecial = rodadaEspecial >= 0 ? registros.Length : -1;
            if (rodadaEspecial >= 0 && !quadroEspecial.Validar(quantidade - rodadaEspecial * eliminacoes, out aviso))
                return null;

            int indiceDaAbertura = -1;
            if (rodadaEspecial != 0 && (!string.IsNullOrEmpty(guidDoQuadroDeAbertura) || quadroDeAbertura != null))
            {
                indiceDaAbertura = Array.FindIndex(registros, registro => registro == quadroDeAbertura);
                if (indiceDaAbertura < 0)
                {
                    aviso = "Escolha um quadro de abertura cadastrado na biblioteca ou volte a sortear a abertura.";
                    return null;
                }
                if (!AceitaQuantidade(quadroDeAbertura, quantidade))
                {
                    aviso = $"O quadro de abertura {quadroDeAbertura.Nome} aceita de {quadroDeAbertura.Minimo} a " +
                        $"{quadroDeAbertura.Maximo} bolinhas. Ajuste a quantidade inicial ou escolha outro quadro.";
                    return null;
                }
            }

            string[] caminhos = registros.Select(registro => AssetDatabase.GetAssetPath(registro.Cena)).ToArray();
            int[] sorteaveis = Enumerable.Range(0, registros.Length)
                .Where(i => (permitirReuso || i != indiceDaAbertura) &&
                    (!usarSoPacote || caminhos[i].StartsWith(MontadorDePistas.PastaDoPacote + "/", StringComparison.Ordinal)))
                .ToArray();
            var candidatos = new List<int[]>();
            var sorteio = new System.Random(sementeDoTorneio);
            for (int restantes = quantidade; restantes > 1; restantes -= eliminacoes)
            {
                if (candidatos.Count == rodadaEspecial)
                {
                    candidatos.Add(new[] { indiceEspecial });
                    continue;
                }
                if (restantes == quantidade && indiceDaAbertura >= 0)
                {
                    candidatos.Add(new[] { indiceDaAbertura });
                    continue;
                }

                bool final = restantes - eliminacoes <= 1;
                int[] disponiveis = sorteaveis.Where(i => AceitaQuantidade(registros[i], restantes)).ToArray();
                int[] reservados = disponiveis.Where(i => EhQuadroFinal(registros[i])).ToArray();
                disponiveis = final && reservados.Length > 0
                    ? reservados
                    : disponiveis.Where(i => !EhQuadroFinal(registros[i])).ToArray();

                if (disponiveis.Length == 0)
                {
                    aviso = $"Falta um quadro compatível com {restantes} bolinhas.";
                    return null;
                }

                Embaralhar(disponiveis, sorteio);
                candidatos.Add(disponiveis);
            }

            int totalDeOpcoes = registros.Length + (rodadaEspecial >= 0 ? 1 : 0);
            var rodadasPorQuadro = Enumerable.Repeat(-1, totalDeOpcoes).ToArray();
            for (int rodada = 0; rodada < candidatos.Count; rodada++)
                AtribuirQuadro(rodada, candidatos, rodadasPorQuadro, new bool[totalDeOpcoes]);

            var escolhidos = Enumerable.Repeat(-1, candidatos.Count).ToArray();
            for (int quadro = 0; quadro < rodadasPorQuadro.Length; quadro++)
                if (rodadasPorQuadro[quadro] >= 0)
                    escolhidos[rodadasPorQuadro[quadro]] = quadro;

            for (int rodada = 0; rodada < escolhidos.Length; rodada++)
            {
                if (escolhidos[rodada] >= 0)
                    continue;
                if (!permitirReuso)
                {
                    int atribuidos = escolhidos.Count(i => i >= 0);
                    aviso = $"O sorteio conseguiu preencher {atribuidos} de {escolhidos.Length} rodadas com cenas distintas. " +
                        "Crie novos quadros na biblioteca ou marque Permitir repetir quadros.";
                    return null;
                }
                int anterior = rodada > 0 ? escolhidos[rodada - 1] : -1;
                int seguinte = rodada + 1 < escolhidos.Length ? escolhidos[rodada + 1] : -1;
                escolhidos[rodada] = candidatos[rodada].Where(i => i != anterior && i != seguinte)
                    .DefaultIfEmpty(candidatos[rodada][0]).First();
            }

            return escolhidos.Select(i => i == indiceEspecial ? quadroEspecial.Descrever() : new Torneio.Quadro
            {
                nome = registros[i].Nome,
                caminho = caminhos[i]
            }).ToArray();
        }

        private static bool AceitaQuantidade(QuadroSalvo quadro, int quantidade)
        {
            return quadro.Minimo <= quantidade && quantidade <= quadro.Maximo;
        }

        private static bool EhQuadroFinal(QuadroSalvo quadro)
        {
            return string.Equals(quadro.Categoria, "Final", StringComparison.OrdinalIgnoreCase);
        }

        private static bool AtribuirQuadro(int rodada, List<int[]> candidatos, int[] rodadasPorQuadro, bool[] visitados)
        {
            foreach (int quadro in candidatos[rodada])
            {
                if (visitados[quadro])
                    continue;
                visitados[quadro] = true;
                if (rodadasPorQuadro[quadro] == -1 ||
                    AtribuirQuadro(rodadasPorQuadro[quadro], candidatos, rodadasPorQuadro, visitados))
                {
                    rodadasPorQuadro[quadro] = rodada;
                    return true;
                }
            }
            return false;
        }

        private static void AoMudarModo(PlayModeStateChange estado)
        {
            if (estado == PlayModeStateChange.ExitingPlayMode || estado == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseString(Chave);
                if (estado == PlayModeStateChange.ExitingPlayMode)
                    GravacaoDoTorneio.Encerrar();
                return;
            }
            if (estado != PlayModeStateChange.EnteredPlayMode)
                return;

            string json = SessionState.GetString(Chave, "");
            if (string.IsNullOrEmpty(json))
            {
                AplicarApresentacaoAoTeste();
                return;
            }
            SessionState.EraseString(Chave);

            Configuracao config = JsonUtility.FromJson<Configuracao>(json);
            string erro = config == null ? "Configuração do torneio ausente." :
                Torneio.ErroDoPlano(config.quadros, config.quantidade, config.eliminacoes);
            if (erro != null)
            {
                Debug.LogError(erro);
                EditorApplication.isPlaying = false;
                return;
            }
            TemaDeBolinhas temaDoTorneio = null;
            if (!string.IsNullOrEmpty(config.guidDoTema))
            {
                temaDoTorneio = CarregarPorGuid<TemaDeBolinhas>(config.guidDoTema);
                if (temaDoTorneio == null)
                {
                    Debug.LogError("O tema do torneio saiu do projeto. Selecione um tema no painel Project e inicie novamente.");
                    EditorApplication.isPlaying = false;
                    return;
                }
            }

            config.apresentacao ??= new Torneio.Apresentacao();
            config.apresentacao.wallpaper = CarregarPorGuid<Texture2D>(config.guidDoWallpaper);
            config.apresentacao.musica = CarregarPorGuid<AudioClip>(config.guidDaMusica);
            config.apresentacao.faixasDaPasta = config.faixasDaPasta;
            config.apresentacao.paleta = CarregarPorGuid<PaletaDeCores>(config.guidDaPaleta);
            if (config.gravarAutomaticamente)
            {
                MusicasDoTorneio.Gravacao registro = config.creditosDasMusicas is { Length: > 0 }
                    ? new MusicasDoTorneio.Gravacao(config.nomeDoTema, config.creditosDasMusicas) : null;
                config.apresentacao.iniciarGravacao = () => GravacaoDoTorneio.Iniciar(config.apresentacao.TemMusica, registro);
                config.apresentacao.encerrarGravacao = GravacaoDoTorneio.EncerrarAoFimDoTorneio;
                if (registro != null)
                    config.apresentacao.aoTocarMusica = caminho =>
                        GravacaoDoTorneio.RegistrarFaixa(caminho ?? config.creditosDasMusicas[0].caminho);
            }

            var objeto = new GameObject("Torneio");
            Torneio torneio = objeto.AddComponent<Torneio>();
            Func<string, AsyncOperation> abrir = caminho => EditorSceneManager.LoadSceneAsyncInPlayMode(caminho,
                new LoadSceneParameters(LoadSceneMode.Single));
            if (temaDoTorneio != null)
                torneio.Iniciar(config.quadros, temaDoTorneio, config.quantidade, config.eliminacoes,
                    config.semente, abrir, config.apresentacao);
            else
                torneio.Iniciar(config.quadros, config.nomes, config.eliminacoes, config.semente,
                    abrir, config.apresentacao);
        }

        private static void AplicarApresentacaoAoTeste()
        {
            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || !cena.isLoaded)
                return;
            TesteDaPista teste = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<TesteDaPista>())
                .FirstOrDefault(candidata => candidata.Configurada);
            if (teste == null)
                return;

            PreferenciasDoTorneio preferencias = PreferenciasDoTorneio.instance;
            Torneio.Apresentacao visualSalvo = preferencias.apresentacao;
            var apresentacao = new Torneio.Apresentacao
            {
                paleta = JanelaPaletas.PaletaSelecionada,
                wallpaper = CarregarPorGuid<Texture2D>(preferencias.guidDoWallpaper),
                opacidadeDoWallpaper = preferencias.wallpaperConfigurado && visualSalvo != null
                    ? visualSalvo.opacidadeDoWallpaper : Torneio.Apresentacao.OpacidadePadraoDoWallpaper,
                mostrarMolduraDaPista = visualSalvo?.mostrarMolduraDaPista ?? false,
                corDoContorno = visualSalvo?.corDoContorno ?? Color.white
            };
            teste.UsarApresentacaoNoTeste(apresentacao);
        }
    }
}
