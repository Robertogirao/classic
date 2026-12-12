using UnityEngine;

namespace PistasModulares
{
    internal static class ZappyVisual
    {
        private const int PanelSlice = 16;

        private static PaletaDeCores paleta;
        private static Texture2D fundoPersonalizado;
        private static Texture2D botaoNormal;
        private static Texture2D botaoSobOMouse;
        private static Texture2D botaoPressionado;

        internal static PaletaDeCores.CoresDasTelas Telas => paleta != null ? paleta.Telas : PaletaDeCores.TelasOriginais;
        internal static PaletaDeCores.CoresDaPista Pista => paleta != null ? paleta.Pista : PaletaDeCores.PistaOriginal;

        internal static bool UsaCupHeritage => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.CupHeritage;
        internal static bool UsaDerbyNight => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.DerbyNight;
        internal static bool UsaCourtsideLive => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.CourtsideLive;
        internal static bool UsaHardwoodClassic => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.HardwoodClassic;
        internal static bool UsaOceanCup => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.OceanCup;
        internal static bool UsaComicClash => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.ComicClash;
        internal static bool UsaAcademySelect => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.AcademySelect;
        internal static bool UsaTrophyRoom => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.TrophyRoom;
        internal static bool UsaLegendArchive => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.LegendArchive;
        internal static bool UsaMatchdayAtlas => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas;
        internal static bool UsaPlaybookClassic => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.PlaybookClassic;
        internal static bool UsaJellyfishFields => Telas.IdentidadeAtiva == PaletaDeCores.IdentidadeDaInterface.JellyfishFields;
        internal static bool UsaPaineisClaros => UsaComicClash || UsaAcademySelect || UsaLegendArchive || UsaMatchdayAtlas
            || UsaPlaybookClassic;
        internal static bool UsaMarcaDaPaleta => UsaPaineisClaros || UsaTrophyRoom || UsaJellyfishFields;
        internal static bool UsaInterfaceComMoldura => Telas.IdentidadeAtiva is PaletaDeCores.IdentidadeDaInterface.GreatHall
            or PaletaDeCores.IdentidadeDaInterface.CupHeritage or PaletaDeCores.IdentidadeDaInterface.DerbyNight
            or PaletaDeCores.IdentidadeDaInterface.HardwoodClassic or PaletaDeCores.IdentidadeDaInterface.OceanCup
            or PaletaDeCores.IdentidadeDaInterface.ComicClash or PaletaDeCores.IdentidadeDaInterface.AcademySelect
            or PaletaDeCores.IdentidadeDaInterface.TrophyRoom or PaletaDeCores.IdentidadeDaInterface.LegendArchive
            or PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas or PaletaDeCores.IdentidadeDaInterface.PlaybookClassic
            or PaletaDeCores.IdentidadeDaInterface.JellyfishFields;

        internal static Color Background => Telas.fundoDoRanking;
        internal static Color Surface => Telas.baseDosPaineis;
        internal static Color ScoreWell => Telas.fundoDoContador;
        internal static Color Brand => Telas.aberturaEtapasERanking;
        internal static Color Blue => Telas.classificacaoEEliminacao;
        internal static Color Yellow => Telas.etapaFinalEVitoria;
        internal static Color FinishGreen => Pista.chegadaAberta;
        internal static Color Lavender => Telas.textosSecundarios;
        internal static Color White => Telas.textosPrincipais;

        internal static Color CorDoDestaque(Color original) =>
            paleta != null ? Telas.destaqueNoGrupo : original;

        internal static Color CorDoRenascimento(Color original) =>
            paleta != null ? Pista.renascimento : original;

        internal static Color CorDaChegada(Color original, bool fechada, PaletaDeCores.CoresDaPista cores)
        {
            if (fechada)
                return cores.chegadaFechada;

            return cores.chegadaAberta != PaletaDeCores.PistaOriginal.chegadaAberta
                ? PaletaDeCores.ComAlpha(cores.chegadaAberta, original.a) : original;
        }

        private static class Art
        {
            internal static readonly Texture2D Logo = Resources.Load<Texture2D>("Zappy/Logo");
            internal static readonly Texture2D Backdrop = Resources.Load<Texture2D>("Zappy/Backdrop");
            internal static readonly Texture2D Panel = Resources.Load<Texture2D>("Zappy/Panel");
            internal static readonly Texture2D Button = Resources.Load<Texture2D>("Zappy/Button");
            internal static readonly Texture2D ButtonHover = Resources.Load<Texture2D>("Zappy/ButtonHover");
            internal static readonly Texture2D ButtonActive = Resources.Load<Texture2D>("Zappy/ButtonActive");
            internal static readonly GUIStyle PanelSkin = MakePanelSkin();

