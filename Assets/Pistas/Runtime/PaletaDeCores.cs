using System;
using UnityEngine;

namespace PistasModulares
{
    [CreateAssetMenu(fileName = "Nova paleta", menuName = "Pistas/Paleta de cores")]
    public sealed class PaletaDeCores : ScriptableObject
    {
        [SerializeField] private CoresDasTelas telas = new CoresDasTelas();
        [SerializeField] private CoresDaPista pista = new CoresDaPista();
        [SerializeField] private CoresDaOficina oficina = new CoresDaOficina();

        [SerializeField] private AparenciaDosEventos eventos = new AparenciaDosEventos();
        public AparenciaDosEventos Eventos => eventos;
        public CoresDasTelas Telas => telas;
        public CoresDaPista Pista => pista;
        public CoresDaOficina Oficina => oficina;

        internal static readonly CoresDasTelas TelasOriginais = new CoresDasTelas();
        internal static readonly CoresDaPista PistaOriginal = new CoresDaPista();

        public enum ModoDeAbertura
        {
            Completa,
            [InspectorName("Logo e nome")] LogoENome,
            [InspectorName("Só bolinhas")] SoBolinhas
        }

        public enum IdentidadeDaInterface
        {
            [InspectorName("Automática")] Automatica,
            [InspectorName("Padrão")] Padrao,
            [InspectorName("Courtside Live")] CourtsideLive,
            [InspectorName("Great Hall")] GreatHall,
            [InspectorName("Cup Heritage")] CupHeritage,
            [InspectorName("Derby Night")] DerbyNight,
            [InspectorName("Hardwood Classic")] HardwoodClassic,
            [InspectorName("Ocean Cup")] OceanCup,
            [InspectorName("Comic Clash")] ComicClash,
            [InspectorName("Academy Select")] AcademySelect,
            [InspectorName("Trophy Room")] TrophyRoom,
            [InspectorName("Legend Archive")] LegendArchive,
            [InspectorName("Matchday Atlas")] MatchdayAtlas,
            [InspectorName("Playbook Classic")] PlaybookClassic,
            [InspectorName("Jellyfish Fields")] JellyfishFields
        }

        [Serializable]
        public struct DegradeDoFundo
        {
            [ColorUsage(false)] public Color topo;
            [ColorUsage(false)] public Color meio;
            [ColorUsage(false)] public Color baseDoFundo;

            internal DegradeDoFundo(Color topo, Color meio, Color baseDoFundo)
            {
                this.topo = topo;
                this.meio = meio;
                this.baseDoFundo = baseDoFundo;
            }

            internal bool Alterado(DegradeDoFundo original) =>
                topo != original.topo || meio != original.meio || baseDoFundo != original.baseDoFundo;

            internal Color Avaliar(float altura) => altura <= 0.5f
                ? Color.Lerp(baseDoFundo, meio, altura * 2f)
                : Color.Lerp(meio, topo, altura * 2f - 1f);
        }

        [Serializable]
        public sealed class CoresDasTelas
        {
            [Tooltip("Escolhe o visual dos painéis do jogo. Automática usa a configuração salva nas paletas anteriores.")]
            public IdentidadeDaInterface identidadeDaInterface;

            [HideInInspector] public bool interfaceCourtsideLive;
            [HideInInspector] public bool interfaceGreatHall;

            internal IdentidadeDaInterface IdentidadeAtiva
            {
                get
                {
                    if (identidadeDaInterface != IdentidadeDaInterface.Automatica)
                        return identidadeDaInterface;
                    if (interfaceGreatHall)
                        return IdentidadeDaInterface.GreatHall;
                    return interfaceCourtsideLive ? IdentidadeDaInterface.CourtsideLive : IdentidadeDaInterface.Padrao;
                }
            }

            public bool ForcaIngles => IdentidadeAtiva is IdentidadeDaInterface.CourtsideLive
                or IdentidadeDaInterface.GreatHall or IdentidadeDaInterface.CupHeritage or IdentidadeDaInterface.DerbyNight
                or IdentidadeDaInterface.HardwoodClassic or IdentidadeDaInterface.OceanCup or IdentidadeDaInterface.ComicClash
                or IdentidadeDaInterface.AcademySelect or IdentidadeDaInterface.TrophyRoom or IdentidadeDaInterface.LegendArchive
                or IdentidadeDaInterface.MatchdayAtlas or IdentidadeDaInterface.PlaybookClassic
                or IdentidadeDaInterface.JellyfishFields;

