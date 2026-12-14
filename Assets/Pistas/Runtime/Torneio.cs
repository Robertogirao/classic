using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    public sealed class ParticipanteDoTorneio
    {
        public int Numero { get; }
        public string Nome { get; }
        public Color Cor { get; }
        public Sprite Foto { get; }
        public AudioClip Audio { get; }

        public ParticipanteDoTorneio(int numero, string nome)
            : this(numero, nome, null)
        {
        }

        internal ParticipanteDoTorneio(int numero, string nome, Sprite foto, AudioClip audio = null)
        {
            Numero = numero;
            Nome = nome;
            Cor = Color.HSVToRGB(Mathf.Repeat((numero - 1) * 0.618034f, 1f), 0.53f, 0.99f);
            Foto = foto;
            Audio = audio;
        }
    }

    public sealed partial class Torneio : MonoBehaviour
    {
        private const int EliminadasPorPagina = 12;
        internal const float AlturaDaFaixaDoRanking = 0.16f;
        private const int CapacidadeDaEsteira = 11;
        private const int LimiteDosNumerosMaiores = 48;
        private const float TempoPadraoDoZoom = 0.85f;
        private const float TempoPadraoDoZoomEmGrupo = 1f;
        private const float TempoPadraoDaEntradaEmGrupo = 0.65f;
        private const float RespiroParaLerUltimoNome = 0.60f;
        private const float DuracaoDaEntradaNoRanking = 0.45f;
        private const float DuracaoDosConfetes = 3.4f;
        private const float TempoGravadoDepoisDaVitoria = 20f;
        private const float RespiroAntesDoAudio = 0.3f;
        private const float RespiroDepoisDoAudio = 0.4f;
        private const float EsperaAntesDoGrupo = 0.7f;
        private const float LarguraDoNomeComChamada = 134f;
        private const float ProporcaoDoRetrato = 0.86f;
        private const float AlturaDaColocacaoNoRanking = 12f;
        private const float LarguraDaColocacaoNoRanking = 34f;
        private const float TamanhoMaximoDoIconeNaEsteira = 70f;
        private const float EspacoNaEsteira = 8f;
        private static Color DouradoDoPrimeiroLugar
        {
            get
            {
                if (ZappyVisual.UsaInterfaceComMoldura)
                    return ZappyVisual.Yellow;
                return ZappyVisual.UsaCourtsideLive ? InterfaceCourtsideLive.Ciano : new Color32(255, 206, 80, 255);
            }
        }
        private static Color FundoDoPrimeiroLugar => ZappyVisual.UsaCourtsideLive
            ? ZappyVisual.Background : new Color32(82, 56, 21, 255);

        [Serializable]
        public sealed class Quadro
        {
            public string nome;
            public string caminho;
            public EnchimentoDaPista agua;
            public int numero;
            public bool secondChance;
            public string elemento;
            public string[] elementosDaRoleta;
            public bool Especial => !string.IsNullOrEmpty(elemento);
            public int largada;
            public int vagas;
            public int ativosApos;

            internal Quadro Copiar()
            {
                var copia = (Quadro)MemberwiseClone();
                copia.elementosDaRoleta = (string[])elementosDaRoleta?.Clone();
                return copia;
            }
        }

        public enum EstiloDaEntrada
        {
            [InspectorName("Em sequência")] Sequencia,
            [InspectorName("Por fileira")] PorFileira,
            [InspectorName("Por coluna")] PorColuna,
            [InspectorName("Do centro para fora")] CentroParaFora,
            [InspectorName("Das bordas para dentro")] BordasParaDentro,
            [InspectorName("Onda diagonal")] OndaDiagonal,
            [InspectorName("Aleatória")] Aleatoria
        }

        public enum Idioma { DoTema, Portugues, Ingles }

        public enum EstiloDaCoroa
        {
            Atual,
            [InspectorName("Ouro Real")] OuroReal,
            Prata,
            Neon,
            Louros,
            Rubi,
            [InspectorName("Art Déco")] ArtDeco,
            [InspectorName("Aleatória")] Aleatoria
        }

        [Serializable]
        public sealed class Apresentacao
        {
            public const float OpacidadePadraoDoWallpaper = 0.5f;
            public const float TempoPadraoDaAbertura = 2.5f;

            public Idioma idioma = Idioma.DoTema;
            public OpcoesDeEventos eventos = new OpcoesDeEventos();
            [NonSerialized] public Action<string> aoEfeitoDeEvento;
            public EstiloDaCoroa coroa;
            public Color corDoContorno = Color.white;
            public bool mostrarMolduraDaPista;
            [NonSerialized] public Texture2D wallpaper;
            [NonSerialized] public AudioClip musica;
            [NonSerialized] public string[] faixasDaPasta;
            [NonSerialized] public PaletaDeCores paleta;
            // O Editor retorna uma mensagem se a gravação não puder começar.
            [NonSerialized] public Func<string> iniciarGravacao;
            [NonSerialized] public Action encerrarGravacao;
            [NonSerialized] public Action<string> aoTocarMusica;
            [Range(0f, 1f)] public float opacidadeDoWallpaper = OpacidadePadraoDoWallpaper;
            [Range(0f, 1f)] public float volumeDaMusica = 1f;
            public float segundosDaAbertura = TempoPadraoDaAbertura;
            public float segundosDaEntradaDasBolinhas;
            public EstiloDaEntrada estiloDaEntradaDasBolinhas;
            public float segundosDeEsperaNaLargada;
            [Range(50, 100)] public int velocidadeDaCorrida = 100;
            // Preferências anteriores podem chegar sem o novo campo.
            public int VelocidadeDaCorrida => velocidadeDaCorrida <= 0 ? 100 : Mathf.Clamp(velocidadeDaCorrida, 50, 100);
            public EstiloDaVitoria animacaoDaCampea;
            public bool finalAleatorio;
            public float segundosDoZoomDaEliminacao = TempoPadraoDoZoom;
            public bool animarEliminacoes;
            public float segundosDaEliminacaoIndividual = 1.6f;
            public float segundosPorPaginaDeEliminadas = 2.2f;
            public bool desativarAudioDasEliminadas;
            public bool descolorirEliminadas;
            [SerializeField] private bool ritmoDoGrupoConfigurado;
            [SerializeField] private float segundosPorZoomEmGrupo;
            [SerializeField] private float segundosPorEntradaEmGrupo;

            public float SegundosPorZoomEmGrupo => ritmoDoGrupoConfigurado ? segundosPorZoomEmGrupo
                : segundosDoZoomDaEliminacao > 0f && !float.IsInfinity(segundosDoZoomDaEliminacao) ? TempoPadraoDoZoomEmGrupo : 0f;

            public float SegundosPorEntradaEmGrupo => ritmoDoGrupoConfigurado
                ? segundosPorEntradaEmGrupo : TempoPadraoDaEntradaEmGrupo;

            public void ConfigurarRitmoDoGrupo(float zoom, float entrada)
            {
                segundosPorZoomEmGrupo = TempoNaoNegativo(zoom);
                segundosPorEntradaEmGrupo = TempoNaoNegativo(entrada);
                ritmoDoGrupoConfigurado = true;
            }

            public Color CorDoContorno => new Color(corDoContorno.r, corDoContorno.g, corDoContorno.b, 1f);
            public bool TemMusica => musica != null || UsaPastaDeMusicas;
            internal bool UsaPastaDeMusicas => faixasDaPasta is { Length: > 0 };

            internal void PrepararCameraDaPista(Camera camera, Scene cena)
            {
                if (camera == null)
                    return;

                camera.rect = new Rect(0f, AlturaDaFaixaDoRanking, 1f, 1f - AlturaDaFaixaDoRanking);
                if (!mostrarMolduraDaPista)
                    EnquadramentoDaPista.PrepararParaGravacao(camera, cena);
                if (camera.TryGetComponent(out EnquadramentoDaPista enquadramento) && enquadramento.isActiveAndEnabled)
                    enquadramento.Ajustar();
                var (imagem, opacidade) = WallpaperDaPista();
                WallpaperDoTorneio.Aplicar(camera, cena, imagem, opacidade);
            }

            internal (Texture2D imagem, float opacidade) WallpaperDaPista()
            {
                PaletaDeCores.CoresDaPista cores = paleta != null ? paleta.Pista : null;
                return cores != null && cores.wallpaper != null
                    ? (cores.wallpaper, cores.opacidadeDoWallpaper)
                    : (wallpaper, opacidadeDoWallpaper);
            }

            public bool UsaIngles(TemaDeBolinhas tema = null) => idioma switch
            {
                Idioma.Ingles => true,
                Idioma.Portugues => false,
                _ => tema != null && tema.TextosEmIngles
            };
        }

        private sealed class Colocacao
        {
            public ParticipanteDoTorneio participante;
            public int lugar;
        }

        private readonly struct GradeDeIcones
        {
            private readonly int total;
            private readonly int colunas;
            private readonly float ladoDaCelula;
            private readonly float espaco;
            private readonly float centroX;
            private readonly float topo;

            public GradeDeIcones(Rect area, int total, float espaco, float limiteDoIcone)
            {
                this.total = total;
                this.espaco = espaco;
                colunas = 1;
                float tamanho = 0f;
                for (int candidatas = total; candidatas >= 1; candidatas--)
                {
                    float larguraDisponivel = (area.width - (candidatas - 1) * espaco) / candidatas;
                    int linhas = (total + candidatas - 1) / candidatas;
                    float alturaDisponivel = (area.height - (linhas - 1) * espaco) / linhas;
                    float icone = Mathf.Min(limiteDoIcone, Mathf.Min(larguraDisponivel, alturaDisponivel));
                    if (icone <= tamanho)
                        continue;

                    tamanho = icone;
                    colunas = candidatas;
                }

                ladoDaCelula = tamanho;
                centroX = area.center.x;
                int totalDeLinhas = (total + colunas - 1) / colunas;
                topo = area.center.y - (totalDeLinhas * ladoDaCelula + (totalDeLinhas - 1) * espaco) * 0.5f;
            }

            public float[] CalcularFasesDaEntrada(EstiloDaEntrada estilo, Vector2 centroDaGrade, out float maiorIntervalo)
            {
                var fases = new float[total];
                int fileiras = (total + colunas - 1) / colunas;
                float passo = ladoDaCelula + espaco;
                const float fracaoDentroDoGrupo = 0.88f;
                float menor = float.PositiveInfinity;
                float maior = float.NegativeInfinity;
                for (int i = 0; i < total; i++)
                {
                    Vector2 centro = Celula(i).center;
                    Vector2 deslocamento = centro - centroDaGrade;
                    int fileira = i / colunas;
                    int naFileira = Mathf.Min(colunas, total - fileira * colunas);
                    float fase = estilo switch
                    {
                        EstiloDaEntrada.PorFileira => fileira + fracaoDentroDoGrupo * (i % colunas) / Mathf.Max(1, naFileira - 1),
                        EstiloDaEntrada.PorColuna => deslocamento.x / passo + fracaoDentroDoGrupo * fileira / Mathf.Max(1, fileiras - 1),
                        EstiloDaEntrada.CentroParaFora => deslocamento.sqrMagnitude,
                        EstiloDaEntrada.BordasParaDentro => -deslocamento.sqrMagnitude,
                        EstiloDaEntrada.OndaDiagonal => deslocamento.x + deslocamento.y,
                        _ => i
                    };
                    fases[i] = fase;
                    menor = Mathf.Min(menor, fase);
                    maior = Mathf.Max(maior, fase);
                }

                float amplitude = maior - menor;
                float escala = amplitude > 0f ? 1f / amplitude : 0f;
                for (int i = 0; i < total; i++)
                    fases[i] = (fases[i] - menor) * escala;
                maiorIntervalo = 0f;
                var fasesOrdenadas = (float[])fases.Clone();
                Array.Sort(fasesOrdenadas);
                for (int i = 1; i < fasesOrdenadas.Length; i++)
                    maiorIntervalo = Mathf.Max(maiorIntervalo, fasesOrdenadas[i] - fasesOrdenadas[i - 1]);
                return fases;
            }

            public Rect Celula(int indice)
            {
                int linha = indice / colunas;
                int colunasDaLinha = Mathf.Min(colunas, total - linha * colunas);
                float larguraDaLinha = colunasDaLinha * ladoDaCelula + (colunasDaLinha - 1) * espaco;
                float x = centroX - larguraDaLinha * 0.5f + indice % colunas * (ladoDaCelula + espaco);
                float y = topo + linha * (ladoDaCelula + espaco);
                return new Rect(x, y, ladoDaCelula, ladoDaCelula);
            }
        }

        private readonly struct EsteiraDoRanking
        {
            public readonly Rect Area;
            public readonly Rect PrimeiroLugar;
            private readonly float larguraDaCelula;
            private readonly float passo;

            public EsteiraDoRanking(Rect faixa)
            {
                const float margem = 10f;
                float larguraPorPosicao = (faixa.width - 2f * margem - CapacidadeDaEsteira * EspacoNaEsteira) /
                    (CapacidadeDaEsteira + 1);
                float tamanho = Mathf.Min(larguraPorPosicao,
                    Mathf.Clamp(faixa.height - 4f - AlturaDaColocacaoNoRanking, 0f, TamanhoMaximoDoIconeNaEsteira));
                float altura = tamanho + AlturaDaColocacaoNoRanking;
                float topo = faixa.center.y - altura * 0.5f;
                larguraDaCelula = Mathf.Min(larguraPorPosicao, Mathf.Max(tamanho, LarguraDaColocacaoNoRanking));
                passo = larguraDaCelula + EspacoNaEsteira;
                PrimeiroLugar = new Rect(faixa.x + margem, topo, larguraDaCelula, altura);

                float direita = faixa.xMax - margem;
                float largura = CapacidadeDaEsteira * passo - EspacoNaEsteira;
                Area = new Rect(direita - largura, topo, largura, altura);
            }

            public Rect Celula(float distanciaDaDireita) => new Rect(
                Area.width - larguraDaCelula - distanciaDaDireita * passo, 0f, larguraDaCelula, Area.height);
        }

        private struct Confete
        {
            public float coluna;
            public float atraso;
            public float velocidade;
            public float fase;
            public float tamanho;
            public Color cor;
        }

        public static bool EmExecucao { get; private set; }

        private readonly List<Colocacao> ranking = new List<Colocacao>();
        private SaidaDoRanking saidaDoRanking;

        // A lista oficial é renumerada na chegada. Para a animação, conserve só a janela
        // anterior da esteira e as posições antigas de quem ganhou o direito de voltar.
        private sealed class SaidaDoRanking
        {
            internal readonly Colocacao[] antes;
            internal readonly int[] indice, lugar;
            internal readonly List<ParticipanteDoTorneio> emOrdem = new List<ParticipanteDoTorneio>();
            internal readonly Rect[] origens;

            internal SaidaDoRanking(List<Colocacao> eliminadas, List<ParticipanteDoTorneio> voltaram)
            {
                int n = Math.Min(CapacidadeDaEsteira, eliminadas.Count);
                int primeira = eliminadas.Count - n;
                antes = new Colocacao[n];
                lugar = new int[n];
                indice = new int[n];
                var escolhidas = new HashSet<ParticipanteDoTorneio>(voltaram);
                var casas = new Colocacao[n];
                for (int d = 0; d < n; d++)
                {
                    var anterior = eliminadas[primeira + d];
                    antes[d] = new Colocacao { participante = anterior.participante, lugar = anterior.lugar };
                    if (escolhidas.Contains(anterior.participante)) casas[d] = anterior;
                }
                // Quem já deslizou para fora reaparece pela direita em casas distintas.
                // Nenhum ícone visível de quem também voltou é deslocado.
                int livre = 0;
                for (int i = primeira - 1; i >= 0; i--)
                {
                    if (!escolhidas.Contains(eliminadas[i].participante)) continue;
                    while (livre < n && casas[livre] != null) livre++;
                    if (livre == n) break;
                    casas[livre++] = eliminadas[i];
                }
                // Ordem espacial só para o desenho, evitando trajetórias cruzadas.
                for (int d = n - 1; d >= 0; d--)
                {
                    indice[d] = -1;
                    if (casas[d] == null) continue;
                    indice[d] = emOrdem.Count;
                    lugar[d] = casas[d].lugar;
                    emOrdem.Add(casas[d].participante);
                }
                origens = new Rect[emOrdem.Count];
            }
        }
        private readonly Dictionary<Texture2D, Sprite> fotosDoTema = new Dictionary<Texture2D, Sprite>();
        private Texture2D contornoDosIcones;
        private Texture2D bolinhaDaAbertura;
        private Texture2D coroaEscolhida;
        private Texture2D coroaDoPrimeiroLugar;
        private RetratosDasEliminadas retratosDasEliminadas;
        private Apresentacao apresentacao;
        private PaletaNaPista paletaNaPista;
        private AudioDoTorneio audioDoTorneio;
        private ParticipanteDoTorneio participanteEmAudio;
        private TesteDaPista pista;
        private float? escalaAntesDaCorrida;
        private float escalaDaCorrida;
        private AguaDoQuadro aguaDaEtapa;
        private List<ParticipanteDoTorneio> participantes;
        private Quadro quadro;
        private int etapa;
        private int totalEtapas;
        private bool numerosCompactos;
        private Colocacao destaque;
        private float? inicioDaEntradaNoRanking;
        private int entradasNaEsteira;
        private Colocacao[] grupoEmDestaque;
        private int inicioDoGrupo;
        private float inicioDaEntradaDoGrupo;
        private float duracaoDeCadaEntradaDoGrupo;
        private string mensagem;
        private Texture2D anelDoZoomDaEliminacao;
        private Texture2D sombraDoZoomDaEliminacao;
        private FocoDoZoomDaEliminacao? focoDoZoomDaEliminacao;
        private float? inicioDoRetratoDaEliminada;
        private bool abertura;
        private float? inicioDaEntradaDaAbertura;
        private float escalaDaCapturaDaAbertura;
        private EstiloDaEntrada entradaEscolhida;
        private Rect areaDasFasesDaEntrada;
        private float[] fasesDaEntrada;
        private float maiorIntervaloEntreFases;
        private bool mostrarQuadro;
        private bool terminou;
        private float inicioDaVitoria;
        private AnimacaoDaVitoria animacaoDaVitoria;
        private GUIStyle numeroDaCampea;
        private Confete[] confetesDaVitoria;
        private bool textosEmIngles;
        private GUIStyle titulo;
        private GUIStyle texto;
        private GUIStyle textoDeAviso;
        private GUIStyle numero;
        private GUIStyle numeroGrande;
        private GUIStyle pequeno;
        private GUIStyle nomeEmDestaque;
        private GUIStyle nomePequeno;
        private GUIStyle nomeNoGrupo;
        private GUIStyle colocacaoNoGrupo;
        private GUIStyle etapaNoCanto;
        private ApresentadorDeEventos eventos;
        private GUIStyle classificadasNoCanto;
        private GUIStyle rotuloDaVitoria;
        private GUIStyle colocacaoDaVencedora;
        private GUIStyle marcaDaAbertura;
        private GUIStyle sloganDaAbertura;

        private void Awake()
        {
            EmExecucao = true;
            DontDestroyOnLoad(gameObject);
        }

        private void LateUpdate() => eventos?.AtualizarDark();

        private void AplicarVelocidadeDaCorrida()
        {
            if (!isActiveAndEnabled || escalaAntesDaCorrida.HasValue || Time.timeScale <= 0f)
                return;

            // Só muda o ritmo. O passo da física e os FPS de captura continuam os do projeto.
            escalaAntesDaCorrida = Time.timeScale;
            escalaDaCorrida = escalaAntesDaCorrida.Value * (apresentacao.VelocidadeDaCorrida / 100f);
            Time.timeScale = escalaDaCorrida;
        }

        private void RestaurarVelocidadeDaCorrida()
        {
            if (pista != null)
                pista.LargadaLiberada -= AplicarVelocidadeDaCorrida;
            // Respeitar uma pausa ou mudança de escala feita por outro sistema.
            if (escalaAntesDaCorrida.HasValue && Time.timeScale == escalaDaCorrida)
                Time.timeScale = escalaAntesDaCorrida.Value;
            escalaAntesDaCorrida = null;
        }

        private void OnDisable()
        {
            saidaDoRanking = null;
            RestaurarVelocidadeDaCorrida();
            eventos?.Dispose();
            eventos = null;
        }

        private void OnDestroy()
        {
            saidaDoRanking = null;
            RestaurarVelocidadeDaCorrida();
            eventos?.Dispose();
            eventos = null;
            if (anelDoZoomDaEliminacao != null)
                Destroy(anelDoZoomDaEliminacao);
            if (sombraDoZoomDaEliminacao != null)
                Destroy(sombraDoZoomDaEliminacao);
            EmExecucao = false;
            ranking.Clear();
            participantes?.Clear();
            quadro = null;
            pista = null;
            destaque = null;
            grupoEmDestaque = null;
            audioDoTorneio?.Encerrar();
            paletaNaPista?.Descartar();
            retratosDasEliminadas?.Dispose();
            ZappyVisual.DefinirPaleta(null);
            foreach (Sprite foto in fotosDoTema.Values)
                Destroy(foto);
            if (contornoDosIcones != null)
                Destroy(contornoDosIcones);
            if (bolinhaDaAbertura != null)
                Destroy(bolinhaDaAbertura);
            if (coroaDoPrimeiroLugar != null)
                Destroy(coroaDoPrimeiroLugar);
        }

        public void Iniciar(Quadro[] quadros, string[] nomes, int eliminacoes, int semente,
            Func<string, AsyncOperation> abrir, Apresentacao opcoes = null)
        {
            textosEmIngles = InglesDaPaleta(opcoes) || (opcoes?.UsaIngles() ?? false);
            var inscritas = nomes.Select((nome, i) => new ParticipanteDoTorneio(i + 1, nome)).ToList();
            Iniciar(quadros, inscritas, eliminacoes, semente, abrir, opcoes);
        }

        public void Iniciar(Quadro[] quadros, TemaDeBolinhas tema, int quantidade, int eliminacoes, int semente,
            Func<string, AsyncOperation> abrir, Apresentacao opcoes = null)
        {
            textosEmIngles = InglesDaPaleta(opcoes) || (opcoes?.UsaIngles(tema) ?? tema.TextosEmIngles);
            if (!tema.Validar(quantidade, textosEmIngles, out mensagem))
            {
                quadro = quadros.FirstOrDefault();
                return;
            }

            contornoDosIcones = CriarTexturaCircular("Contorno dos ícones", 0.404f);
            var inscritas = new List<ParticipanteDoTorneio>(quantidade);
            for (int i = 0; i < quantidade; i++)
            {
                TemaDeBolinhas.Entrada bolinha = tema.Bolinhas[i];
                string nome = bolinha.Nome;
                if (string.IsNullOrEmpty(nome))
                    nome = textosEmIngles ? $"Marble {i + 1:00}" : $"Bolinha {i + 1:00}";
                inscritas.Add(new ParticipanteDoTorneio(i + 1, nome, ObterSpriteDaFoto(bolinha.Foto), bolinha.Audio));
            }
            Iniciar(quadros, inscritas, eliminacoes, semente, abrir, opcoes);
        }

        private void Iniciar(Quadro[] quadros, List<ParticipanteDoTorneio> inscritas, int eliminacoes, int semente,
            Func<string, AsyncOperation> abrir, Apresentacao opcoes)
        {
            apresentacao = opcoes ?? new Apresentacao();
            quadros = CopiarSequencia(quadros, inscritas.Count, eliminacoes);
            mensagem = ErroDoPlano(quadros, inscritas.Count, eliminacoes);
            if (mensagem != null)
            {
                quadro = quadros.FirstOrDefault() ?? new Quadro();
                Debug.LogError(mensagem);
                return;
            }
            coroaEscolhida = CarregarCoroa(apresentacao.coroa);
            ZappyVisual.DefinirPaleta(apresentacao.paleta);
            if (apresentacao.paleta != null)
                paletaNaPista = new PaletaNaPista(apresentacao.paleta.Pista);
            participantes = inscritas;
            totalEtapas = quadros.Length;
            numerosCompactos = participantes.Count > LimiteDosNumerosMaiores;
            if (apresentacao.TemMusica || participantes.Any(participante => participante.Audio != null))
                audioDoTorneio = new AudioDoTorneio(gameObject, apresentacao);
            StartCoroutine(Disputar(quadros, eliminacoes, semente, abrir));
        }

        private static bool InglesDaPaleta(Apresentacao opcoes) =>
            opcoes?.paleta != null && opcoes.paleta.Telas.ForcaIngles;

        private Sprite ObterSpriteDaFoto(Texture2D textura)
        {
            if (fotosDoTema.TryGetValue(textura, out Sprite foto))
                return foto;

            foto = Sprite.Create(textura, new Rect(0, 0, textura.width, textura.height), new Vector2(0.5f, 0.5f),
                Mathf.Max(textura.width, textura.height), 0, SpriteMeshType.FullRect);
            foto.hideFlags = HideFlags.DontUnloadUnusedAsset;
            fotosDoTema.Add(textura, foto);
            return foto;
        }

        internal static Texture2D CriarTexturaCircular(string nome, float raioInterno)
        {
            const int tamanho = 128;
            const float raioExterno = 0.495f;
            var luzSuperior = new Vector3(-0.30f, 0.47f, 0.83f).normalized;
            var pixels = new Color32[tamanho * tamanho];
            for (int y = 0; y < tamanho; y++)
            {
                for (int x = 0; x < tamanho; x++)
                {
                    var ponto = new Vector2((x + 0.5f) / tamanho - 0.5f, (y + 0.5f) / tamanho - 0.5f);
                    float raio = ponto.magnitude;
                    float exterior = Mathf.Clamp01((raioExterno - raio) * tamanho);
                    float interior = raioInterno > 0f ? Mathf.Clamp01((raio - raioInterno) * tamanho) : 1f;
                    Vector2 plano = ponto / raioExterno;
                    var normal = new Vector3(plano.x, plano.y, Mathf.Sqrt(Mathf.Max(0f, 1f - plano.sqrMagnitude)));
                    float difusa = Mathf.Clamp01(Vector3.Dot(normal, luzSuperior));
                    float tom = raioInterno > 0f ? Mathf.Lerp(0.80f, 1f, difusa) : Mathf.Lerp(0.52f, 1f, difusa);
                    pixels[y * tamanho + x] = new Color(tom, tom, tom, exterior * interior);
                }
            }

            return CriarTextura(nome, tamanho, tamanho, pixels);
        }

        private static Texture2D CarregarCoroa(EstiloDaCoroa estilo)
        {
            if (estilo == EstiloDaCoroa.Aleatoria)
                estilo = (EstiloDaCoroa)new System.Random().Next((int)EstiloDaCoroa.OuroReal, (int)EstiloDaCoroa.ArtDeco + 1);

            return estilo == EstiloDaCoroa.Atual ? null : Resources.Load<Texture2D>($"Zappy/Coroas/{estilo}");
        }

        private static Texture2D CriarTexturaDaCoroa()
        {
            string[] desenho =
            {
                ".......###.......",
                "#......###......#",
                "##....#####....##",
                "###...#####...###",
                ".###############.",
                "..#############..",
                "..#############..",
                "...###########...",
                ".................",
                "...###########..."
            };
            int largura = desenho[0].Length;
            int altura = desenho.Length;
            var pixels = new Color32[largura * altura];
            for (int y = 0; y < altura; y++)
                for (int x = 0; x < largura; x++)
                    if (desenho[y][x] == '#')
                        pixels[(altura - 1 - y) * largura + x] = Color.white;
            return CriarTextura("Coroa do primeiro lugar", largura, altura, pixels);
        }

        private static Texture2D CriarTextura(string nome, int largura, int altura, Color32[] pixels)
        {
            var textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false)
            {
                name = nome,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset
            };
            textura.SetPixels32(pixels);
            textura.Apply(false, true);
            return textura;
        }

        private IEnumerator Disputar(Quadro[] quadros, int eliminacoes, int semente,
            Func<string, AsyncOperation> abrir)
        {
            using var apresentador = quadros.Any(q => q.secondChance || q.Especial)
                ? new ApresentadorDeEventos(quadros, apresentacao, semente) : null;
            eventos = apresentador;
            var sorteioDeLargada = new System.Random(semente);
            int totalOriginal = participantes.Count;
            float tempoDaAbertura = apresentacao.segundosDaAbertura;
            bool mostrarAbertura = tempoDaAbertura > 0f && !float.IsInfinity(tempoDaAbertura);
            abertura = mostrarAbertura;
            inicioDaEntradaDaAbertura = null;
            fasesDaEntrada = null;
            entradaEscolhida = apresentacao.estiloDaEntradaDasBolinhas == EstiloDaEntrada.Aleatoria
                ? (EstiloDaEntrada)RandomNumberGenerator.GetInt32((int)EstiloDaEntrada.Aleatoria)
                : apresentacao.estiloDaEntradaDasBolinhas;
            float espera = apresentacao.segundosDeEsperaNaLargada;
            bool aguardarLargada = espera > 0f && !float.IsInfinity(espera);
            for (int i = 0; i < quadros.Length; i++)
            {
                mostrarQuadro = false;
                pista = null;
                aguaDaEtapa = null;
                quadro = quadros[i];
                etapa = quadro.numero;
                int ativosAntes = quadro.secondChance ? totalOriginal - quadro.largada : quadro.largada;
                if (!ElencoConfere(totalOriginal, ativosAntes))
                {
                    InformarDivergencia();
                    yield break;
                }
                bool aposRetorno = i > 0 && quadros[i - 1].secondChance;
#if UNITY_EDITOR
                if (aposRetorno) eventos?.Registrar(etapa, $"carregando {quadro.nome}");
#endif
                AsyncOperation carga = null;
                try
                {
                    carga = abrir(quadro.caminho);
                }
                catch (Exception erro)
                {
                    Debug.LogException(erro);
                }
                if (carga == null)
                {
                    mensagem = textosEmIngles
                        ? $"Could not load {quadro.nome}."
                        : $"Não foi possível abrir {quadro.nome}.";
                    yield break;
                }

                yield return carga;
                Scene cena = SceneManager.GetActiveScene();
                TesteDaPista[] candidatas = cena.GetRootGameObjects()
                    .SelectMany(raiz => raiz.GetComponentsInChildren<TesteDaPista>())
                    .Where(teste => teste.Configurada).Take(2).ToArray();
                if (cena.path != quadro.caminho || candidatas.Length != 1)
                {
                    mensagem = textosEmIngles
                        ? $"Check the Teste da pista object in {quadro.nome}."
                        : $"Confira o objeto Teste da pista no quadro {quadro.nome}.";
                    yield break;
                }

                pista = candidatas[0];
                Camera cameraDaPista = Camera.main;
                paletaNaPista?.Aplicar(cena, pista, cameraDaPista);
                SpriteRenderer renascimento = pista.VisualDoRenascimento;
                if (renascimento != null)
                    renascimento.color = ZappyVisual.CorDoRenascimento(apresentacao.CorDoContorno);

                if (abertura)
                {
                    yield return IniciarApresentacao(tempoDaAbertura);
                    if (mensagem != null)
                        yield break;
                    if (eventos != null && eventos.TemPrevia)
                    {
                        yield return eventos.ApresentarPrevia();
                        if (eventos == null) yield break;
                    }
                    // Fechar e preparar a primeira corrida na mesma passagem, sem um quadro vazio.
                    abertura = false;
                }

                List<ParticipanteDoTorneio> largada = PrepararLargada(sorteioDeLargada);
                bool iniciarSemAbertura = etapa == 1 && !mostrarAbertura;
                bool evento = quadro.secondChance || quadro.Especial;
                bool segurarLargada = evento || quadro.agua.Ativo || aguardarLargada || (iniciarSemAbertura &&
                    (apresentacao.iniciarGravacao != null || apresentacao.UsaPastaDeMusicas));
                // O plano já foi validado. No Special são 2 cortes. Na repescagem as demais já estão fora.
                int semVaga = quadro.secondChance || quadro.Especial ? quadro.largada - quadro.vagas : eliminacoes;
                // A largada pode ser imediata ou adiada, inclusive durante o enchimento WATER.
                if (apresentacao.VelocidadeDaCorrida < 100)
                    pista.LargadaLiberada += AplicarVelocidadeDaCorrida;
                try
                {
                    pista.IniciarRodada(largada, semVaga, unchecked(semente + i), segurarLargada,
                        () => apresentacao.PrepararCameraDaPista(cameraDaPista, cena), repescagem: quadro.secondChance);
                    if (pista.Vagas != quadro.vagas)
                    {
                        InformarDivergencia();
                        yield break;
                    }
                    eventos?.Preparar(quadro);
                    mostrarQuadro = true;
#if UNITY_EDITOR
                    if (aposRetorno) eventos?.Registrar(etapa, $"pista pronta · {largada.Count} na largada");
#endif
                    if (iniciarSemAbertura)
                    {
                        yield return IniciarApresentacao(0f);
                        if (mensagem != null)
                            yield break;
                    }

                    if (evento)
                    {
                        if (eventos == null) yield break;
                        yield return eventos.Apresentar(cena, cameraDaPista, pista);
                        if (eventos == null || !eventos.PodeLargar) yield break;
                    }

                    if (quadro.agua.Ativo && pista != null && pista.isActiveAndEnabled)
                    {
                        aguaDaEtapa = AguaDoQuadro.Criar(pista, cameraDaPista, quadro.agua);
                        if (aguaDaEtapa == null)
                        {
                            mensagem = textosEmIngles ? $"Could not set up the water in {quadro.nome}."
                                : $"Não foi possível preparar a água em {quadro.nome}.";
                            yield break;
                        }
                        yield return aguaDaEtapa.EncherAntesDaLargada(aguardarLargada ? espera : 0f);
                    }
                    else if (aguardarLargada)
                        yield return new WaitForSecondsRealtime(espera);
                    if (evento && (eventos == null || !eventos.PodeLargar)) yield break;
#if UNITY_EDITOR
                    if (quadro.secondChance)
                        eventos?.Registrar(etapa, $"largada da repescagem · {largada.Count} bolinhas · {quadro.vagas} vaga(s)", true);
#endif
                    if (segurarLargada && pista != null && pista.isActiveAndEnabled)
                        pista.SoltarLargada();
                    while (pista != null && pista.isActiveAndEnabled && !pista.RodadaConcluida)
                        yield return null;
                }
                finally
                {
                    RestaurarVelocidadeDaCorrida();
                }

                if (pista == null || !pista.RodadaConcluida)
                {
                    mensagem = textosEmIngles
                        ? $"{quadro.nome} was interrupted. Check the track before trying again."
                        : $"A rodada em {quadro.nome} foi interrompida. Confira a pista antes de repetir.";
                    yield break;
                }

                List<ParticipanteDoTorneio> avancaram = pista.Classificados.ToList();
                if (!ChegadasConferem(quadro, largada, avancaram))
                {
                    InformarDivergencia();
                    yield break;
                }
                if (quadro.secondChance)
                {
                    // O FixedUpdate da chegada ainda tem objetos agendados para Destroy.
                    // Termine esse frame antes de atualizar a esteira e apresentar as fotos.
#if UNITY_EDITOR
                    eventos?.Registrar(etapa, $"chegada validada · {avancaram.Count} retorno(s)");
#endif
                    yield return null;
                    if (eventos == null || !eventos.PodeLargar) yield break;
                    if (eventos.AnimarGrupo && avancaram.Count <= CapacidadeDaEsteira)
                    {
                        var saida = new SaidaDoRanking(ranking, avancaram);
                        if (saida.emOrdem.Count == avancaram.Count) saidaDoRanking = saida;
                    }
                    Reintegrar(avancaram, totalOriginal);
#if UNITY_EDITOR
                    eventos.Registrar(etapa, "ranking atualizado");
#endif
                    try
                    {
                        yield return eventos.ApresentarRetornos(saidaDoRanking?.emOrdem ?? avancaram);
                    }
                    finally { saidaDoRanking = null; }
                    if (eventos == null) yield break;
                }
                else
                {
                    var continuam = new HashSet<ParticipanteDoTorneio>(avancaram);
                    var eliminadas = participantes.Where(p => !continuam.Contains(p));
                    Colocacao[] posicoes = OrdenarEliminadas(eliminadas, pista, avancaram.Count + 1);
                    yield return ApresentarEliminacao(posicoes, avancaram);
                }
                if (evento) eventos?.Concluir();
                if (quadro.secondChance)
                {
                    // Destroy é adiado até o fim do frame. Não abra outra cena com os
                    // renderizadores da repescagem ainda na fila de destruição.
#if UNITY_EDITOR
                    eventos?.Registrar(etapa, "retorno encerrado e DARK desativada");
#endif
                    yield return null;
                    if (eventos == null) yield break;
                }
                if (!ElencoConfere(totalOriginal, quadro.ativosApos))
                {
                    InformarDivergencia();
                    yield break;
                }
            }

            if (quadro.secondChance || quadro.Especial || participantes.Count != 1 || etapa != totalEtapas)
            {
                InformarDivergencia();
                yield break;
            }
            yield return ApresentarVitoria(participantes[0], semente);
        }

        private IEnumerator ApresentarVitoria(ParticipanteDoTorneio campea, int semente)
        {
            destaque = new Colocacao { participante = campea, lugar = 1 };
            inicioDaVitoria = Time.unscaledTime;
            EstiloDaVitoria estilo = apresentacao.finalAleatorio
                ? (EstiloDaVitoria)RandomNumberGenerator.GetInt32(
                    (int)EstiloDaVitoria.CoroacaoDourada, (int)EstiloDaVitoria.FestaDeConfetes + 1)
                : apresentacao.animacaoDaCampea;
            animacaoDaVitoria = estilo != EstiloDaVitoria.Atual && Enum.IsDefined(typeof(EstiloDaVitoria), estilo)
                ? new AnimacaoDaVitoria(estilo, campea.Nome,
                    textosEmIngles ? "Tournament champion" : "Campeã do torneio", semente,
                    area => DesenharIconeDaCampea(campea, area))
                : null;
            confetesDaVitoria = animacaoDaVitoria == null ? CriarConfetes(semente) : null;
            terminou = true;
            Coroutine anuncio = campea.Audio != null && audioDoTorneio != null
                ? StartCoroutine(AnunciarCampea(destaque)) : null;

            if (apresentacao.encerrarGravacao != null)
            {
                while (Time.unscaledTime - inicioDaVitoria < DuracaoDosConfetes)
                    yield return null;

                yield return EsperarTempoDeVideo(TempoGravadoDepoisDaVitoria);
            }
            if (anuncio != null)
                yield return anuncio;
            apresentacao.encerrarGravacao?.Invoke();
        }

        private IEnumerator AnunciarCampea(Colocacao campea)
        {
            yield return audioDoTorneio.PausarTrilha(0f);
            yield return ApresentarPagina(new[] { campea }, 0, 1, 0f);
            yield return audioDoTorneio.RetomarTrilha();
        }

        private IEnumerator IniciarApresentacao(float tempoDaAbertura)
        {
            if (apresentacao.UsaPastaDeMusicas)
                yield return audioDoTorneio.PrepararTrilha();

            if (apresentacao.iniciarGravacao != null)
            {
                float escalaAntesDaGravacao = Time.timeScale;
                mensagem = apresentacao.iniciarGravacao();
                if (mensagem != null)
                {
                    if (InglesDaPaleta(apresentacao))
                    {
                        Debug.LogError(mensagem);
                        mensagem = "Could not start recording. See the Unity Console for details.";
                    }
                    abertura = false;
                    yield break;
                }

                // O Recorder pausa a simulação até capturar o primeiro quadro.
                while (escalaAntesDaGravacao > 0f && Time.timeScale == 0f)
                    yield return null;
            }

            audioDoTorneio?.IniciarTrilha(this);
            if (tempoDaAbertura <= 0f)
                yield break;

            escalaDaCapturaDaAbertura = Time.captureDeltaTime > 0f && Time.timeScale > 0f ? Time.timeScale : 0f;
            inicioDaEntradaDaAbertura = escalaDaCapturaDaAbertura > 0f ? Time.time : Time.unscaledTime;
            yield return EsperarTempoDeVideo(tempoDaAbertura);
        }

        private static object EsperarTempoDeVideo(float segundos)
        {
            // Em captura com FPS fixo, o tempo do jogo acompanha o tempo do vídeo.
            if (Time.captureDeltaTime > 0f && Time.timeScale > 0f)
                return new WaitForSeconds(segundos * Time.timeScale);
            return new WaitForSecondsRealtime(segundos);
        }

        private static Colocacao[] OrdenarEliminadas(IEnumerable<ParticipanteDoTorneio> eliminadas, TesteDaPista pista,
            int primeiroLugar) => eliminadas.OrderBy(pista.DistanciaDaSaida)
            .ThenBy(participante => participante.Nome, StringComparer.InvariantCultureIgnoreCase)
            .ThenBy(participante => participante.Numero)
            .Select((participante, indice) => new Colocacao { participante = participante, lugar = primeiroLugar + indice })
            .ToArray();

        private IEnumerator ApresentarEliminacao(Colocacao[] posicoes, List<ParticipanteDoTorneio> avancaram)
        {
            if (posicoes.Length == 0)
                yield break;
            bool individual = posicoes.Length == 1;
            bool temAudio = !apresentacao.desativarAudioDasEliminadas && audioDoTorneio != null &&
                posicoes.Any(posicao => posicao.participante.Audio != null);
            bool pausarTrilha = temAudio && audioDoTorneio?.TemTrilha == true;
            float segundosPorZoom = individual ? TempoNaoNegativo(apresentacao.segundosDoZoomDaEliminacao)
                : apresentacao.animarEliminacoes ? TempoNaoNegativo(apresentacao.SegundosPorZoomEmGrupo) : 0f;

            bool usarZoom = individual || segundosPorZoom > 0f;
            float espera = usarZoom ? segundosPorZoom * posicoes.Length : EsperaAntesDoGrupo;
            Coroutine pausa = null;
            if (pausarTrilha)
                pausa = StartCoroutine(audioDoTorneio.PausarTrilha(Mathf.Max(0f,
                    espera - AudioDoTorneio.TempoParaBaixarTrilha)));
            if (usarZoom)
                yield return MostrarPista(posicoes, segundosPorZoom);
            else
                yield return new WaitForSecondsRealtime(espera);
            if (pausa != null)
                yield return pausa;

            mostrarQuadro = false;
            if (individual && (apresentacao.segundosDaEliminacaoIndividual > 0f || temAudio))
            {
                destaque = posicoes[0];
                inicioDoRetratoDaEliminada = apresentacao.animarEliminacoes ? Time.unscaledTime : (float?)null;
                yield return ApresentarPagina(posicoes, 0, 1, apresentacao.segundosDaEliminacaoIndividual, temAudio);
            }
            else if (!individual)
                yield return ApresentarGrupoEliminado(posicoes, temAudio);

            inicioDoRetratoDaEliminada = null;
            for (int i = posicoes.Length - 1; i >= 0; i--)
                ranking.Add(posicoes[i]);
            participantes = avancaram;
            entradasNaEsteira = posicoes.Length;
            inicioDaEntradaNoRanking = Time.unscaledTime;
            Coroutine retomada = pausarTrilha ? StartCoroutine(audioDoTorneio.RetomarTrilha()) : null;
            yield return new WaitForSecondsRealtime(DuracaoDaEntradaNoRanking);
            inicioDaEntradaNoRanking = null;
            destaque = null;
            if (retomada != null)
                yield return retomada;
        }

        private IEnumerator ApresentarGrupoEliminado(Colocacao[] posicoes, bool temAudio)
        {
            bool temFotos = fotosDoTema.Count > 0;
            int porPagina = temFotos ? EliminadasPorPagina : posicoes.Length;
            float tempoPorPagina = temFotos
                ? apresentacao.segundosPorPaginaDeEliminadas
                : (posicoes.Length > EliminadasPorPagina ? 3.2f : 2.2f);
            if (tempoPorPagina <= 0f && !temAudio)
                yield break;

            if (apresentacao.animarEliminacoes)
            {
                tempoPorPagina = Mathf.Max(0.75f, tempoPorPagina);
                duracaoDeCadaEntradaDoGrupo = TempoNaoNegativo(apresentacao.SegundosPorEntradaEmGrupo);
            }

            grupoEmDestaque = posicoes;
            try
            {
                for (inicioDoGrupo = 0; inicioDoGrupo < posicoes.Length; inicioDoGrupo += porPagina)
                {
                    inicioDaEntradaDoGrupo = Time.unscaledTime;
                    int quantidade = Mathf.Min(porPagina, posicoes.Length - inicioDoGrupo);
                    float fimDaEntrada = (quantidade - 1) * IntervaloEntreRetratosEmGrupo + duracaoDeCadaEntradaDoGrupo;
                    float tempoMinimo = fimDaEntrada > 0f ? Mathf.Max(tempoPorPagina, fimDaEntrada + RespiroParaLerUltimoNome) : tempoPorPagina;
                    yield return ApresentarPagina(posicoes, inicioDoGrupo, quantidade, tempoMinimo, temFotos && temAudio);
                }
            }
            finally
            {
                grupoEmDestaque = null;
                duracaoDeCadaEntradaDoGrupo = 0f;
            }
        }

        private float IntervaloEntreRetratosEmGrupo => duracaoDeCadaEntradaDoGrupo * 0.5f;

        private static float TempoNaoNegativo(float segundos) => segundos > 0f && !float.IsInfinity(segundos) ? segundos : 0f;

        private IEnumerator ApresentarPagina(Colocacao[] posicoes, int inicio, int quantidade, float tempoMinimo, bool tocarAudio = true)
        {
            float inicioDaPagina = Time.unscaledTime;
            float fimDoTempoMinimo = inicioDaPagina + tempoMinimo;
            float intervalo = IntervaloEntreRetratosEmGrupo;
            bool tocouAudio = false;
            for (int i = inicio; tocarAudio && i < inicio + quantidade; i++)
            {
                ParticipanteDoTorneio participante = posicoes[i].participante;
                if (participante.Audio == null)
                    continue;

                float esperaPeloRetrato = Mathf.Max(0f, inicioDaPagina + (i - inicio) * intervalo - Time.unscaledTime);
                yield return new WaitForSecondsRealtime(RespiroAntesDoAudio + esperaPeloRetrato);
                participanteEmAudio = participante;
                yield return audioDoTorneio.TocarEliminacao(participante.Audio);
                participanteEmAudio = null;
                tocouAudio = true;
            }
            if (tocouAudio)
                yield return new WaitForSecondsRealtime(RespiroDepoisDoAudio);

            float tempoRestante = fimDoTempoMinimo - Time.unscaledTime;
            if (tempoRestante > 0f)
                yield return new WaitForSecondsRealtime(tempoRestante);
        }

        private IEnumerator MostrarPista(Colocacao[] posicoes, float segundosPorBolinha)
        {
            if (segundosPorBolinha <= 0f)
                yield break;

            Camera cameraDaPista = Camera.main;
            if (cameraDaPista == null || !cameraDaPista.orthographic || pista == null)
            {
                yield return new WaitForSecondsRealtime(segundosPorBolinha * posicoes.Length);
                yield break;
            }

            // Todos os focos usam o tamanho original da câmera como referência.
            float tamanhoDoZoom = cameraDaPista.orthographicSize * 0.55f;
            IEnumerable<Bolinha> bolinhasEmPista = pista.BolinhasEmPista;
            foreach (Colocacao posicao in posicoes)
            {
                Bolinha restante = bolinhasEmPista.FirstOrDefault(b => b != null && b.Participante == posicao.participante);
                yield return MostrarZoomDaEliminada(cameraDaPista, restante, segundosPorBolinha, tamanhoDoZoom);
            }
        }

        private IEnumerator MostrarZoomDaEliminada(Camera cameraDaPista, Bolinha restante, float segundos, float tamanhoDoZoom)
        {
            if (cameraDaPista == null || restante == null)
            {
                yield return new WaitForSecondsRealtime(segundos);
                yield break;
            }

            if (cameraDaPista.TryGetComponent(out EnquadramentoDaPista enquadramento))
                enquadramento.SuspenderAjuste();
            Vector3 origem = cameraDaPista.transform.position;
            Vector3 alvo = restante.transform.position;
            alvo.z = origem.z;
            float tamanho = cameraDaPista.orthographicSize;
            float tempoDeAproximacao = segundos * (0.45f / TempoPadraoDoZoom);
            float inicio = Time.unscaledTime;
            if (apresentacao.animarEliminacoes)
                focoDoZoomDaEliminacao = new FocoDoZoomDaEliminacao(cameraDaPista, restante, inicio, segundos, tempoDeAproximacao);
            try
            {
                float decorrido = 0f;
                while (cameraDaPista != null && decorrido < segundos)
                {
                    float progresso = Mathf.Clamp01(decorrido / tempoDeAproximacao);
                    float t = Mathf.SmoothStep(0f, 1f, progresso);
                    cameraDaPista.transform.position = Vector3.Lerp(origem, alvo, t);
                    cameraDaPista.orthographicSize = Mathf.Lerp(tamanho, tamanhoDoZoom, t);
                    yield return null;
                    decorrido = Time.unscaledTime - inicio;
                }
            }
            finally
            {
                focoDoZoomDaEliminacao = null;
            }
        }

        private readonly struct FocoDoZoomDaEliminacao
        {
            internal readonly Camera CameraDaPista;
            internal readonly Bolinha Bolinha;
            internal readonly float Inicio;
            internal readonly float Duracao;
            internal readonly float TempoDeAproximacao;

            internal FocoDoZoomDaEliminacao(Camera cameraDaPista, Bolinha bolinha, float inicio, float duracao,
                float tempoDeAproximacao)
            {
                CameraDaPista = cameraDaPista;
                Bolinha = bolinha;
                Inicio = inicio;
                Duracao = duracao;
                TempoDeAproximacao = tempoDeAproximacao;
            }
        }

        private void DesenharFocoDoZoomDaEliminacao(float escala, float altura)
        {
            if (focoDoZoomDaEliminacao is not FocoDoZoomDaEliminacao foco || Event.current.type != EventType.Repaint ||
                foco.CameraDaPista == null || foco.Bolinha == null || foco.Bolinha.Circulo == null)
                return;

            Camera camera = foco.CameraDaPista;
            CircleCollider2D circulo = foco.Bolinha.Circulo;
            Rect pixels = camera.pixelRect;
            Vector3 ponto = camera.WorldToScreenPoint(circulo.transform.TransformPoint(circulo.offset));
            if (ponto.z <= 0f || !pixels.Contains(ponto) || escala <= 0f || camera.orthographicSize <= 0f)
                return;

            float decorrido = Time.unscaledTime - foco.Inicio;
            float progresso = Mathf.Clamp01(decorrido / foco.Duracao);
            float opacidade = Mathf.SmoothStep(0f, 1f, progresso / 0.23f) *
                (1f - Mathf.SmoothStep(0f, 1f, (progresso - 0.78f) / 0.22f));
            if (opacidade <= 0f)
                return;

            var viewport = new Rect(pixels.x / escala, altura - pixels.yMax / escala, pixels.width / escala, pixels.height / escala);
            var centro = new Vector2(ponto.x / escala - viewport.x, altura - ponto.y / escala - viewport.y);
            Vector3 escalaDaBolinha = circulo.transform.lossyScale;
            float raio = circulo.radius * Mathf.Max(Mathf.Abs(escalaDaBolinha.x), Mathf.Abs(escalaDaBolinha.y));
            float diametro = raio * viewport.height / camera.orthographicSize;
            float aproximacao = Mathf.SmoothStep(0f, 1f, decorrido / foco.TempoDeAproximacao);
            float ladoDoAnel = Mathf.Max(13f, diametro * Mathf.Lerp(2.85f, 1.18f, aproximacao));
            var areaDoAnel = new Rect(centro.x - ladoDoAnel * 0.5f, centro.y - ladoDoAnel * 0.5f, ladoDoAnel, ladoDoAnel);
            float ladoDaSombra = Mathf.Max(64f, ladoDoAnel * 1.8f);
            var areaDaSombra = new Rect(centro.x - ladoDaSombra * 0.5f, centro.y - ladoDaSombra * 0.5f,
                ladoDaSombra, ladoDaSombra);

            GUI.BeginGroup(viewport);
            Color anterior = GUI.color;
            try
            {
                DesenharSombraDoZoomDaEliminacao(viewport.size, areaDaSombra, opacidade * 0.22f);
                anelDoZoomDaEliminacao ??= CriarTexturaCircular("Anel da eliminação", 0.455f);
                Color corDoFoco = ZappyVisual.UsaInterfaceComMoldura ? ZappyVisual.Yellow : ZappyVisual.Blue;
                Color realce = Color.Lerp(corDoFoco, Color.white, 0.24f);
                GUI.color = PaletaDeCores.ComAlpha(realce, opacidade * 0.92f);
                GUI.DrawTexture(areaDoAnel, anelDoZoomDaEliminacao);
            }
            finally
            {
                GUI.color = anterior;
                GUI.EndGroup();
            }
        }

        private void DesenharSombraDoZoomDaEliminacao(Vector2 tamanho, Rect foco, float opacidade)
        {
            var cor = new Color(0.02f, 0.024f, 0.04f, opacidade);
            float esquerda = Mathf.Clamp(foco.xMin, 0f, tamanho.x);
            float direita = Mathf.Clamp(foco.xMax, 0f, tamanho.x);
            float topo = Mathf.Clamp(foco.yMin, 0f, tamanho.y);
            float baseDaSombra = Mathf.Clamp(foco.yMax, 0f, tamanho.y);
            Fundo(new Rect(0f, 0f, esquerda, tamanho.y), cor);
            Fundo(new Rect(direita, 0f, tamanho.x - direita, tamanho.y), cor);
            Fundo(new Rect(esquerda, 0f, direita - esquerda, topo), cor);
            Fundo(new Rect(esquerda, baseDaSombra, direita - esquerda, tamanho.y - baseDaSombra), cor);
            sombraDoZoomDaEliminacao ??= CriarSombraDoZoomDaEliminacao();
            GUI.color = cor;
            GUI.DrawTexture(foco, sombraDoZoomDaEliminacao);
        }

        private static Texture2D CriarSombraDoZoomDaEliminacao()
        {
            const int tamanho = 96;
            var pixels = new Color32[tamanho * tamanho];
            for (int y = 0; y < tamanho; y++)
            {
                for (int x = 0; x < tamanho; x++)
                {
                    var ponto = new Vector2((x + 0.5f) / tamanho - 0.5f, (y + 0.5f) / tamanho - 0.5f);
                    float alpha = Mathf.SmoothStep(0f, 1f, (ponto.magnitude - 0.29f) / 0.19f);
                    pixels[y * tamanho + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            return CriarTextura("Sombra da eliminação", tamanho, tamanho, pixels);
        }

        private float ProgressoDaEntradaDaEliminada()
        {
            if (!inicioDoRetratoDaEliminada.HasValue)
                return 1f;

            float tempoDaTela = apresentacao.segundosDaEliminacaoIndividual;
            float duracao = tempoDaTela > 0f ? Mathf.Clamp(tempoDaTela * 0.65f, 0.001f, 0.42f) : 0.42f;
            return Mathf.Clamp01((Time.unscaledTime - inicioDoRetratoDaEliminada.Value) / duracao);
        }

        private void OnGUI()
        {
            if (quadro == null)
                return;

            if (titulo == null)
            {
                titulo = Estilo(ZappyVisual.HeadingFont, 34, ZappyVisual.White);
                texto = Estilo(ZappyVisual.SecondaryFont, 18, ZappyVisual.Lavender);
                textoDeAviso = Estilo(null, 18, ZappyVisual.Lavender);
                numero = Estilo(ZappyVisual.ScoreFont, 14, ZappyVisual.White);
                numeroGrande = Estilo(ZappyVisual.ScoreFont, 34, ZappyVisual.White);
                pequeno = Estilo(ZappyVisual.ScoreFont, 11, ZappyVisual.White);
                Font fonteDosNomes = ZappyVisual.UsaCourtsideLive ? ZappyVisual.HeadingFont : null;
                Color corDosNomes = ZappyVisual.UsaPaineisClaros ? ZappyVisual.Background : ZappyVisual.White;
                nomeEmDestaque = Estilo(fonteDosNomes, 34, corDosNomes);
                nomePequeno = Estilo(fonteDosNomes, 11, corDosNomes);
                nomeNoGrupo = Estilo(fonteDosNomes, 16, corDosNomes);
                nomeNoGrupo.wordWrap = true;
                if (ZappyVisual.UsaInterfaceComMoldura)
                    colocacaoNoGrupo = Estilo(ZappyVisual.ScoreFont, 12, ZappyVisual.UsaJellyfishFields ? ZappyVisual.Yellow : ZappyVisual.Blue);
                etapaNoCanto = Estilo(ZappyVisual.HeadingFont, 18, ZappyVisual.White, TextAnchor.MiddleLeft);
                etapaNoCanto.padding = new RectOffset(13, 6, 0, 0);
                classificadasNoCanto = Estilo(ZappyVisual.ScoreFont, 15, ZappyVisual.Lavender, TextAnchor.MiddleRight);
                classificadasNoCanto.padding = new RectOffset(6, 13, 0, 0);
                rotuloDaVitoria = Estilo(ZappyVisual.HeadingFont, 19, ZappyVisual.Background);
                colocacaoDaVencedora = Estilo(ZappyVisual.ScoreFont, 11,
                    ZappyVisual.UsaCourtsideLive ? ZappyVisual.White : DouradoDoPrimeiroLugar);
                bool soLogoENome = ZappyVisual.Telas.abertura == PaletaDeCores.ModoDeAbertura.LogoENome;
                marcaDaAbertura = Estilo(ZappyVisual.HeadingFont, ZappyVisual.UsaMarcaDaPaleta && soLogoENome ? 30 : 14,
                    ZappyVisual.White, TextAnchor.MiddleLeft);
                if (ZappyVisual.Telas.abertura == PaletaDeCores.ModoDeAbertura.Completa)
                {
                    float larguraDoNome = marcaDaAbertura.CalcSize(new GUIContent(ZappyVisual.Telas.NomeDoCanal)).x;
                    if (larguraDoNome > LarguraDoNomeComChamada)
                        marcaDaAbertura.fontSize = Mathf.Max(8, Mathf.FloorToInt(14f * LarguraDoNomeComChamada / larguraDoNome));
                }
                sloganDaAbertura = Estilo(ZappyVisual.BodyFont, 10,
                    ZappyVisual.UsaPaineisClaros || ZappyVisual.UsaJellyfishFields ? ZappyVisual.Background : ZappyVisual.Lavender,
                    TextAnchor.UpperLeft);
            }

            float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            Matrix4x4 matriz = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f)) * matriz;
            float largura = Screen.width / escala;
            float altura = Screen.height / escala;

            var areaDaClassificacao = new Rect(largura - 246f, 10f, 230f, 30f);
            bool pistaNaTela = mostrarQuadro && !abertura && mensagem == null;
            if (pistaNaTela)
            {
                bool cobrir = eventos != null && eventos.CobrirPista;
                if (cobrir)
                {
                    DesenharNumeros(escala, altura);
                    eventos.DesenharFundoDaRoleta(largura, altura * (1f - AlturaDaFaixaDoRanking));
                }
                eventos?.DesenharMoldura(largura, altura * (1f - AlturaDaFaixaDoRanking));
                DesenharFocoDoZoomDaEliminacao(escala, altura);
                string rotuloDaEtapa = etapa == totalEtapas
                    ? (textosEmIngles ? "FINAL STAGE" : "ETAPA FINAL")
                    : (textosEmIngles ? $"STAGE {etapa}" : $"ETAPA {etapa}");
                var areaDaEtapa = new Rect(16f, 10f, 200f, 30f);
                if (ZappyVisual.UsaInterfaceComMoldura)
                    InterfaceComMoldura.DesenharEtapa(areaDaEtapa, etapa, etapa == totalEtapas);
                else if (ZappyVisual.UsaCourtsideLive)
                    InterfaceCourtsideLive.DesenharEtapa(areaDaEtapa, rotuloDaEtapa);
                else
                {
                    ZappyVisual.DrawPanel(areaDaEtapa, etapa == totalEtapas ? ZappyVisual.Yellow : ZappyVisual.Brand, 0.6f);
                    GUI.Label(areaDaEtapa, rotuloDaEtapa, etapaNoCanto);
                }
                if (pista != null)
                {
                    string rotuloDaClassificacao = quadro.secondChance || quadro.Especial ? "QUALIFIED" : textosEmIngles ? "qualified" : "classificadas";
                    if (ZappyVisual.UsaInterfaceComMoldura)
                        InterfaceComMoldura.DesenharClassificacao(areaDaClassificacao, pista.Classificadas, pista.Vagas);
                    else if (ZappyVisual.UsaCourtsideLive)
                        InterfaceCourtsideLive.DesenharClassificacao(areaDaClassificacao, pista.Classificadas, pista.Vagas);
                    else
                    {
                        ZappyVisual.DrawPanel(areaDaClassificacao, ZappyVisual.Blue, 0.6f);
                        GUI.Label(areaDaClassificacao,
                            $"{pista.Classificadas}/{pista.Vagas} {rotuloDaClassificacao}", classificadasNoCanto);
                    }
                    eventos?.DesenharFaixa(areaDaClassificacao);
                }
                if (!cobrir) DesenharNumeros(escala, altura);
                if (saidaDoRanking == null)
                    eventos?.DesenharApresentacao(largura, altura * (1f - AlturaDaFaixaDoRanking));
            }
            else
            {
                ZappyVisual.DrawBackdrop(new Rect(0f, 0f, largura, altura));
                if (mensagem != null)
                {
                    var areaDoAviso = new Rect(25f, altura * 0.40f, largura - 50f, 70f);
                    ZappyVisual.DrawPanel(areaDoAviso, ZappyVisual.Brand);
                    GUI.Label(areaDoAviso, mensagem, textoDeAviso);
                }
                else if (abertura)
                    DesenharAbertura(largura, altura);
                else if (grupoEmDestaque != null)
                    DesenharGrupoEliminado(largura, altura);
                else if (terminou)
                    DesenharVencedora(largura, altura);
                else if (destaque != null && !inicioDaEntradaNoRanking.HasValue)
                    DesenharDestaque(largura, altura);

                if ((ZappyVisual.UsaMatchdayAtlas || ZappyVisual.UsaPlaybookClassic || ZappyVisual.UsaJellyfishFields)
                    && !abertura && mensagem == null && !terminou
                    && etapa < totalEtapas && pista != null && pista.RodadaConcluida)
                {
                    var resumo = new Rect(largura - 172f, 12f, 156f, 32f);
                    InterfaceComMoldura.DesenharEtiqueta(resumo, $"{pista.Classificadas} QUALIFIED", texto, resultado: true);
                }
            }

            if (!abertura || ZappyVisual.Telas.abertura != PaletaDeCores.ModoDeAbertura.SoBolinhas)
                DesenharRanking(largura, altura);
            if (pistaNaTela && saidaDoRanking != null)
                eventos?.DesenharApresentacao(largura, altura * (1f - AlturaDaFaixaDoRanking), saidaDoRanking.origens);
            if (abertura && mensagem == null)
                eventos?.DesenharPrevia(new Rect(0, 0, largura, altura), areaDaClassificacao, etapa);
            GUI.matrix = matriz;
            if (aguaDaEtapa != null && !abertura && mensagem == null)
                aguaDaEtapa.DesenharAguaNaInterface(pistaNaTela);
        }

        private void DesenharNumeros(float escala, float altura)
        {
            Camera cameraDaPista = Camera.main;
            if (pista == null || cameraDaPista == null)
                return;
            foreach (Bolinha bolinha in pista.BolinhasEmPista)
            {
                if (bolinha == null || bolinha.Participante == null || bolinha.Participante.Foto != null)
                    continue;
                if (quadro?.elemento == "FIRE" && !bolinha.gameObject.activeSelf) continue;
                Vector3 ponto = cameraDaPista.WorldToScreenPoint(bolinha.transform.position);
                if (ponto.z > 0f)
                {
                    var area = new Rect(ponto.x / escala - 12f, altura - ponto.y / escala - 10f, 24f, 20f);
                    string identificador = bolinha.Participante.Numero.ToString("00");
                    GUIStyle estilo = numerosCompactos ? pequeno : numero;
                    if (ZappyVisual.UsaInterfaceComMoldura)
                    {
                        area.xMin -= 3f;
                        area.xMax += 3f;
                        InterfaceComMoldura.DesenharNumeroNaPista(area, identificador, estilo, bolinha.Participante.Cor);
                    }
                    else
                        GUI.Label(area, identificador, estilo);
                }
            }
        }

        private void DesenharAbertura(float largura, float altura)
        {
            PaletaDeCores.ModoDeAbertura modo = ZappyVisual.Telas.abertura;
            if (modo == PaletaDeCores.ModoDeAbertura.SoBolinhas)
            {
                DesenharGradeDaAbertura(largura, altura, 10f, animarEntrada: true);
                return;
            }

            bool mostrarChamada = modo != PaletaDeCores.ModoDeAbertura.LogoENome;
            float xDaMarca = largura * 0.5f - 455f;
            Texture2D logo = ZappyVisual.Logo;
            var areaDoLogo = new Rect(xDaMarca, 35f, 56f, 56f);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharBrasao(areaDoLogo);
            else if (logo != null)
                GUI.DrawTexture(areaDoLogo, logo, ScaleMode.ScaleToFit, true);

            float xDoNome = xDaMarca + (logo != null || ZappyVisual.UsaInterfaceComMoldura ? 61f : 0f);
            Rect areaDoNome = mostrarChamada
                ? new Rect(xDoNome, 41f, LarguraDoNomeComChamada, 20f)
                : new Rect(xDoNome, 35f, largura - xDoNome - 25f, 56f);
            if (ZappyVisual.UsaMarcaDaPaleta)
                InterfaceComMoldura.DesenharMarcaDaPaleta(areaDoNome, marcaDaAbertura);
            else
                GUI.Label(areaDoNome, ZappyVisual.Telas.NomeDoCanal, marcaDaAbertura);
            if (mostrarChamada)
            {
                GUI.Label(new Rect(xDoNome, 62f, 150f, 27f),
                    "Pick Your Favorite.\nOnly One Can Win!", sloganDaAbertura);
                string chamada = textosEmIngles ? "Who are you cheering for?" : "Escolha para quem torcer";
                ZappyVisual.DrawPanel(new Rect(largura * 0.5f - 253f, 36f, 506f, 54f), ZappyVisual.Brand);
                GUI.Label(new Rect(0f, 36f, largura, 54f), chamada, titulo);
            }
            DesenharGradeDaAbertura(largura, altura * (1f - AlturaDaFaixaDoRanking), 100f);
        }

        private void DesenharGradeDaAbertura(float largura, float limiteInferior, float topo, bool animarEntrada = false)
        {
            int total = participantes.Count;
            var area = new Rect(24f, topo, largura - 48f, limiteInferior - topo - 10f);
            var grade = new GradeDeIcones(area, total, 12f, limiteDoIcone: 200f);
            if (!animarEntrada)
            {
                for (int i = 0; i < total; i++)
                    Icone(participantes[i], grade.Celula(i), mostrarNumero: false);
                return;
            }

            if (Event.current.type != EventType.Repaint)
                return;

            float duracao = apresentacao.segundosDaEntradaDasBolinhas;
            float tempoDaAbertura = apresentacao.segundosDaAbertura;
            if (duracao > 0f && !float.IsInfinity(duracao) && tempoDaAbertura > 0f && !float.IsInfinity(tempoDaAbertura))
            {
                float tempoComGradeCompleta = Mathf.Min(0.30f, tempoDaAbertura * 0.20f);
                duracao = Mathf.Min(duracao, tempoDaAbertura - tempoComGradeCompleta);
            }
            else
                duracao = 0f;

            float tempo = TempoDaEntradaDaAbertura();
            float transicao = total > 1 ? Mathf.Min(duracao * 0.43f, 0.48f) : duracao;
            bool entradaEmAndamento = transicao > 0f && tempo < duracao;
            if (entradaEmAndamento)
            {
                if (fasesDaEntrada == null || fasesDaEntrada.Length != total || areaDasFasesDaEntrada != area)
                {
                    fasesDaEntrada = grade.CalcularFasesDaEntrada(entradaEscolhida, area.center, out maiorIntervaloEntreFases);
                    areaDasFasesDaEntrada = area;
                }

                // Mesmo no maior intervalo, a próxima bolinha entra enquanto a anterior ainda se acomoda.
                const float fracaoDaTransicaoAntesDaProxima = 0.68f;
                float transicaoMinima = maiorIntervaloEntreFases > 0f
                    ? duracao * (maiorIntervaloEntreFases / (maiorIntervaloEntreFases + fracaoDaTransicaoAntesDaProxima))
                    : duracao;
                transicao = Mathf.Max(transicao, transicaoMinima);
            }

            float intervalo = duracao - transicao;
            for (int i = 0; i < total; i++)
            {
                float progresso = entradaEmAndamento ? (tempo - fasesDaEntrada[i] * intervalo) / transicao : 1f;
                if (progresso > 0f)
                    DesenharBolinhaDaAbertura(participantes[i], grade.Celula(i), progresso);
            }
        }

        private float TempoDaEntradaDaAbertura()
        {
            if (!inicioDaEntradaDaAbertura.HasValue)
                return 0f;

            float inicio = inicioDaEntradaDaAbertura.Value;
            return escalaDaCapturaDaAbertura > 0f
                ? (Time.time - inicio) / escalaDaCapturaDaAbertura
                : Time.unscaledTime - inicio;
        }

        private static Rect RedimensionarNoCentro(Rect area, float escala)
        {
            float largura = area.width * escala;
            float altura = area.height * escala;
            return new Rect(area.center.x - largura * 0.5f, area.center.y - altura * 0.5f, largura, altura);
        }

        private Texture2D TexturaDaBolinhaDaAbertura()
        {
            if (bolinhaDaAbertura == null)
                bolinhaDaAbertura = CriarTexturaCircular("Bolinha da abertura", 0f);
            return bolinhaDaAbertura;
        }

        private void DesenharGrupoEliminado(float largura, float altura)
        {
            string rotuloDaEliminacao = textosEmIngles ? "eliminated" : "eliminadas";
            var painel = new Rect(largura * 0.5f - 215f, 25f, 430f, 54f);
            if (ZappyVisual.UsaMarcaDaPaleta)
            {
                InterfaceComMoldura.DesenharMarcaDaPaleta(new Rect(painel.x, 5f, painel.width, 31f));
                painel.yMin = 38f;
            }
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharEtiqueta(painel, $"{grupoEmDestaque.Length} {rotuloDaEliminacao}", titulo);
            else if (ZappyVisual.UsaCourtsideLive)
                InterfaceCourtsideLive.DesenharEtiqueta(painel, new Rect(0f, 25f, largura, 54f), $"{grupoEmDestaque.Length} {rotuloDaEliminacao}", titulo);
            else
            {
                ZappyVisual.DrawPanel(painel, ZappyVisual.Blue);
                GUI.Label(new Rect(0f, 25f, largura, 54f), $"{grupoEmDestaque.Length} {rotuloDaEliminacao}", titulo);
            }
            bool temFotos = fotosDoTema.Count > 0;
            int nestaPagina = temFotos ? Mathf.Min(EliminadasPorPagina, grupoEmDestaque.Length - inicioDoGrupo) : grupoEmDestaque.Length;
            DesenharGradeDoGrupo(largura, altura, nestaPagina, temFotos);
        }

        private void DesenharGradeDoGrupo(float largura, float altura, int total, bool temFotos)
        {
            const float topo = 92f;
            const float alturaDaColocacao = 14f;
            int limiteDeColunas = temFotos ? 6 : total > 48 ? 12 : 8;
            int colunas = Mathf.Min(total, limiteDeColunas);
            int linhas = (total + colunas - 1) / colunas;
            float larguraDaCelula = Mathf.Min(temFotos ? 205f : 100f, (largura - 32f) / colunas);
            float espacoDisponivel = altura * (1f - AlturaDaFaixaDoRanking) - topo - 10f;
            float alturaDaCelula = Mathf.Min(temFotos ? 138f : 56f, espacoDisponivel / linhas);
            float alturaDoNome = temFotos ? 45f : 0f;
            float alturaDoTexto = alturaDaColocacao + alturaDoNome;
            float tamanhoDoIcone = Mathf.Min(temFotos ? 68f : 30f, alturaDaCelula - alturaDoTexto);
            float y = topo + Mathf.Max(0f, (espacoDisponivel - linhas * alturaDaCelula) * 0.35f);
            float tempoDaEntrada = Time.unscaledTime - inicioDaEntradaDoGrupo;
            float duracaoDoRetrato = duracaoDeCadaEntradaDoGrupo;
            float intervaloEntreRetratos = IntervaloEntreRetratosEmGrupo;

            for (int i = 0; i < total; i++)
            {
                float progresso = duracaoDoRetrato > 0f
                    ? Mathf.Clamp01((tempoDaEntrada - i * intervaloEntreRetratos) / duracaoDoRetrato)
                    : 1f;
                if (progresso <= 0f)
                    continue;

                int linha = i / colunas;
                int colunasDaLinha = Mathf.Min(colunas, total - linha * colunas);
                float x = largura * 0.5f + (i % colunas - (colunasDaLinha - 1) * 0.5f) * larguraDaCelula;
                float yIcone = y + linha * alturaDaCelula;
                Colocacao entrada = grupoEmDestaque[inicioDoGrupo + i];
                ParticipanteDoTorneio participante = entrada.participante;
                bool emDestaque = participante == participanteEmAudio;
                var moldura = new Rect(x - larguraDaCelula * 0.5f + 5f, yIcone - 7f,
                    larguraDaCelula - 10f, Mathf.Min(alturaDaCelula - 2f, tamanhoDoIcone + alturaDoTexto + 12f));
                if (ZappyVisual.UsaInterfaceComMoldura && (temFotos || total <= 12 || ZappyVisual.UsaJellyfishFields
                    || (ZappyVisual.UsaPaineisClaros && emDestaque)))
                    InterfaceComMoldura.DesenharCartao(moldura, emDestaque, Mathf.SmoothStep(0f, 1f, progresso));
                else if (emDestaque)
                    ZappyVisual.DrawPanel(new Rect(x - larguraDaCelula * 0.5f + 2f, yIcone - 4f,
                        larguraDaCelula - 4f, tamanhoDoIcone + alturaDoTexto + 8f),
                        ZappyVisual.CorDoDestaque(apresentacao.CorDoContorno), 0.65f);
                var areaDoIcone = new Rect(x - tamanhoDoIcone * 0.5f, yIcone, tamanhoDoIcone, tamanhoDoIcone);
                Icone(participante, AnimarRetratoDaEliminada(areaDoIcone, progresso));
                float entradaDoNome = Mathf.SmoothStep(0f, 1f, (progresso - 0.12f) / 0.88f);
                Color anterior = GUI.contentColor;
                GUI.contentColor = PaletaDeCores.ComAlpha(anterior, anterior.a * entradaDoNome);
                float esquerda = x - larguraDaCelula * 0.5f;
                float yDoTexto = yIcone + tamanhoDoIcone + 10f * (1f - entradaDoNome);
                string lugar = FormatarColocacao(entrada.lugar);
                GUI.Label(new Rect(esquerda, yDoTexto, larguraDaCelula, alturaDaColocacao),
                    temFotos ? lugar : $"{lugar} · {participante.Nome}", temFotos ? colocacaoNoGrupo ?? pequeno : nomePequeno);
                if (temFotos)
                    GUI.Label(new Rect(esquerda, yDoTexto + alturaDaColocacao, larguraDaCelula, alturaDoNome),
                        participante.Nome, nomeNoGrupo);
                GUI.contentColor = anterior;
            }
        }

        private static Rect AnimarRetratoDaEliminada(Rect area, float progresso)
        {
            if (progresso >= 1f)
                return area;

            float entrada = Mathf.SmoothStep(0f, 1f, progresso);
            area = RedimensionarNoCentro(area, Mathf.Lerp(0.84f, 1f, entrada));
            area.y += 9f * (1f - entrada);
            return area;
        }

        private void DesenharDestaque(float largura, float altura)
        {
            Rect area = AreaDoDestaque(largura, altura);
            float progresso = ProgressoDaEntradaDaEliminada();
            float y = area.y;
            if (ZappyVisual.UsaMarcaDaPaleta)
                InterfaceComMoldura.DesenharMarcaDaPaleta(new Rect(largura * 0.5f - 215f, 14f, 430f, 36f));
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharCartao(new Rect(largura * 0.5f - 168f, y - 24f, 336f, 255f),
                    opacidade: Mathf.SmoothStep(0f, 1f, progresso));
            Icone(destaque.participante, AnimarRetratoDaEliminada(area, progresso));
            float entradaDoNome = Mathf.SmoothStep(0f, 1f, (progresso - 0.12f) / 0.88f);
            Color anterior = GUI.contentColor;
            GUI.contentColor = PaletaDeCores.ComAlpha(anterior, anterior.a * entradaDoNome);
            GUI.Label(new Rect(20f, y + 92f + 10f * (1f - entradaDoNome), largura - 40f, 55f),
                destaque.participante.Nome, nomeEmDestaque);
            GUI.contentColor = anterior;
            string lugar = FormatarColocacao(destaque.lugar);
            string resultado = textosEmIngles ? $"{lugar} place · Eliminated" : $"{lugar} lugar · Eliminada";
            var painel = new Rect(largura * 0.5f - 146f, y + 148f, 292f, 38f);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharEtiqueta(painel, resultado, texto);
            else if (ZappyVisual.UsaCourtsideLive)
                InterfaceCourtsideLive.DesenharEtiqueta(painel, new Rect(20f, y + 148f, largura - 40f, 38f), resultado, texto);
            else
            {
                ZappyVisual.DrawPanel(painel, ZappyVisual.Blue);
                GUI.Label(new Rect(20f, y + 148f, largura - 40f, 38f), resultado, texto);
            }
        }

        private void DesenharVencedora(float largura, float altura)
        {
            float alturaDaPista = altura * (1f - AlturaDaFaixaDoRanking);
            float tempo = Time.unscaledTime - inicioDaVitoria;
            if (animacaoDaVitoria != null)
            {
                animacaoDaVitoria.Desenhar(largura, alturaDaPista, tempo);
                return;
            }

            DesenharConfetes(largura, alturaDaPista, tempo);

            float progresso = Mathf.Clamp01(tempo / 0.75f);
            float entrada = Mathf.SmoothStep(0f, 1f, progresso);
            float tamanho = Mathf.Lerp(72f, 146f, entrada) + Mathf.Sin(progresso * Mathf.PI) * 9f;
            float centroY = alturaDaPista * 0.46f + Mathf.Lerp(24f, 0f, entrada);
            var area = new Rect((largura - tamanho) * 0.5f, centroY - tamanho * 0.5f, tamanho, tamanho);
            Icone(destaque.participante, area);

            string resultado = textosEmIngles ? "Tournament champion" : "Campeã do torneio";
            float yDoResultado = alturaDaPista * 0.13f;
            var placaDoResultado = new Rect(largura * 0.5f - 154f, yDoResultado, 308f, 42f);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharEtiqueta(placaDoResultado, resultado, rotuloDaVitoria, resultado: true);
            else
            {
                ZappyVisual.DrawClayChip(placaDoResultado, ZappyVisual.Yellow);
                GUI.Label(new Rect(20f, yDoResultado, largura - 40f, 42f), resultado, rotuloDaVitoria);
            }
            var areaDoNome = new Rect(20f, alturaDaPista * 0.72f, largura - 40f, 54f);
            if (ZappyVisual.UsaJellyfishFields && Event.current.type == EventType.Repaint)
            {
                float medida = nomeEmDestaque.CalcSize(new GUIContent(destaque.participante.Nome)).x;
                float larguraDoPainel = Mathf.Clamp(medida + 36f, 150f, areaDoNome.width);
                var painelDoNome = new Rect(areaDoNome.center.x - larguraDoPainel * 0.5f,
                    areaDoNome.y, larguraDoPainel, areaDoNome.height);
                InterfaceComMoldura.DesenharPainel(painelDoNome, ZappyVisual.Surface, InterfaceComMoldura.Moldura);
            }
            GUI.Label(areaDoNome, destaque.participante.Nome, nomeEmDestaque);
        }

        private void DesenharIconeDaCampea(ParticipanteDoTorneio campea, Rect area)
        {
            Icone(campea, area, mostrarNumero: false, corDestaque: DouradoDoPrimeiroLugar);
            if (campea.Foto != null)
                return;

            numeroDaCampea ??= Estilo(ZappyVisual.ScoreFont, 30,
                AnimacaoDaVitoria.TextoLegivel(campea.Cor, ZappyVisual.Background));
            GUI.Label(area, campea.Numero.ToString("00"), numeroDaCampea);
        }

        private static Confete[] CriarConfetes(int semente)
        {
            Color[] cores = { ZappyVisual.Yellow, ZappyVisual.Blue, ZappyVisual.Brand, ZappyVisual.Lavender, ZappyVisual.White };
            var sorteio = new System.Random(semente);
            var confetes = new Confete[64];
            for (int i = 0; i < confetes.Length; i++)
            {
                float coluna = 0.07f + 0.27f * (float)sorteio.NextDouble();
                confetes[i] = new Confete
                {
                    coluna = i % 2 == 0 ? coluna : 1f - coluna,
                    atraso = (float)sorteio.NextDouble() * 0.95f,
                    velocidade = 0.34f + (float)sorteio.NextDouble() * 0.32f,
                    fase = (float)sorteio.NextDouble() * Mathf.PI * 2f,
                    tamanho = 5f + (float)sorteio.NextDouble() * 5f,
                    cor = cores[i % cores.Length]
                };
            }
            return confetes;
        }

        private void DesenharConfetes(float largura, float altura, float tempo)
        {
            if (tempo >= DuracaoDosConfetes)
                return;

            float opacidade = Mathf.Clamp01((DuracaoDosConfetes - tempo) / 0.6f);
            foreach (Confete confete in confetesDaVitoria)
            {
                float decorrido = tempo - confete.atraso;
                if (decorrido < 0f)
                    continue;

                float y = altura * decorrido * confete.velocidade - 16f;
                if (y >= altura)
                    continue;

                float x = largura * confete.coluna + 22f * Mathf.Sin(decorrido * 3f + confete.fase);
                float giro = Mathf.Abs(Mathf.Cos(decorrido * 8f + confete.fase));
                float larguraDoConfete = confete.tamanho * Mathf.Lerp(0.24f, 1f, giro);
                ZappyVisual.DrawClayChip(new Rect(x, y, larguraDoConfete, confete.tamanho * 1.5f), confete.cor, opacidade);
            }
        }

        private static Rect AreaDoDestaque(float largura, float altura)
        {
            return new Rect(largura * 0.5f - 42f, altura * 0.30f, 84f, 84f);
        }

        internal static Rect DesenharFaixaDoRanking(float largura, float altura, bool terminou = false)
        {
            float yDaFaixa = altura * (1f - AlturaDaFaixaDoRanking);
            var areaDaFaixa = new Rect(0f, yDaFaixa, largura, altura - yDaFaixa);
            Fundo(areaDaFaixa, ZappyVisual.Background);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharFaixaDoRanking(areaDaFaixa, terminou);
            else if (ZappyVisual.UsaCourtsideLive)
                InterfaceCourtsideLive.DesenharFaixaDoRanking(areaDaFaixa, terminou);
            else
                ZappyVisual.DrawPanel(areaDaFaixa, terminou ? ZappyVisual.Yellow : ZappyVisual.Brand);
            return areaDaFaixa;
        }

        private void DesenharRanking(float largura, float altura)
        {
            if (apresentacao == null)
                return;

            Rect faixa = DesenharFaixaDoRanking(largura, altura, terminou);
            var esteira = new EsteiraDoRanking(faixa);
            DesenharPrimeiroLugar(esteira.PrimeiroLugar);
            float subida = saidaDoRanking != null && eventos != null ? eventos.ProgressoDaSubida : 1f;
            if (ZappyVisual.UsaInterfaceComMoldura)
            {
                int visiveis = subida < 1f ? saidaDoRanking.antes.Length : Mathf.Min(CapacidadeDaEsteira, ranking.Count);
                float limite = visiveis == 0 ? faixa.xMax : esteira.Area.x + esteira.Celula(visiveis - 1).x;
                float esquerda = esteira.PrimeiroLugar.xMax + 18f;
                InterfaceComMoldura.DesenharRotuloDaFaixa(new Rect(esquerda, faixa.y, limite - esquerda - 16f, faixa.height));
            }
            if (subida < 1f)
            {
                DesenharSaidaDoRanking(esteira, saidaDoRanking, subida);
                return;
            }
            if (ranking.Count == 0)
                return;

            bool animando = inicioDaEntradaNoRanking.HasValue;
            float progresso = animando ? Mathf.Clamp01((Time.unscaledTime - inicioDaEntradaNoRanking.Value) / DuracaoDaEntradaNoRanking) : 1f;
            float t = Mathf.SmoothStep(0f, 1f, progresso);
            float descoloracaoFinal = apresentacao.descolorirEliminadas ? 1f : 0f;
            float descoloracaoDaEntrada = Mathf.SmoothStep(0f, descoloracaoFinal, progresso * 1.5f);
            int quantidadeAnterior = animando ? ranking.Count - entradasNaEsteira : ranking.Count;
            int primeiraVisivel = Mathf.Max(0, ranking.Count - CapacidadeDaEsteira);
            int primeiraAnterior = Mathf.Max(0, quantidadeAnterior - CapacidadeDaEsteira);
            int saemDaEsteira = primeiraVisivel - primeiraAnterior;
            float deslocamento = saemDaEsteira * (1f - t);
            Colocacao entradaEmDestaque = animando ? destaque : null;

            GUI.BeginGroup(esteira.Area);
            try
            {
                for (int i = primeiraVisivel - Mathf.CeilToInt(deslocamento); i < ranking.Count; i++)
                {
                    Colocacao entrada = ranking[i];
                    if (entrada == entradaEmDestaque)
                        continue;

                    float distanciaDaDireita = i - primeiraVisivel + deslocamento;
                    if (i >= quantidadeAnterior && saemDaEsteira == 0)
                        distanciaDaDireita += 1f - t;
                    Rect celula = esteira.Celula(distanciaDaDireita);
                    if (celula.x >= esteira.Area.width || celula.xMax <= 0f)
                        continue;
                    float descoloracao = i >= quantidadeAnterior ? descoloracaoDaEntrada : descoloracaoFinal;
                    Icone(entrada.participante, AreaDoIconeNoRanking(celula, entrada.participante), descoloracao: descoloracao);
                    DesenharRotuloDoRanking(celula, entrada.lugar, pequeno);
                }
            }
            finally
            {
                GUI.EndGroup();
            }

            if (entradaEmDestaque == null)
                return;

            Rect destino = AreaDoIconeNoRanking(esteira.Celula(ranking.Count - 1 - primeiraVisivel), entradaEmDestaque.participante);
            destino.position += esteira.Area.position;
            Rect origem = AreaDoDestaque(largura, altura);
            Icone(entradaEmDestaque.participante, new Rect(Mathf.Lerp(origem.x, destino.x, t), Mathf.Lerp(origem.y, destino.y, t),
                Mathf.Lerp(origem.width, destino.width, t), Mathf.Lerp(origem.height, destino.height, t)),
                descoloracao: descoloracaoDaEntrada);
        }

        private void DesenharSaidaDoRanking(EsteiraDoRanking esteira, SaidaDoRanking saida, float p)
        {
            float cinza = apresentacao.descolorirEliminadas ? 1f : 0f;
            const float fechamento = .84f;
            for (int d = 0; d < saida.antes.Length; d++)
            {
                Rect celula = esteira.Celula(d);
                celula.position += esteira.Area.position;
                int i = saida.indice[d];
                if (i < 0 && p >= fechamento) continue;
                Colocacao antiga = saida.antes[d];
                bool troca = i >= 0 && antiga.participante != saida.emOrdem[i];
                if (i < 0 || (troca && p < .08f))
                {
                    Rect fixa = AreaDoIconeNoRanking(celula, antiga.participante);
                    if (troca)
                    {
                        saida.origens[i] = default;
                        fixa = Redimensionar(fixa, 1f - Mathf.SmoothStep(0, 1, p / .08f));
                    }
                    if (fixa.height > 1f) Icone(antiga.participante, fixa, descoloracao: cinza);
                    DesenharRotuloDoRanking(celula, antiga.lugar, pequeno);
                    continue;
                }
                // A fotografia em voo será desenhada uma única vez, fora do recorte da faixa.
                Rect origem = AreaDoIconeNoRanking(celula, saida.emOrdem[i]);
                saida.origens[i] = troca ? Redimensionar(origem, Mathf.SmoothStep(0, 1, (p - .08f) / .08f)) : origem;
                if (p < .32f) DesenharRotuloDoRanking(celula, saida.lugar[d], pequeno);
            }

            // Nos últimos instantes do voo, fechar as lacunas sem prolongar a apresentação.
            if (p < fechamento) return;
            float ajuste = Mathf.SmoothStep(0, 1, (p - fechamento) / (1f - fechamento));
            int inicio = Mathf.Max(0, ranking.Count - CapacidadeDaEsteira);
            for (int j = inicio; j < ranking.Count; j++)
            {
                var atual = ranking[j];
                int anterior = -1;
                for (int d = 0; d < saida.antes.Length; d++)
                    if (saida.indice[d] < 0 && saida.antes[d].participante == atual.participante)
                    {
                        anterior = d;
                        break;
                    }
                float destino = j - inicio;
                Rect celula = esteira.Celula(anterior < 0 ? destino : Mathf.Lerp(anterior, destino, ajuste));
                celula.position += esteira.Area.position;
                Rect icone = AreaDoIconeNoRanking(celula, atual.participante);
                if (anterior < 0) icone = Redimensionar(icone, Mathf.SmoothStep(0, 1, (ajuste - .5f) * 2f));
                if (icone.height <= 1f) continue;
                Icone(atual.participante, icone, descoloracao: cinza);
                DesenharRotuloDoRanking(celula, atual.lugar, pequeno);
            }

            static Rect Redimensionar(Rect r, float fator)
            {
                var centro = r.center;
                r.size *= fator;
                r.center = centro;
                return r;
            }
        }

        private void DesenharPrimeiroLugar(Rect celula)
        {
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharPainel(celula, ZappyVisual.Brand, DouradoDoPrimeiroLugar);
            else
            {
                ZappyVisual.DrawClayChip(celula, DouradoDoPrimeiroLugar);
                ZappyVisual.DrawClayChip(new Rect(celula.x + 2f, celula.y + 2f, celula.width - 4f, celula.height - 4f), FundoDoPrimeiroLugar);
            }
            if (coroaEscolhida == null && coroaDoPrimeiroLugar == null)
                coroaDoPrimeiroLugar = CriarTexturaDaCoroa();

            const float margem = 4f;
            var interior = new Rect(celula.x + margem, celula.y + margem,
                celula.width - 2f * margem, celula.height - 2f * margem);
            float altura = interior.height - AlturaDaColocacaoNoRanking;
            float ladoDaCoroa = Mathf.Min(interior.width, altura * 0.72f);
            var areaDaCoroa = new Rect(interior.center.x - ladoDaCoroa * 0.5f, interior.y + (altura - ladoDaCoroa) * 0.5f,
                ladoDaCoroa, ladoDaCoroa);
            if (terminou && destaque != null)
            {
                const float espaco = 2f;
                float alturaDaCoroa = Mathf.Min(16f, altura * 0.28f);
                float larguraDaCoroa = Mathf.Min(interior.width, alturaDaCoroa * 2f);
                areaDaCoroa = new Rect(interior.center.x - larguraDaCoroa * 0.5f, interior.y, larguraDaCoroa, alturaDaCoroa);
                float ladoDoRetrato = Mathf.Min(interior.width, altura - alturaDaCoroa - 2f * espaco);
                var retrato = new Rect(interior.center.x - ladoDoRetrato * 0.5f, areaDaCoroa.yMax + espaco, ladoDoRetrato, ladoDoRetrato);
                Icone(destaque.participante, retrato, corDestaque: DouradoDoPrimeiroLugar);
            }

            Color anterior = GUI.color;
            GUI.color = coroaEscolhida != null ? Color.white : DouradoDoPrimeiroLugar;
            GUI.DrawTexture(areaDaCoroa, coroaEscolhida != null ? coroaEscolhida : coroaDoPrimeiroLugar, ScaleMode.ScaleToFit, true);
            GUI.color = anterior;
            DesenharRotuloDoRanking(interior, 1, colocacaoDaVencedora);
        }

        private void DesenharRotuloDoRanking(Rect celula, int lugar, GUIStyle estilo)
        {
            var area = new Rect(celula.x, celula.yMax - AlturaDaColocacaoNoRanking, celula.width, AlturaDaColocacaoNoRanking);
            string colocacao = FormatarColocacao(lugar);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharColocacao(area, lugar, colocacao, estilo);
            else if (ZappyVisual.UsaCourtsideLive)
                InterfaceCourtsideLive.DesenharColocacao(area, lugar, colocacao, estilo);
            else
                GUI.Label(area, colocacao, estilo);
        }

        private static Rect AreaDoIconeNoRanking(Rect celula, ParticipanteDoTorneio participante)
        {
            float tamanho = celula.height - AlturaDaColocacaoNoRanking;
            float largura = participante.Foto != null ? tamanho : Mathf.Max(24f, tamanho);
            return new Rect(celula.center.x - largura * 0.5f, celula.y, largura, tamanho);
        }

        private string FormatarColocacao(int lugar)
        {
            if (!textosEmIngles)
                return $"{lugar}º";

            int final = lugar % 100;
            string sufixo = "th";
            if (final < 11 || final > 13)
            {
                sufixo = (lugar % 10) switch
                {
                    1 => "st",
                    2 => "nd",
                    3 => "rd",
                    _ => "th"
                };
            }
            return $"{lugar}{sufixo}";
        }

        private void Icone(ParticipanteDoTorneio participante, Rect area, bool mostrarNumero = true, Color? corDestaque = null,
            float descoloracao = 0f)
        {
            if (participante.Foto != null)
            {
                float diametro = Mathf.Min(area.width, area.height);
                Vector2 centro = area.center;
                float tamanhoDaFoto = diametro * ProporcaoDoRetrato;
                var areaDaFoto = new Rect(centro.x - tamanhoDaFoto * 0.5f, centro.y - tamanhoDaFoto * 0.5f,
                    tamanhoDaFoto, tamanhoDaFoto);
                var areaDoContorno = new Rect(centro.x - diametro * 0.5f, centro.y - diametro * 0.5f, diametro, diametro);
                Texture imagem = participante.Foto.texture;
                if (descoloracao > 0f && Event.current.type == EventType.Repaint)
                {
                    retratosDasEliminadas ??= new RetratosDasEliminadas();
                    imagem = retratosDasEliminadas.Obter(participante.Foto.texture, descoloracao);
                }
                Color corAnterior = GUI.color;
                GUI.color = Color.white;
                GUI.DrawTexture(areaDaFoto, imagem, ScaleMode.ScaleToFit, true);
                if (ZappyVisual.UsaCourtsideLive)
                    InterfaceCourtsideLive.DesenharAro(areaDoContorno,
                        RetratosDasEliminadas.Descolorir(corDestaque ?? InterfaceCourtsideLive.Ciano, descoloracao));
                else
                {
                    Color contorno = corDestaque ?? (ZappyVisual.UsaInterfaceComMoldura
                        ? InterfaceComMoldura.CorDoAroDoRetrato : apresentacao.CorDoContorno);
                    GUI.color = RetratosDasEliminadas.Descolorir(contorno, descoloracao);
                    GUI.DrawTexture(areaDoContorno, contornoDosIcones, ScaleMode.ScaleToFit, true);
                }
                GUI.color = corAnterior;
                return;
            }

            if (!mostrarNumero)
            {
                Color corAnterior = GUI.color;
                GUI.color = participante.Cor;
                GUI.DrawTexture(area, TexturaDaBolinhaDaAbertura(), ScaleMode.ScaleToFit, true);
                GUI.color = corAnterior;
                return;
            }

            Color fundoDaBolinha = RetratosDasEliminadas.Descolorir(corDestaque ?? participante.Cor, descoloracao);
            ZappyVisual.DrawClayChip(area, fundoDaBolinha);
            GUIStyle estilo = area.height >= 60f ? numeroGrande : area.height >= 23f ? numero : pequeno;
            Color anterior = GUI.contentColor;
            Color corDoNumero = PaletaDeCores.TelasOriginais.fundoDoRanking;
            GUI.contentColor = ZappyVisual.UsaInterfaceComMoldura ? AnimacaoDaVitoria.TextoLegivel(fundoDaBolinha, corDoNumero) : corDoNumero;
            GUI.Label(area, participante.Numero.ToString("00"), estilo);
            GUI.contentColor = anterior;
        }

        private static GUIStyle Estilo(Font fonte, int tamanho, Color cor, TextAnchor alinhamento = TextAnchor.MiddleCenter)
        {
            GUIStyle estilo = ZappyVisual.Style(GUI.skin.label, fonte, tamanho, cor, alinhamento);
            if (fonte == null)
                estilo.fontStyle = FontStyle.Bold;
            estilo.padding = new RectOffset(0, 0, 0, 0);
            estilo.clipping = TextClipping.Clip;
            return estilo;
        }

        private static void Fundo(Rect area, Color cor)
        {
            Color anterior = GUI.color;
            GUI.color = cor;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = anterior;
        }
    }
}