            private static GUIStyle MakePanelSkin()
            {
                var style = new GUIStyle { border = new RectOffset(PanelSlice, PanelSlice, PanelSlice, PanelSlice) };
                style.normal.background = Panel;
                return style;
            }
        }

        private static class Typography
        {
            internal static readonly Font Heading = Resources.Load<Font>("Zappy/Fonts/Poppins-ExtraBold");
            internal static readonly Font Score = Resources.Load<Font>("Zappy/Fonts/Montserrat-ExtraBold");
            internal static readonly Font Secondary = Resources.Load<Font>("Zappy/Fonts/Poppins-SemiBold");
            internal static readonly Font Body = Resources.Load<Font>("Zappy/Fonts/Montserrat-Medium");
        }

        internal static Font HeadingFont
        {
            get
            {
                if (UsaMatchdayAtlas)
                    return InterfaceComMoldura.FonteDosTitulosDoAtlas ?? Typography.Heading;
                if (UsaPlaybookClassic)
                    return InterfaceComMoldura.FonteDosTitulosDoPlaybook ?? Typography.Heading;
                if (UsaInterfaceComMoldura && !UsaDerbyNight && !UsaOceanCup && !UsaPaineisClaros && !UsaJellyfishFields)
                    return InterfaceComMoldura.FonteDosTitulos ?? Typography.Heading;
                return UsaCourtsideLive ? InterfaceCourtsideLive.FonteDosTitulos ?? Typography.Heading : Typography.Heading;
            }
        }
        internal static Font ScoreFont => UsaCourtsideLive
            ? InterfaceCourtsideLive.FonteDosNumeros ?? Typography.Score : Typography.Score;
        internal static Font SecondaryFont => UsaCourtsideLive
            ? InterfaceCourtsideLive.FonteDosTitulos ?? Typography.Secondary : Typography.Secondary;
        internal static Font BodyFont => Typography.Body;
        internal static Texture2D Logo => Telas.logo != null ? Telas.logo : Art.Logo;

        internal static void DefinirPaleta(PaletaDeCores nova)
        {
            Descartar(fundoPersonalizado);
            Descartar(botaoNormal);
            Descartar(botaoSobOMouse);
            Descartar(botaoPressionado);
            paleta = nova;
            PaletaDeCores.CoresDasTelas original = PaletaDeCores.TelasOriginais;
            fundoPersonalizado = Telas.fundoDasTelas.Alterado(original.fundoDasTelas)
                ? CriarDegrade("Fundo das telas da paleta", Telas.fundoDasTelas, 2, 256) : null;
            botaoNormal = CriarBotao(Telas.botaoNormal, original.botaoNormal);
            botaoSobOMouse = CriarBotao(Telas.botaoSobOMouse, original.botaoSobOMouse);
            botaoPressionado = CriarBotao(Telas.botaoPressionado, original.botaoPressionado);
        }

        internal static Texture2D CriarDegrade(string nome, PaletaDeCores.DegradeDoFundo degrade, int largura, int altura)
        {
            var pixels = new Color32[largura * altura];
            for (int y = 0; y < altura; y++)
            {
                Color32 cor = degrade.Avaliar((float)y / (altura - 1));
                for (int x = 0; x < largura; x++)
                    pixels[y * largura + x] = cor;
            }
            return CriarTextura(nome, largura, altura, pixels);
        }

        private static Texture2D CriarBotao(Color cor, Color original)
        {
            if (cor == original)
                return null;

            const int largura = 32;
            const int altura = 24;
            var pixels = new Color32[largura * altura];
            for (int y = 0; y < altura; y++)
            {
                float luz = (y - (altura - 1) * 0.5f) / (altura - 1);
                Color tom = Color.Lerp(cor, luz > 0f ? Color.white : Color.black, Mathf.Abs(luz) * 0.42f);
                for (int x = 0; x < largura; x++)
                {
                    int distanciaX = Mathf.Min(x, largura - 1 - x);
                    int distanciaY = Mathf.Min(y, altura - 1 - y);
                    float alpha = Mathf.Clamp01((distanciaX + distanciaY - 1f) * 0.5f);
                    pixels[y * largura + x] = PaletaDeCores.ComAlpha(tom, alpha);
                }
            }
            return CriarTextura("Botão da paleta", largura, altura, pixels);
        }