            [Header("Interface")]
            [ColorUsage(false)] public Color fundoDoRanking = Rgb(0x0C022C);
            [ColorUsage(false)] public Color baseDosPaineis = Rgb(0x2E0B97);
            [ColorUsage(false)] public Color fundoDoContador = Rgb(0x210B6B);
            [ColorUsage(false)] public Color aberturaEtapasERanking = Rgb(0x7F14EC);
            [ColorUsage(false)] public Color classificacaoEEliminacao = Rgb(0x0F8EFA);
            [ColorUsage(false)] public Color etapaFinalEVitoria = Rgb(0xFCE00E);
            [ColorUsage(false)] public Color textosPrincipais = Color.white;
            [ColorUsage(false)] public Color textosSecundarios = Rgb(0xE5C0F8);
            [ColorUsage(false)] public Color destaqueNoGrupo = Rgb(0xFFBE00);

            [Header("Fundo, marca e abertura")]
            public DegradeDoFundo fundoDasTelas = new DegradeDoFundo(Rgb(0x260F5A), Rgb(0x220D53), Rgb(0x15073D));
            [Tooltip("Imagem opcional para substituir o logo do Zappy neste perfil.")]
            public Texture2D logo;
            [Tooltip("Nome mostrado ao lado do logo. O campo vazio usa ZAPPY MARBLES.")]
            public string nomeDoCanal = "ZAPPY MARBLES";
            public ModoDeAbertura abertura;

            internal string NomeDoCanal => string.IsNullOrWhiteSpace(nomeDoCanal) ? "ZAPPY MARBLES" : nomeDoCanal.Trim();

            [Header("Botão do painel de teste")]
            [ColorUsage(false)] public Color botaoNormal = Rgb(0xFADF30);
            [ColorUsage(false)] public Color botaoSobOMouse = Rgb(0xFDE748);
            [ColorUsage(false)] public Color botaoPressionado = Rgb(0xF3D126);
        }

        [Serializable]
        public sealed class TrocaDeCor
        {
            public string peca;
            [ColorUsage(false)] public Color corOriginal;
            [ColorUsage(false)] public Color novaCor;

            internal TrocaDeCor(string peca, int hex)
            {
                this.peca = peca;
                corOriginal = novaCor = Rgb(hex);
            }
        }

        [Serializable]
        public struct DegradeDeBlocos
        {
            [ColorUsage(false)] public Color inicio;
            [ColorUsage(false)] public Color fim;

            internal DegradeDeBlocos(int inicio, int fim)
            {
                this.inicio = Rgb(inicio);
                this.fim = Rgb(fim);
            }

            internal bool TentarAplicar(Color cor, DegradeDeBlocos original, out Color resultado)
            {
                resultado = cor;
                if (inicio == original.inicio && fim == original.fim)
                    return false;

                var a = new Vector3(original.inicio.r, original.inicio.g, original.inicio.b);
                var b = new Vector3(original.fim.r, original.fim.g, original.fim.b);
                var rgb = new Vector3(cor.r, cor.g, cor.b);
                Vector3 eixo = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(rgb - a, eixo) / eixo.sqrMagnitude);
                // Os tons salvos nos quadros podem estar arredondados para componentes de 8 bits.
                if ((rgb - Vector3.Lerp(a, b, t)).sqrMagnitude > 0.00015f)
                    return false;
                resultado = Color.Lerp(inicio, fim, t);
                resultado.a = cor.a;
                return true;
            }
        }

        [Serializable]
        public sealed class CoresDaPista
        {
            [Header("Arena")]
            [ColorUsage(false)] public Color fundoDaCamera = Rgb(0x0C022C);
            public DegradeDoFundo fundoDaArena = new DegradeDoFundo(Rgb(0x381F69), Rgb(0x2C1756), Rgb(0x1D0E3E));
            [Tooltip("Imagem atrás das pistas. O campo vazio usa o wallpaper da janela Torneio.")]
            public Texture2D wallpaper;
            [Range(0f, 1f)] public float opacidadeDoWallpaper = Torneio.Apresentacao.OpacidadePadraoDoWallpaper;
            [ColorUsage(false)] public Color paredesEMoldura = Rgb(0x8253D9);
            [Header("Largada e pontos")]
            [ColorUsage(false)] public Color largada = Rgb(0xE5C0F8);
            [ColorUsage(false)] public Color renascimento = Rgb(0xFFBE00);
            [ColorUsage(false)] public Color chegadaAberta = Rgb(0x65E68A);
            [ColorUsage(false)] public Color chegadaFechada = Rgb(0xDF5391);
            [ColorUsage(false)] public Color retorno = Rgb(0xFCE00E);
            [Tooltip("Inclui a transparência da faixa quando a comporta abre.")]
            public Color comportaAberta = new Color32(117, 241, 181, 105);

