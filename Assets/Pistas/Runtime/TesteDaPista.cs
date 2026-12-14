using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    public sealed class TesteDaPista : MonoBehaviour
    {
        public const int MaximoDeBolinhas = 100;

        [SerializeField] private Bolinha modelo;
        [SerializeField, Tooltip("Arraste a largada da Hierarchy, dentro da cena.")]
        private Transform largada;
        [SerializeField, Tooltip("Centro único para onde voltam as bolinhas. Deixe vazio para usar a formação.")]
        private Transform pontoDeRenascimento;
        [SerializeField, Range(1, MaximoDeBolinhas)] private int quantidade = 16;
        [SerializeField, Range(0, MaximoDeBolinhas - 1), Tooltip("Quantas bolinhas ficam de fora neste quadro. Zero mantém o teste livre.")]
        private int eliminacoesPorQuadro;
        [SerializeField, Range(1, 32)] private int colunas = 12;
        [SerializeField, Min(0.46f)] private float espacoEntreBolinhas = 0.52f;
        [SerializeField] private int semente = 42;
        [SerializeField] private bool mostrarPainel = true;
        [SerializeField, Tooltip("Usa o lugar inicial da bolinha no retorno. Desmarcado, sorteia outro lugar da formação.")]
        private bool renascerNoLugarOriginal;
        [SerializeField, Min(0f), Tooltip("Variação lateral máxima com Renascer No Lugar Original marcado.")]
        private float dispersaoNoRetorno;
        [SerializeField, Min(0f), Tooltip("Segundos até uma bolinha parada voltar à largada. Zero desativa.")]
        private float retornoSeParada;
        [SerializeField, Tooltip("Desliga a contenção automática em quadros que precisam de um percurso aberto.")]
        private bool permitirSaidaDaArena;
        [SerializeField, Tooltip("Esconde os círculos da largada e o brilho no ponto de renascimento.")]
        private bool ocultarIndicadorDaLargada;

        private static readonly Color[] Cores =
        {
            new Color32(255, 193, 99, 255),
            new Color32(126, 230, 198, 255),
            new Color32(125, 181, 255, 255),
            new Color32(255, 131, 160, 255),
            new Color32(193, 163, 255, 255)
        };

        private readonly HashSet<Chegada> pontosVerdes = new HashSet<Chegada>();
        private readonly HashSet<Chegada> chegadasOriginais = new HashSet<Chegada>();
        private readonly List<Bolinha> chegadasPendentes = new List<Bolinha>();
        private readonly List<Bolinha> largadasPendentes = new List<Bolinha>();
        private readonly List<Bolinha> retornosPendentes = new List<Bolinha>();
        private readonly Dictionary<Bolinha, Vector3> toquesNoAmarelo = new Dictionary<Bolinha, Vector3>();
        private readonly EspacoDaLargada espacoDaLargada = new EspacoDaLargada();
        private readonly float[] desviosDaLargada = new float[MaximoDeBolinhas];
        private readonly Vector3[] posicoesDaLargadaCompacta = new Vector3[MaximoDeBolinhas];
        private System.Random sorteioDeLargada;
        private LargadaPredefinida presetDeLargada;
        private LargadaCompacta largadaCompacta;
        private float diametroDaFormacao;
        private bool temFormacaoCompacta;
        private IndicadorDaLargada indicadorDaLargada;
        private EfeitosDosPontos efeitosDosPontos;
        private readonly HashSet<Bolinha> emPista = new HashSet<Bolinha>();
        private readonly List<ParticipanteDoTorneio> classificados = new List<ParticipanteDoTorneio>();
        private readonly Dictionary<ParticipanteDoTorneio, double> distanciasDasEliminadas =
            new Dictionary<ParticipanteDoTorneio, double>();
        private bool emTorneio;
        private bool corridaDeRetorno;
        private bool aguardandoLargada;
        private bool enchendoAntesDaLargada;
        private bool temLimitesDaArena;
        private Rect limitesDaArena;
        private Rect areaDeLargada;
        private float ajusteDaLargada;
        private int total;
        private int chegaram;
        private int vagas;
        private float inicio;
        private float? inicioRealDaCorrida;
        private float tempoFinal;
        private float proximaTentativaDaLargada;
        private bool avisouSobreBloqueio;
        private GUIStyle titulo;
        private PaletaNaPista paletaDoTeste;
        private Torneio.Apresentacao apresentacaoDoTeste;
        private string corDaContagem;
        private GUIStyle detalhe;
        private GUIStyle placar;
        private GUIStyle medidaDoPlacar;
        private GUIStyle painel;
        private GUIStyle botao;
        private const float DuracaoDaAparicaoDoRenascimento = 0.25f;
        private SpriteRenderer marcadorDoRenascimento;
        private bool marcadorOriginalOculto;
        private bool revelouMarcador;
        private float? inicioDaAparicaoDoRenascimento;
        private float opacidadeOriginalDoMarcador;

        public bool Configurada => modelo != null && largada != null && isActiveAndEnabled;
        public bool RodadaConcluida => total > 0 && chegaram >= vagas;
        public float TempoDaRodada
        {
            get
            {
                if (aguardandoLargada)
                    return 0f;
                return RodadaConcluida ? tempoFinal : Time.time - inicio;
            }
        }
        public bool RodadaIniciada => total > 0;
        // Ao desacelerar, as ondas e o contato das bolhas com a superfície seguem
        // a simulação, sem salto de fase entre o enchimento e a largada.
        internal float RelogioDoAmbiente => inicioRealDaCorrida is float origem
            ? origem + (Time.time - inicio) : Time.unscaledTime;
        public int Classificadas => chegaram;
        public int Vagas => vagas;
        public IReadOnlyList<ParticipanteDoTorneio> Classificados => classificados;
        public IEnumerable<Bolinha> BolinhasEmPista => emPista;
        internal double DistanciaDaSaida(ParticipanteDoTorneio participante) =>
            distanciasDasEliminadas.TryGetValue(participante, out double distancia) ? distancia : double.PositiveInfinity;
        internal Transform TransformDaLargada => largada;
        public SpriteRenderer VisualDoRenascimento => pontoDeRenascimento != null
            ? pontoDeRenascimento.GetComponentInChildren<SpriteRenderer>(true)
            : null;

        private void OnEnable()
        {
            if (Application.isPlaying && Configurada)
                OcultarMarcadorDoRenascimento();
        }

        private void OcultarMarcadorDoRenascimento()
        {
            RestaurarMarcadorDoRenascimento();
            marcadorDoRenascimento = VisualDoRenascimento;
            if (marcadorDoRenascimento == null)
                return;

            marcadorOriginalOculto = marcadorDoRenascimento.forceRenderingOff;
            marcadorDoRenascimento.forceRenderingOff = true;
        }

        private void RevelarMarcadorDoRenascimento()
        {
            if (revelouMarcador || marcadorDoRenascimento == null || marcadorOriginalOculto)
                return;

            revelouMarcador = true;
            opacidadeOriginalDoMarcador = marcadorDoRenascimento.color.a;
            inicioDaAparicaoDoRenascimento = Time.time;
            DefinirOpacidadeDoMarcador(0f);
            marcadorDoRenascimento.forceRenderingOff = false;
        }

        private void Update()
        {
            if (enchendoAntesDaLargada)
                SoltarLargada();

            if (inicioDaAparicaoDoRenascimento is not float inicioDaAparicao || marcadorDoRenascimento == null)
                return;

            float progresso = Mathf.Clamp01((Time.time - inicioDaAparicao) / DuracaoDaAparicaoDoRenascimento);
            DefinirOpacidadeDoMarcador(Mathf.SmoothStep(0f, opacidadeOriginalDoMarcador, progresso));
            if (progresso >= 1f)
                inicioDaAparicaoDoRenascimento = null;
        }

        private void DefinirOpacidadeDoMarcador(float opacidade)
        {
            Color cor = marcadorDoRenascimento.color;
            cor.a = opacidade;
            marcadorDoRenascimento.color = cor;
        }

        private void RestaurarMarcadorDoRenascimento()
        {
            if (marcadorDoRenascimento != null)
            {
                if (inicioDaAparicaoDoRenascimento.HasValue)
                    DefinirOpacidadeDoMarcador(opacidadeOriginalDoMarcador);
                marcadorDoRenascimento.forceRenderingOff = marcadorOriginalOculto;
            }
            marcadorDoRenascimento = null;
            inicioDaAparicaoDoRenascimento = null;
            revelouMarcador = false;
        }

        public void UsarApresentacaoNoTeste(Torneio.Apresentacao apresentacao)
        {
            if (!Application.isPlaying || Torneio.EmExecucao || apresentacao == null || apresentacaoDoTeste != null)
                return;

            apresentacaoDoTeste = apresentacao;
            Camera camera = Camera.main;
            ZappyVisual.DefinirPaleta(apresentacao.paleta);
            if (apresentacao.paleta != null)
            {
                paletaDoTeste = new PaletaNaPista(apresentacao.paleta.Pista);
                paletaDoTeste.Aplicar(gameObject.scene, this, camera);
            }
            SpriteRenderer renascimento = VisualDoRenascimento;
            if (renascimento != null)
                renascimento.color = ZappyVisual.CorDoRenascimento(apresentacao.CorDoContorno);
            indicadorDaLargada?.AtualizarCorDosMarcadores();
            titulo = null;

            if (RodadaIniciada)
                apresentacao.PrepararCameraDaPista(camera, gameObject.scene);
        }

        private void OnDestroy()
        {
            if (apresentacaoDoTeste == null)
                return;
            paletaDoTeste?.Descartar();
            ZappyVisual.DefinirPaleta(null);
        }
        public bool EmEnsaio { get; private set; }

        public void IniciarEnsaio(int tamanho, int tentativa)
        {
            EmEnsaio = true;
            Largar(tamanho, unchecked(semente + tentativa));
        }

        public void IniciarRodada(IReadOnlyList<ParticipanteDoTorneio> participantes, int eliminacoes, int sementeDaRodada,
            bool aguardarLargada = false)
        {
            IniciarRodada(participantes, eliminacoes, sementeDaRodada, aguardarLargada, null);
        }

        internal void IniciarRodada(IReadOnlyList<ParticipanteDoTorneio> participantes, int eliminacoes, int sementeDaRodada,
            bool aguardarLargada, System.Action prepararCamera, bool repescagem = false)
        {
            emTorneio = true;
            corridaDeRetorno = repescagem;
            Largar(participantes.Count, sementeDaRodada, participantes, eliminacoes, aguardarLargada, prepararCamera);
        }

        public void SoltarLargada()
        {
            if (!aguardandoLargada)
                return;

            // O torneio só pede a largada depois da apresentação. O Play livre usa a mesma saída.
            enchendoAntesDaLargada = TryGetComponent(out ArenaWater ambiente) && ambiente.AguardarEnchimento();
            if (enchendoAntesDaLargada)
                return;

            inicio = Time.time;
            aguardandoLargada = false;
            Physics2D.SyncTransforms();
            PrepararFormacaoCompacta();
            float escalaAnterior = Time.timeScale;
            LargadaLiberada?.Invoke();
            if (Time.timeScale != escalaAnterior)
                inicioRealDaCorrida = Time.unscaledTime;
            SoltarBolinhasPendentes();
            proximaTentativaDaLargada = inicio + 0.1f;
        }

        public bool ChegadaFechada => total > vagas && chegaram >= vagas;
        internal event System.Action LargadaLiberada;
        public event System.Action<bool> EstadoDaChegadaMudou;
        // Extensão local de ambiente. Sem assinantes, o fluxo da pista permanece o mesmo.
        internal bool AmbienteFireAtivo { get; set; }
        internal event System.Action DepoisDasChegadas;
        internal event System.Action<Bolinha, bool> ChegadaConfirmada;
        internal event System.Action<Bolinha> Recolocada;
        internal int SementeDaRodada { get; private set; }

        internal void SuspenderParaRenascimento(Bolinha bolinha)
        {
            if (!emPista.Contains(bolinha) || RodadaConcluida) return;
            retornosPendentes.Remove(bolinha);
            toquesNoAmarelo.Remove(bolinha);
            GuardarBolinha(bolinha);
        }

        public void Configurar(Bolinha prefab, Transform pontoDeLargada)
        {
            modelo = prefab;
            largada = pontoDeLargada;
        }

        internal float DiametroDoModelo()
        {
            if (modelo == null || !modelo.TryGetComponent(out CircleCollider2D circulo))
                return 0f;

            Vector3 escala = modelo.transform.localScale;
            Vector3 escalaDaPista = transform.lossyScale;
            return 2f * circulo.radius * Mathf.Max(
                Mathf.Abs(escala.x * escalaDaPista.x), Mathf.Abs(escala.y * escalaDaPista.y));
        }

        private void Start()
        {
            EmEnsaio = false;
            if (!Torneio.EmExecucao)
                Largar(quantidade, semente, prepararCamera: () =>
                    apresentacaoDoTeste?.PrepararCameraDaPista(Camera.main, gameObject.scene));
        }

        private void Largar()
        {
            Largar(quantidade, semente);
        }

        private void Largar(int tamanho, int sementeDaRodada,
            IReadOnlyList<ParticipanteDoTorneio> participantes = null, int? eliminacoes = null,
            bool aguardarLargada = false, System.Action prepararCamera = null)
        {
            if (!Configurada)
                return;

            foreach (Bolinha antiga in emPista)
            {
                if (antiga == null)
                    continue;

                antiga.gameObject.SetActive(false);
                Destroy(antiga.gameObject);
            }
            emPista.Clear();
            OcultarMarcadorDoRenascimento();
            largadasPendentes.Clear();
            retornosPendentes.Clear();
            toquesNoAmarelo.Clear();
            chegadasPendentes.Clear();
            classificados.Clear();
            distanciasDasEliminadas.Clear();
            if (efeitosDosPontos != null)
                efeitosDosPontos.Limpar();

            foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
                foreach (BlocoQuebravel bloco in raiz.GetComponentsInChildren<BlocoQuebravel>())
                    if (bloco.isActiveAndEnabled)
                        bloco.Restaurar();

            total = Mathf.Clamp(tamanho, 1, MaximoDeBolinhas);
            vagas = total - Mathf.Clamp(eliminacoes ?? eliminacoesPorQuadro, 0, total - 1);
            chegaram = 0;
            tempoFinal = 0f;
            avisouSobreBloqueio = false;
            enchendoAntesDaLargada = false;
            aguardandoLargada = true;
            inicioRealDaCorrida = null;
            inicio = Time.time;
            EstadoDaChegadaMudou?.Invoke(false);
            SementeDaRodada = sementeDaRodada;
            sorteioDeLargada = new System.Random(sementeDaRodada);
            largada.TryGetComponent(out largadaCompacta);
            temFormacaoCompacta = false;
            diametroDaFormacao = largadaCompacta != null ? DiametroDoModelo() : 0f;
            presetDeLargada = largada.TryGetComponent(out LargadaPredefinida preset) && preset.TemGruposValidos()
                ? preset : null;
            PrepararContencao();
            PrepararIndicadorDaLargada();
            for (int indice = 0; indice < total; indice++)
            {
                desviosDaLargada[indice] = SortearDesvioNaLargada();
                Bolinha nova = Instantiate(modelo, PosicaoInicial(indice), Quaternion.identity, transform);
                nova.IndiceDaLargada = indice;
                if (participantes == null)
                    nova.Preparar(Cores[indice % Cores.Length]);
                else
                    nova.Preparar(participantes[indice]);
                nova.Corpo.simulated = false;
                emPista.Add(nova);
                largadasPendentes.Add(nova);
            }

            if (largadaCompacta != null)
            {
                prepararCamera?.Invoke();
                if (aguardarLargada)
                {
                    Physics2D.SyncTransforms();
                    PrepararFormacaoCompacta();
                    if (!temFormacaoCompacta)
                        AtualizarBolinhasNaEspera();
                }
            }
            if (!aguardarLargada)
                SoltarLargada();
            if (largadaCompacta == null)
                prepararCamera?.Invoke();
        }

        private void PrepararFormacaoCompacta()
        {
            if (largadaCompacta == null)
                return;

            Bolinha modeloDaRodada = largadasPendentes.Find(bolinha => bolinha != null);
            if (modeloDaRodada == null)
                return;

            EspacoDaLargada.Consulta consulta = espacoDaLargada.Consultar(modeloDaRodada.Circulo);
            float diametro = 2f * consulta.RaioDoColisor;
            Rect? areaDaFormacao = ObterAreaDaFormacao(consulta);
            if (temFormacaoCompacta && Mathf.Approximately(diametroDaFormacao, diametro) &&
                LargadaCompacta.FormacaoLivre(posicoesDaLargadaCompacta, total, areaDaFormacao, consulta))
                return;

            Rect? areaDaArena = temLimitesDaArena ? areaDeLargada : (Rect?)null;
            LargadaCompacta.Formacao referencia = largadaCompacta.CalcularFormacao(diametro, areaDaArena);
            if (!largadaCompacta.TentarFormar(total, diametro, areaDaFormacao, referencia, consulta, posicoesDaLargadaCompacta))
                return;

            diametroDaFormacao = diametro;
            temFormacaoCompacta = true;
            foreach (Bolinha bolinha in largadasPendentes)
            {
                if (bolinha == null)
                    continue;

                bolinha.transform.position = posicoesDaLargadaCompacta[bolinha.IndiceDaLargada];
                if (!bolinha.gameObject.activeSelf)
                    bolinha.gameObject.SetActive(true);
            }
        }

        private Rect? ObterAreaDaFormacao(EspacoDaLargada.Consulta consulta)
        {
            Rect? area = temLimitesDaArena ? areaDeLargada : (Rect?)null;
            Camera camera = Camera.main;
            if (camera == null || camera.gameObject.scene != gameObject.scene || !camera.orthographic ||
                Mathf.Abs(camera.transform.right.x) < 0.99999f || Mathf.Abs(camera.transform.up.y) < 0.99999f)
                return area;

            // Usa a projeção já preparada para o quadro no plano 2D da largada.
            float profundidade = camera.WorldToViewportPoint(largada.position).z;
            Vector3 a = camera.ViewportToWorldPoint(new Vector3(0f, 0f, profundidade));
            Vector3 b = camera.ViewportToWorldPoint(new Vector3(1f, 1f, profundidade));
            float raio = consulta.Raio;
            Vector2 deslocamento = consulta.Deslocamento;
            Rect visivel = Rect.MinMaxRect(
                Mathf.Min(a.x, b.x) + raio - Mathf.Min(0f, deslocamento.x),
                Mathf.Min(a.y, b.y) + raio - Mathf.Min(0f, deslocamento.y),
                Mathf.Max(a.x, b.x) - raio - Mathf.Max(0f, deslocamento.x),
                Mathf.Max(a.y, b.y) - raio - Mathf.Max(0f, deslocamento.y));
            return area.HasValue ? LargadaCompacta.Intersecao(area.Value, visivel) : visivel;
        }

        private void SoltarBolinhasPendentes()
        {
            // Primeiro reserva os lugares livres do desenho da largada.
            TentarSoltarBolinhasPendentes(procurarAlternativa: false);
            TentarSoltarBolinhasPendentes(procurarAlternativa: true);
        }

        private void TentarSoltarBolinhasPendentes(bool procurarAlternativa)
        {
            int pendentes = 0;
            for (int i = 0; i < largadasPendentes.Count; i++)
            {
                Bolinha bolinha = largadasPendentes[i];
                if (bolinha == null)
                    continue;

                int indice = bolinha.IndiceDaLargada;
                Vector3 preferida = largada != null ? PosicaoInicial(indice) : bolinha.transform.position;
                if (!TentarSoltarBolinha(bolinha, preferida, indice, null, out _, procurarAlternativa))
                    largadasPendentes[pendentes++] = bolinha;
            }
            largadasPendentes.RemoveRange(pendentes, largadasPendentes.Count - pendentes);
        }

        private bool TentarSoltarBolinha(Bolinha bolinha, Vector3 preferida, int indice, Vector2? evitar,
            out Vector3 destino, bool procurarAlternativa = true, bool pontoUnico = false, bool exigirLivre = false)
        {
            Rect? area = temLimitesDaArena ? (pontoUnico ? limitesDaArena : areaDeLargada) : (Rect?)null;
            Rigidbody2D corpo = bolinha.Corpo;
            if (!espacoDaLargada.TentarEncontrar(bolinha.Circulo, preferida, espacoEntreBolinhas, area, evitar,
                    out destino, procurarAlternativa, pontoUnico, exigirLivre))
            {
                if (!procurarAlternativa)
                    return false;

                GuardarBolinha(bolinha);
                if (!pontoUnico && !avisouSobreBloqueio)
                {
                    Debug.LogWarning("Uma bolinha está esperando espaço livre na largada. Confira os obstáculos perto da formação.", this);
                    avisouSobreBloqueio = true;
                }
                return false;
            }

            corpo.simulated = false;
            bolinha.transform.SetPositionAndRotation(destino, Quaternion.identity);
            corpo.position = destino;
            corpo.rotation = 0f;
            bolinha.gameObject.SetActive(true);
            corpo.simulated = true;
            corpo.angularVelocity = 0f;
            corpo.linearVelocity = !pontoUnico && presetDeLargada != null
                ? presetDeLargada.ObterVelocidadeInicial(indice)
                : Vector2.zero;
            corpo.WakeUp();
            bolinha.PosicaoDaUltimaMovimentacao = destino;
            bolinha.InstanteDaUltimaMovimentacao = Time.time;
            return true;
        }

        private static void GuardarBolinha(Bolinha bolinha)
        {
            if (bolinha.Corpo.simulated)
                bolinha.Corpo.simulated = false;
            if (bolinha.gameObject.activeSelf)
                bolinha.gameObject.SetActive(false);
        }

        private void PrepararIndicadorDaLargada()
        {
            if (indicadorDaLargada == null)
            {
                if (ocultarIndicadorDaLargada)
                    return;

                var objeto = new GameObject("Indicador da largada") { layer = gameObject.layer };
                objeto.transform.SetParent(transform, true);
                indicadorDaLargada = objeto.AddComponent<IndicadorDaLargada>();
            }
            indicadorDaLargada.Preparar(total, largadaCompacta != null ? diametroDaFormacao : 0f);
        }

        private void AtualizarBolinhasNaEspera()
        {
            Rect? area = temLimitesDaArena ? areaDeLargada : (Rect?)null;
            foreach (Bolinha bolinha in largadasPendentes)
            {
                if (bolinha == null)
                    continue;

                Vector3 preferida = PosicaoInicial(bolinha.IndiceDaLargada);
                bool visivelNaLargada = espacoDaLargada.TentarEncontrar(bolinha.Circulo, preferida, espacoEntreBolinhas,
                    area, null, out _, procurarAlternativa: false);
                bolinha.transform.position = preferida;
                if (bolinha.gameObject.activeSelf != visivelNaLargada)
                    bolinha.gameObject.SetActive(visivelNaLargada);
            }
        }

        private void LateUpdate()
        {
            if (aguardandoLargada && largada != null && !temFormacaoCompacta)
            {
                Physics2D.SyncTransforms();
                AtualizarBolinhasNaEspera();
            }

            bool visivel = RodadaIniciada && largada != null && !ocultarIndicadorDaLargada;
            if (visivel && indicadorDaLargada == null)
                PrepararIndicadorDaLargada();
            if (indicadorDaLargada == null)
                return;

            GameObject visual = indicadorDaLargada.gameObject;
            if (visual.activeSelf != visivel)
                visual.SetActive(visivel);
            if (!visivel)
                return;

            for (int indice = 0; indice < total; indice++)
                indicadorDaLargada.Atualizar(indice, CentroNaLargada(indice));
        }

        private void OnDisable()
        {
            RestaurarMarcadorDoRenascimento();
            if (gameObject.activeInHierarchy && indicadorDaLargada != null)
                indicadorDaLargada.gameObject.SetActive(false);
            if (efeitosDosPontos != null)
                efeitosDosPontos.Limpar();
        }

        internal bool TemPontosVerdes => pontosVerdes.Count > 0;

        internal void RegistrarSaida(Chegada ponto, bool chegadaOriginal, bool ativo)
        {
            HashSet<Chegada> saidas = chegadaOriginal ? chegadasOriginais : pontosVerdes;
            if (ativo)
                saidas.Add(ponto);
            else
                saidas.Remove(ponto);
        }

        internal void PedirChegada(Bolinha bolinha)
        {
            if (!aguardandoLargada && !RodadaConcluida && emPista.Contains(bolinha) && !chegadasPendentes.Contains(bolinha))
                chegadasPendentes.Add(bolinha);
        }

        internal void PedirRetorno(Bolinha bolinha, bool bateuNoAmarelo = false)
        {
            if (aguardandoLargada || RodadaConcluida || !emPista.Contains(bolinha))
                return;

            if (bateuNoAmarelo && !toquesNoAmarelo.ContainsKey(bolinha))
                toquesNoAmarelo.Add(bolinha, PosicaoDaBolinha(bolinha));
            if (!retornosPendentes.Contains(bolinha))
                retornosPendentes.Add(bolinha);
        }

        private void FixedUpdate()
        {
            if (aguardandoLargada)
                return;

            // Triggers do mesmo passo chegam em ordem indefinida. O amarelo tem prioridade.
            foreach (Bolinha bolinha in chegadasPendentes)
                if (bolinha != null && !retornosPendentes.Contains(bolinha))
                    RegistrarChegada(bolinha);
            chegadasPendentes.Clear();

            if (RodadaConcluida || largada == null)
            {
                largadasPendentes.Clear();
                retornosPendentes.Clear();
                toquesNoAmarelo.Clear();
                return;
            }

            DepoisDasChegadas?.Invoke();
            if (temLimitesDaArena || retornoSeParada > 0f)
                AgendarRetornosAutomaticos();

            bool tentarBloqueadas = Time.time >= proximaTentativaDaLargada;
            bool soltarPendentes = tentarBloqueadas && largadasPendentes.Count != 0;
            if (!soltarPendentes && retornosPendentes.Count == 0)
                return;

            Physics2D.SyncTransforms();
            if (tentarBloqueadas)
                proximaTentativaDaLargada = Time.time + 0.1f;
            if (soltarPendentes)
                SoltarBolinhasPendentes();
            ProcessarRetornos(tentarBloqueadas);
        }

        private void ProcessarRetornos(bool tentarBloqueadas)
        {
            int pendentes = 0;
            int? deslocamentoDosRetornos = null;
            bool pontoUnico = pontoDeRenascimento != null && pontoDeRenascimento.gameObject.activeInHierarchy;
            bool tentouNoPonto = false;
            for (int i = 0; i < retornosPendentes.Count; i++)
            {
                Bolinha bolinha = retornosPendentes[i];
                if (bolinha == null || !emPista.Contains(bolinha))
                {
                    if (!ReferenceEquals(bolinha, null))
                        toquesNoAmarelo.Remove(bolinha);
                    continue;
                }
                if (pontoUnico ? tentouNoPonto : !bolinha.Corpo.simulated && !tentarBloqueadas)
                {
                    if (pontoUnico)
                        GuardarBolinha(bolinha);
                    retornosPendentes[pendentes++] = bolinha;
                    continue;
                }

                int lugarOriginal = bolinha.IndiceDaLargada;
                int lugarDoRetorno = lugarOriginal;
                Vector3 preferida;
                Vector2? evitar = null;
                if (pontoUnico)
                {
                    tentouNoPonto = true;
                    preferida = pontoDeRenascimento.position;
                }
                else
                {
                    // O mesmo deslocamento distribui os retornos deste passo entre índices diferentes.
                    deslocamentoDosRetornos ??= !renascerNoLugarOriginal && total > 1
                        ? sorteioDeLargada.Next(1, total)
                        : 0;
                    lugarDoRetorno = EscolherLugarDoRetorno(lugarOriginal, deslocamentoDosRetornos.Value);
                    preferida = renascerNoLugarOriginal
                        ? PosicaoNoRetornoOriginal(lugarOriginal)
                        : CentroNaLargada(lugarDoRetorno);
                    if (deslocamentoDosRetornos.Value != 0)
                        evitar = (Vector2)CentroNaLargada(lugarOriginal);
                }

                if (!TentarSoltarBolinha(bolinha, preferida, lugarDoRetorno, evitar, out Vector3 destino, pontoUnico: pontoUnico,
                        exigirLivre: AmbienteFireAtivo && !bolinha.Corpo.simulated))
                {
                    retornosPendentes[pendentes++] = bolinha;
                    continue;
                }

                Recolocada?.Invoke(bolinha);
                if (pontoUnico)
                    RevelarMarcadorDoRenascimento();
                else if (indicadorDaLargada != null && !ocultarIndicadorDaLargada)
                    indicadorDaLargada.MostrarRetorno(lugarOriginal, destino);
                if (toquesNoAmarelo.Remove(bolinha, out Vector3 origem))
                    MostrarPulsoDoPonto(lugarOriginal, origem, retorno: true);
            }
            retornosPendentes.RemoveRange(pendentes, retornosPendentes.Count - pendentes);
        }

        private static Vector3 PosicaoDaBolinha(Bolinha bolinha)
        {
            Vector2 posicao = bolinha.Corpo.position;
            return new Vector3(posicao.x, posicao.y, bolinha.transform.position.z);
        }

        private void MostrarPulsoDoPonto(int indice, Vector3 origem, bool retorno)
        {
            if (efeitosDosPontos == null)
            {
                var objeto = new GameObject("Efeitos dos pontos") { layer = gameObject.layer };
                objeto.transform.SetParent(transform, false);
                efeitosDosPontos = objeto.AddComponent<EfeitosDosPontos>();
            }
            efeitosDosPontos.Mostrar(indice, origem, retorno);
        }

        private int EscolherLugarDoRetorno(int original, int deslocamento)
        {
            if (deslocamento == 0)
                return original;

            Vector2 centroOriginal = CentroNaLargada(original);
            int candidato = (original + deslocamento) % total;
            // A contenção pode colocar mais de um índice no mesmo ponto perto das paredes.
            for (int tentativa = 0; tentativa < total - 1; tentativa++)
            {
                if ((Vector2)CentroNaLargada(candidato) != centroOriginal)
                    return candidato;

                candidato = (candidato + 1) % total;
                if (candidato == original)
                    candidato = (candidato + 1) % total;
            }
            return original;
        }

        private Vector3 PosicaoNoRetornoOriginal(int indice)
        {
            float desvio = dispersaoNoRetorno > 0f
                ? ((float)sorteioDeLargada.NextDouble() * 2f - 1f) * dispersaoNoRetorno
                : 0f;
            return PosicaoNaLargada(indice, desvio);
        }

        private void AgendarRetornosAutomaticos()
        {
            float agora = Time.time;
            foreach (Bolinha bolinha in emPista)
            {
                if (bolinha == null || !bolinha.Corpo.simulated)
                    continue;

                Vector2 posicao = bolinha.Corpo.position;
                if (temLimitesDaArena && !limitesDaArena.Contains(posicao))
                {
                    PedirRetorno(bolinha);
                    continue;
                }
                if (retornoSeParada <= 0f)
                    continue;

                if ((posicao - bolinha.PosicaoDaUltimaMovimentacao).sqrMagnitude >= 0.04f)
                {
                    bolinha.PosicaoDaUltimaMovimentacao = posicao;
                    bolinha.InstanteDaUltimaMovimentacao = agora;
                }
                else if (agora - bolinha.InstanteDaUltimaMovimentacao >= retornoSeParada)
                    PedirRetorno(bolinha);
            }
        }

        private void PrepararContencao()
        {
            temLimitesDaArena = false;
            ajusteDaLargada = 0f;
            if (permitirSaidaDaArena)
                return;

            float topo = float.NegativeInfinity;
            for (int indice = 0; indice < total; indice++)
                topo = Mathf.Max(topo, PosicaoDaFormacao(indice, 0f).y);

            temLimitesDaArena = ContencaoDaArena.Preparar(gameObject.scene, topo, out limitesDaArena, out areaDeLargada);
            if (temLimitesDaArena)
                ajusteDaLargada = Mathf.Min(0f, areaDeLargada.yMax - topo);
        }

        private float SortearDesvioNaLargada() => ((float)sorteioDeLargada.NextDouble() - 0.5f) * 0.04f;

        private Vector3 PosicaoInicial(int indice) => AjustarPosicaoNaLargada(PosicaoDaFormacao(indice, desviosDaLargada[indice]));

        private Vector3 PosicaoNaLargada(int indice, float deslocamentoLateral)
        {
            Vector3 posicao = PosicaoDaFormacao(indice, SortearDesvioNaLargada());
            posicao.x += deslocamentoLateral;
            return AjustarPosicaoNaLargada(posicao);
        }

        private Vector3 CentroNaLargada(int indice) => AjustarPosicaoNaLargada(PosicaoDaFormacao(indice, 0f));

        private Vector3 AjustarPosicaoNaLargada(Vector3 posicao)
        {
            if (temLimitesDaArena && largadaCompacta == null)
            {
                posicao.x = Mathf.Clamp(posicao.x, areaDeLargada.xMin, areaDeLargada.xMax);
                posicao.y = Mathf.Clamp(posicao.y + ajusteDaLargada, areaDeLargada.yMin, areaDeLargada.yMax);
            }
            return posicao;
        }

        private Vector3 PosicaoDaFormacao(int indice, float desvio)
        {
            if (largadaCompacta != null)
            {
                if (temFormacaoCompacta)
                    return posicoesDaLargadaCompacta[indice];

                Rect? area = temLimitesDaArena ? areaDeLargada : (Rect?)null;
                return largadaCompacta.CalcularFormacao(diametroDaFormacao, area).Posicao(indice, total);
            }

            return presetDeLargada != null
                ? presetDeLargada.ObterPosicao(indice, total, espacoEntreBolinhas, desvio)
                : largada.TransformPoint(LargadaPredefinida.PosicaoNaGrade(
                    indice, total, colunas, espacoEntreBolinhas, desvio));
        }

        public void RegistrarChegada(Bolinha bolinha)
        {
            if (AmbienteFireAtivo && bolinha != null && !bolinha.Corpo.simulated) return;
            if (aguardandoLargada || chegaram >= vagas || !emPista.Remove(bolinha))
                return;

            Vector3 origem = PosicaoDaBolinha(bolinha);
            int indice = bolinha.IndiceDaLargada;
            ChegadaConfirmada?.Invoke(bolinha, chegaram + 1 == vagas);
            chegaram++;
            if (bolinha.Participante != null)
                classificados.Add(bolinha.Participante);
            Destroy(bolinha.gameObject);
            if (chegaram == vagas)
            {
                tempoFinal = Time.time - inicio;
                if (ChegadaFechada)
                {
                    // Na repescagem a ordem de quem ficou fora já está definida no ranking.
                    // Nenhuma dessas bolinhas recebe uma nova colocação na chegada.
                    if (emTorneio && !corridaDeRetorno && total - vagas > 1)
                        MedirDistanciasDasEliminadas();
                    foreach (Bolinha eliminada in emPista)
                        if (eliminada != null)
                            eliminada.Corpo.simulated = false;

                    EstadoDaChegadaMudou?.Invoke(true);
                }
            }
            MostrarPulsoDoPonto(indice, origem, retorno: false);
        }

        private void MedirDistanciasDasEliminadas()
        {
            var saidas = new List<Collider2D>();
            foreach (Chegada ponto in pontosVerdes)
                if (ponto != null)
                    ponto.ColetarColisoresDaSaida(saidas);
            foreach (Chegada ponto in chegadasOriginais)
                if (ponto != null)
                    ponto.ColetarColisoresDaSaida(saidas);
            if (saidas.Count == 0)
                return;

            foreach (Bolinha eliminada in emPista)
            {
                if (eliminada == null || eliminada.Participante == null || !eliminada.Corpo.simulated)
                    continue;

                Vector2 posicao = eliminada.Corpo.position;
                float menorQuadrado = float.PositiveInfinity;
                foreach (Collider2D saida in saidas)
                    menorQuadrado = Mathf.Min(menorQuadrado, (saida.ClosestPoint(posicao) - posicao).sqrMagnitude);

                // A comparação usa a mesma precisão para todas as bolinhas, inclusive em saídas simétricas.
                distanciasDasEliminadas[eliminada.Participante] = System.Math.Round(System.Math.Sqrt(menorQuadrado), 3);
            }
        }

        private void OnGUI()
        {
            if (emTorneio || total == 0)
                return;
            if (apresentacaoDoTeste != null && Camera.main != null)
                DesenharFaixaDoTeste();
            if (!mostrarPainel)
                return;

            if (titulo == null)
            {
                titulo = ZappyVisual.Style(GUI.skin.label, ZappyVisual.HeadingFont, 19, ZappyVisual.White);
                Color corDoPlacar = ZappyVisual.UsaInterfaceComMoldura ? InterfaceComMoldura.CorDoTextoDoPlacar : ZappyVisual.White;
                corDaContagem = ColorUtility.ToHtmlStringRGB(corDoPlacar);
                detalhe = ZappyVisual.Style(GUI.skin.label, ZappyVisual.BodyFont, 14, ZappyVisual.Lavender);
                medidaDoPlacar = ZappyVisual.Style(GUI.skin.label, ZappyVisual.ScoreFont, 14,
                    ZappyVisual.UsaCupHeritage ? corDoPlacar : ZappyVisual.Lavender);
                placar = new GUIStyle(medidaDoPlacar)
                {
                    alignment = TextAnchor.MiddleLeft,
                    clipping = TextClipping.Overflow,
                    padding = new RectOffset(8, 8, 0, 0),
                    richText = true
                };
                painel = new GUIStyle(GUI.skin.box);
                painel.normal.background = null;
                botao = ZappyVisual.ButtonStyle(GUI.skin.button);
            }

            float escala = Mathf.Clamp(Mathf.Min(Screen.width / 640f, Screen.height / 360f), 0.45f, 1.5f);
            Matrix4x4 matriz = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f)) * matriz;

            var area = new Rect(12, 12, 205, ChegadaFechada ? 141 : 118);
            ZappyVisual.DrawPanel(area, ZappyVisual.Brand);
            var areaDaMarca = new Rect(area.xMax - 35f, area.y + 4f, 29f, 29f);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharBrasao(areaDaMarca);
            else if (ZappyVisual.Logo != null)
                GUI.DrawTexture(areaDaMarca, ZappyVisual.Logo, ScaleMode.ScaleToFit, true);

            GUILayout.BeginArea(area, painel);
            GUILayout.Label("Track Test", titulo);
            string rotulo = vagas < total ? "Qualified" : "Finished";
            var contagem = new GUIContent($"{rotulo}   {chegaram} / {vagas}");
            Rect areaDoPlacar = GUILayoutUtility.GetRect(contagem, medidaDoPlacar);
            if (ZappyVisual.UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharPlacaDoPlacar(areaDoPlacar);
            else
                ZappyVisual.DrawClayChip(areaDoPlacar, ZappyVisual.ScoreWell);
            GUI.Label(areaDoPlacar, $"{rotulo}   <color=#{corDaContagem}><size=17>{chegaram} / {vagas}</size></color>", placar);
            if (ChegadaFechada)
                GUILayout.Label($"Eliminated   {emPista.Count}", detalhe);
            GUILayout.Label($"Time   {TempoDaRodada:0.0} s", detalhe);
            if (!EmEnsaio && GUILayout.Button("Restart test", botao))
                Largar();
            GUILayout.EndArea();

            GUI.matrix = matriz;
        }

        private void DesenharFaixaDoTeste()
        {
            float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            Matrix4x4 matriz = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f)) * matriz;
            Torneio.DesenharFaixaDoRanking(Screen.width / escala, Screen.height / escala);
            GUI.matrix = matriz;
        }
    }
}