        private static Texture2D CriarTextura(string nome, int largura, int altura, Color32[] pixels)
        {
            var textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false)
            {
                name = nome,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            textura.SetPixels32(pixels);
            textura.Apply(false, true);
            return textura;
        }

        internal static void Descartar(Object objeto)
        {
            if (objeto == null)
                return;
            if (Application.isPlaying)
                Object.Destroy(objeto);
            else
                Object.DestroyImmediate(objeto);
        }

        internal static GUIStyle Style(GUIStyle basis, Font font, int size, Color textColor,
            TextAnchor align = TextAnchor.UpperLeft)
        {
            var style = new GUIStyle(basis)
            {
                font = font != null ? font : basis.font,
                fontSize = size,
                fontStyle = font != null ? FontStyle.Normal : basis.fontStyle,
                alignment = align
            };
            style.normal.textColor = textColor;
            return style;
        }

        internal static GUIStyle ButtonStyle(GUIStyle basis)
        {
            var style = Style(basis, SecondaryFont, 13, White, TextAnchor.MiddleCenter);
            Texture2D normal = botaoNormal != null ? botaoNormal : Art.Button;
            Texture2D sobre = botaoSobOMouse != null ? botaoSobOMouse : Art.ButtonHover;
            Texture2D pressionado = botaoPressionado != null ? botaoPressionado : Art.ButtonActive;
            if (normal == null || sobre == null || pressionado == null)
                return style;

            style.border = new RectOffset(8, 8, 8, 8);
            style.normal.background = normal;
            style.hover.background = sobre;
            style.active.background = pressionado;
            style.focused.background = sobre;
            style.normal.textColor = Background;
            style.hover.textColor = Background;
            style.active.textColor = Background;
            style.focused.textColor = Background;
            return style;
        }

        internal static void DrawBackdrop(Rect area)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color previous = GUI.color;
            Texture2D courtside = UsaCourtsideLive ? InterfaceCourtsideLive.FundoDasTelas : null;
            if (courtside != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(area, courtside, ScaleMode.ScaleAndCrop);
                GUI.color = previous;
                return;
            }
            Texture2D fundo = fundoPersonalizado != null ? fundoPersonalizado : Art.Backdrop;
            GUI.color = fundo != null ? Color.white : Background;
            GUI.DrawTexture(area, fundo != null ? fundo : Texture2D.whiteTexture);
            GUI.color = previous;
            if (UsaInterfaceComMoldura)
                InterfaceComMoldura.DesenharOrnamentos(area);
        }

        internal static void DrawPanel(Rect area, Color accent, float opacity = 1f)
        {
            if (UsaInterfaceComMoldura)
            {
                Color baseDoPainel = Telas.IdentidadeAtiva switch
                {
                    PaletaDeCores.IdentidadeDaInterface.ComicClash => ScoreWell,
                    PaletaDeCores.IdentidadeDaInterface.AcademySelect or PaletaDeCores.IdentidadeDaInterface.LegendArchive
                        or PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas or PaletaDeCores.IdentidadeDaInterface.PlaybookClassic
                        => Background,
                    _ => Surface
                };
                Color fundo = Color.Lerp(baseDoPainel, accent, 0.22f);
                InterfaceComMoldura.DesenharPainel(area, fundo, InterfaceComMoldura.Moldura, opacity);
                return;
            }

            if (UsaCourtsideLive)
            {
                InterfaceCourtsideLive.DesenharPainel(area, Color.Lerp(Surface, accent, 0.26f),
                    InterfaceCourtsideLive.Ciano, opacity);
                return;
            }

            DrawClayChip(area, Color.Lerp(Surface, accent, 0.33f), opacity);
        }

        internal static void DrawClayChip(Rect area, Color tint, float opacity = 1f)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            tint.a *= opacity;
            if (UsaCourtsideLive)
            {
                InterfaceCourtsideLive.DesenharRecorte(area, tint);
                return;
            }

            Color previous = GUI.color;
            GUI.color = previous * tint;
            if (Art.Panel != null && area.width >= PanelSlice * 2 && area.height >= PanelSlice * 2)
                Art.PanelSkin.Draw(area, GUIContent.none, false, false, false, false);
            else
                GUI.DrawTexture(area, Art.Panel != null ? Art.Panel : Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