            [Header("Peças da biblioteca")]
            [Tooltip("Material visual opcional para obstáculos e paredes. As bolinhas mantêm o material próprio.")]
            public Material materialDasPecas;
            [Tooltip("Cada entrada troca uma cor-base da peça pela nova cor durante a rodada.")]
            public TrocaDeCor[] pecas =
            {
                new TrocaDeCor("Azul de rampas, pinos, funis e defletores", 0x0F8EFA),
                new TrocaDeCor("Violeta das peças móveis e comporta fechada", 0xB770FF),
                new TrocaDeCor("Cinza de CAIDA, PONTA, RAMPA e HALFPIPE", 0x505050),
                new TrocaDeCor("Cinza de SETA DUPLA", 0x464646),
                new TrocaDeCor("Cinza de RODA ABERTA", 0x4F4F4F),
                new TrocaDeCor("Cinza de COLUNA", 0x525252),
                new TrocaDeCor("Quadrado, trapézio e octógono", 0x6D91FB),
                new TrocaDeCor("Losango, pentágono e seta", 0x8E72FB),
                new TrocaDeCor("Lavanda da estrela e de detalhes", 0xE5C0F8),
                new TrocaDeCor("Roxo escuro das engrenagens", 0x2E0B97),
                new TrocaDeCor("Roxo de divisórias e estruturas", 0x8253D9),
                new TrocaDeCor("Azul dos elevadores e rotores", 0x2C9FF8),
                new TrocaDeCor("Azul claro dos elevadores e rotores", 0xA3CCFF),
                new TrocaDeCor("Azul da Ponte de Cristal", 0x68B4FF),
                new TrocaDeCor("Violeta da Ponte de Cristal", 0x9A76FA),
                new TrocaDeCor("Violeta das cascatas e portais", 0xA862FA),
                new TrocaDeCor("Branco dos detalhes das peças", 0xFFFFFF)
            };

            [Header("Degradês dos blocos quebráveis")]
            public DegradeDeBlocos textoQuebravel = new DegradeDeBlocos(0x59C0FF, 0xFFE599);
            public DegradeDeBlocos blocosVermelhosELaranjas = new DegradeDeBlocos(0xFF0013, 0xFF7E00);
            public DegradeDeBlocos blocosCianoEVerdes = new DegradeDeBlocos(0x00E3FF, 0x14FF00);

            internal Color CorDaPeca(Color atual)
            {
                if (pecas == null)
                    return atual;

                foreach (TrocaDeCor troca in pecas)
                    if (troca != null && troca.novaCor != troca.corOriginal && MesmaCor(atual, troca.corOriginal))
                        return ComAlpha(troca.novaCor, atual.a);
                return atual;
            }

            internal Color CorDoBloco(Color atual)
            {
                if (textoQuebravel.TentarAplicar(atual, PistaOriginal.textoQuebravel, out Color cor) ||
                    blocosVermelhosELaranjas.TentarAplicar(atual, PistaOriginal.blocosVermelhosELaranjas, out cor) ||
                    blocosCianoEVerdes.TentarAplicar(atual, PistaOriginal.blocosCianoEVerdes, out cor))
                    return cor;
                return CorDaPeca(atual);
            }
        }

        [Serializable]
        public sealed class CoresDaOficina
        {
            [ColorUsage(false)] public Color fundo = Rgb(0x0C022C);
            [ColorUsage(false)] public Color grade = Rgb(0x2A1A5B);
            [ColorUsage(false)] public Color eixos = Rgb(0x6048A6);
            [ColorUsage(false)] public Color contorno = Rgb(0x51A8FF);
            [ColorUsage(false)] public Color contornoDeErro = Rgb(0xFF8787);
            [ColorUsage(false)] public Color vertices = Rgb(0xFCE00E);
            [ColorUsage(false)] public Color controlesDeCurva = Rgb(0xE5C0F8);
            [ColorUsage(false)] public Color novasPecas = Rgb(0x0F8EFA);
        }

        internal static bool MesmaCor(Color a, Color b)
        {
            Color32 x = a;
            Color32 y = b;
            return x.r == y.r && x.g == y.g && x.b == y.b;
        }

        internal static Color ComAlpha(Color cor, float alpha) => new Color(cor.r, cor.g, cor.b, alpha);

        private static Color Rgb(int hex) => new Color32((byte)(hex >> 16), (byte)((hex >> 8) & 0xff),
            (byte)(hex & 0xff), 255);
    }
}
