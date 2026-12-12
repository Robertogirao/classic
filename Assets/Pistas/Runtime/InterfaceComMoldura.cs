using System;
using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class Arte
        {
            internal static readonly Texture2D Placa = CriarForma("Great Hall plate", (x, y) =>
                Mathf.Min(Mathf.Min(x + y, 1f - x + y), Mathf.Min(x + 1f - y, 2f - x - y)) - 0.12f);

            internal static readonly Texture2D Brasao = CriarForma("Escudo", (x, y) =>
                0.47f * (1f - Mathf.Pow(Mathf.Clamp01((y - 0.36f) / 0.64f), 1.7f)) - Mathf.Abs(x - 0.5f));
        }

        private static class ArteDaCopa
        {
            internal static readonly Texture2D Cartao = CriarForma("Cup Heritage frame", (x, y) => Mathf.Min(
                Mathf.Min(DistanciaDoCanto(x, y, 0.05f), DistanciaDoCanto(1f - x, y, 0.05f)),
                Mathf.Min(DistanciaDoCanto(x, 1f - y, 0.16f), DistanciaDoCanto(1f - x, 1f - y, 0.16f))));

            internal static readonly Texture2D Contador = CriarForma("Cup Heritage scoreplate", (x, y) =>
                Mathf.Min(DistanciaDoCanto(1f - x, y, 0.14f), DistanciaDoCanto(x, 1f - y, 0.14f)));

            internal static readonly Texture2D Campo = Resources.Load<Texture2D>("Zappy/CupHeritagePitch");
        }

        private static class Fontes
        {
            internal static readonly Font Titulos = Font.CreateDynamicFontFromOSFont(
                new[] { "Georgia", "Liberation Serif", "Times New Roman", "DejaVu Serif" }, 26);
        }

        private static GUIStyle textoDaEtapa;
        private static GUIStyle numeroDaEtapa;
        private static GUIStyle totalClassificado;
        private static GUIStyle textoDaClassificacao;
        private static GUIStyle textoDoRanking;

        internal static Font FonteDosTitulos => Fontes.Titulos;
        internal static Color Moldura => ZappyVisual.Telas.IdentidadeAtiva switch
        {
            PaletaDeCores.IdentidadeDaInterface.CupHeritage => Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.85f),
            PaletaDeCores.IdentidadeDaInterface.DerbyNight => Color.Lerp(ZappyVisual.Brand, ZappyVisual.Lavender, 0.74f),
            PaletaDeCores.IdentidadeDaInterface.HardwoodClassic => Color.Lerp(ZappyVisual.ScoreWell, ZappyVisual.Yellow, 0.78f),
            PaletaDeCores.IdentidadeDaInterface.OceanCup => Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.66f),
            PaletaDeCores.IdentidadeDaInterface.ComicClash => ZappyVisual.Background,
            PaletaDeCores.IdentidadeDaInterface.AcademySelect => Color.Lerp(ZappyVisual.Blue, ZappyVisual.Surface, 0.47f),
            PaletaDeCores.IdentidadeDaInterface.TrophyRoom => Color.Lerp(ZappyVisual.Yellow, ZappyVisual.Brand, 0.29f),
            PaletaDeCores.IdentidadeDaInterface.LegendArchive => Color.Lerp(ZappyVisual.Telas.destaqueNoGrupo, ZappyVisual.Surface, 0.48f),
            PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas => Color.Lerp(ZappyVisual.Blue, ZappyVisual.Surface, 0.51f),
            PaletaDeCores.IdentidadeDaInterface.PlaybookClassic => Color.Lerp(ZappyVisual.Yellow, ZappyVisual.Background, 0.40f),
            PaletaDeCores.IdentidadeDaInterface.JellyfishFields => Color.Lerp(ZappyVisual.Blue, ZappyVisual.Brand, 0.25f),
            _ => Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.65f)
        };
        internal static Color CorDoAroDoRetrato => ZappyVisual.Telas.IdentidadeAtiva switch
        {
            PaletaDeCores.IdentidadeDaInterface.DerbyNight or PaletaDeCores.IdentidadeDaInterface.ComicClash => Moldura,
            PaletaDeCores.IdentidadeDaInterface.AcademySelect => ZappyVisual.Blue,
            PaletaDeCores.IdentidadeDaInterface.LegendArchive => ZappyVisual.Telas.destaqueNoGrupo,
            PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas or PaletaDeCores.IdentidadeDaInterface.JellyfishFields => ZappyVisual.Blue,
            _ => ZappyVisual.Yellow
        };
        private static Color Marfim => Color.Lerp(ZappyVisual.White, ZappyVisual.Yellow, 0.22f);
        internal static Color CorDoTextoDoPlacar => ZappyVisual.Telas.IdentidadeAtiva switch
        {
            PaletaDeCores.IdentidadeDaInterface.CupHeritage => AnimacaoDaVitoria.TextoLegivel(Marfim, ZappyVisual.Background),
            PaletaDeCores.IdentidadeDaInterface.DerbyNight => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.HardwoodClassic => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.OceanCup => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.ComicClash => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.AcademySelect => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.TrophyRoom => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.LegendArchive => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas or PaletaDeCores.IdentidadeDaInterface.PlaybookClassic
                => ZappyVisual.Yellow,
            PaletaDeCores.IdentidadeDaInterface.JellyfishFields => ZappyVisual.Blue,
            _ => ZappyVisual.White
        };

        internal static void DesenharEtapa(Rect area, int etapa, bool final)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharEtapaDaJellyfish(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharEtapaDoAtlas(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaPlaybookClassic)
            {
                DesenharEtapaDoPlaybook(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaLegendArchive)
            {
                DesenharEtapaDoLegendArchive(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaTrophyRoom)
            {
                DesenharEtapaDoTrophyRoom(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaAcademySelect)
            {
                DesenharEtapaDoAcademy(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                DesenharEtapaDoComicClash(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaOceanCup)
            {
                DesenharEtapaDoOcean(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaHardwoodClassic)
            {
                DesenharEtapaDoHardwood(area, etapa, final);
                return;
            }
            if (ZappyVisual.UsaDerbyNight)
            {
                DesenharEtapaDoDerby(area, etapa, final);
                return;
            }

            Texture2D forma = ZappyVisual.UsaCupHeritage ? ArteDaCopa.Cartao : ArteDoGreatHall.Estandarte;
            DesenharMoldura(area, ZappyVisual.Brand, final ? ZappyVisual.Yellow : Moldura, forma);
            DesenharBrasao(new Rect(area.x + 9f, area.y + 4f, 21f, area.height - 8f));
            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            numeroDaEtapa ??= CriarRotulo(FonteDosTitulos, 25, TextAnchor.MiddleLeft);
            Rotulo(new Rect(area.x + 39f, area.y, area.width - 45f, area.height),
                final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (!final)
                Rotulo(new Rect(area.x + 101f, area.y - 1f, 60f, area.height), etapa.ToString(),
                    numeroDaEtapa, ZappyVisual.Yellow);
        }

        internal static void DesenharClassificacao(Rect area, int classificadas, int vagas)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharClassificacaoDaJellyfish(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharClassificacaoDoAtlas(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaPlaybookClassic)
            {
                DesenharClassificacaoEmDuasLinhas(area, classificadas, vagas, ZappyVisual.Blue, faixaInferior: true);
                return;
            }
            if (ZappyVisual.UsaTrophyRoom)
            {
                DesenharClassificacaoDoTrophyRoom(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive)
            {
                Color faixa = ZappyVisual.UsaLegendArchive ? CianoDoLegendArchive : ZappyVisual.Telas.destaqueNoGrupo;
                DesenharClassificacaoEmDuasLinhas(area, classificadas, vagas, faixa);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                DesenharClassificacaoDoComicClash(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaOceanCup)
            {
                DesenharClassificacaoDoOcean(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaHardwoodClassic)
            {
                DesenharClassificacaoDoHardwood(area, classificadas, vagas);
                return;
            }
            if (ZappyVisual.UsaDerbyNight)
            {
                DesenharClassificacaoDoDerby(area, classificadas, vagas);
                return;
            }

            DesenharPlacaDoPlacar(area);
            float divisoria = area.x + area.width * 0.47f;
            Textura(new Rect(divisoria, area.y + 6f, 1f, area.height - 12f), Texture2D.whiteTexture, Moldura);
            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Color textoDoPlacar = CorDoTextoDoPlacar;
            Rotulo(new Rect(area.x + 10f, area.y, divisoria - area.x - 16f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, ZappyVisual.UsaCupHeritage ? textoDoPlacar : ZappyVisual.FinishGreen);
            Rotulo(new Rect(divisoria + 4f, area.y, area.xMax - divisoria - 12f, area.height),
                "QUALIFIED", textoDaClassificacao, textoDoPlacar);
        }

        internal static void DesenharPlacaDoPlacar(Rect area)
        {
            if (ZappyVisual.UsaCupHeritage)
                DesenharMoldura(area, Marfim, ZappyVisual.Yellow, ArteDaCopa.Contador);
            else if (ZappyVisual.UsaDerbyNight)
                DesenharPlacaDoDerby(area);
            else if (ZappyVisual.UsaHardwoodClassic)
                DesenharPlacaDoHardwood(area, ZappyVisual.ScoreWell);
            else if (ZappyVisual.UsaOceanCup)
                DesenharPlacarDoOcean(area);
            else if (ZappyVisual.UsaJellyfishFields)
                DesenharCapsulaDaJellyfish(area);
            else if (ZappyVisual.UsaMatchdayAtlas || ZappyVisual.UsaPlaybookClassic)
                DesenharMolduraArredondada(area, ZappyVisual.Brand, Moldura, 4f);
            else if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive)
                DesenharMolduraArredondada(area, ZappyVisual.Blue, Moldura, 4f);
            else if (ZappyVisual.UsaTrophyRoom)
                DesenharPlacaDoTrophyRoom(area);
            else if (ZappyVisual.UsaComicClash)
                DesenharMoldura(area, ZappyVisual.Blue, Moldura, Texture2D.whiteTexture);
            else
                DesenharPainel(area, ZappyVisual.ScoreWell, Moldura);
        }

        internal static void DesenharFaixaDoRanking(Rect area, bool terminou)
        {
            if (ZappyVisual.UsaOceanCup)
                Textura(area, ArteDoOcean.Faixa, ZappyVisual.Brand);
            Textura(new Rect(area.x, area.y, area.width, 1.5f), Texture2D.whiteTexture,
                terminou || ZappyVisual.UsaPaineisClaros ? ZappyVisual.Yellow : Moldura);
            if (ZappyVisual.UsaHardwoodClassic)
                Textura(new Rect(area.x, area.y + 2.5f, area.width, 1f), Texture2D.whiteTexture,
                    Color.Lerp(ZappyVisual.Background, Moldura, 0.34f));
        }

        internal static void DesenharRotuloDaFaixa(Rect area)
        {
            if (Event.current.type != EventType.Repaint || area.width < 95f)
                return;

            textoDoRanking ??= CriarRotulo(ZappyVisual.SecondaryFont, 14, TextAnchor.MiddleLeft);
            Rotulo(area, "RANKING", textoDoRanking, ZappyVisual.Lavender);
        }

        internal static void DesenharColocacao(Rect area, int lugar, string rotulo, GUIStyle estilo)
        {
            float largura = Mathf.Min(46f, area.width);
            var etiqueta = new Rect(area.center.x - largura * 0.5f, area.y, largura, area.height);
            if (ZappyVisual.UsaJellyfishFields)
            {
                bool primeiro = lugar == 1;
                DesenharMolduraArredondada(etiqueta, primeiro ? ZappyVisual.Yellow : ZappyVisual.Brand,
                    Moldura, etiqueta.height * 0.5f);
                Rotulo(etiqueta, rotulo.ToUpperInvariant(), estilo, primeiro ? ZappyVisual.Background : ZappyVisual.White);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharColocacaoDoAtlas(etiqueta, lugar, rotulo, estilo);
                return;
            }
            if (ZappyVisual.UsaPlaybookClassic)
            {
                bool primeiro = lugar == 1;
                DesenharMolduraArredondada(etiqueta, primeiro ? ZappyVisual.ScoreWell : ZappyVisual.Brand, Moldura, 3f);
                Rotulo(etiqueta, rotulo.ToUpperInvariant(), estilo, primeiro ? ZappyVisual.Blue : ZappyVisual.White);
                return;
            }
            if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive)
            {
                Color cor = lugar == 1 ? ZappyVisual.Yellow : ZappyVisual.White;
                DesenharMolduraArredondada(etiqueta, ZappyVisual.Brand, lugar == 1 ? cor : Moldura, 3f);
                Rotulo(etiqueta, rotulo.ToUpperInvariant(), estilo, cor);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                Color fundo = lugar == 1 ? ZappyVisual.Yellow : ZappyVisual.ScoreWell;
                DesenharMoldura(etiqueta, fundo, Color.Lerp(fundo, ZappyVisual.Yellow, 0.45f), Texture2D.whiteTexture);
                Rotulo(etiqueta, rotulo.ToUpperInvariant(), estilo, lugar == 1 ? ZappyVisual.Background : ZappyVisual.White);
                return;
            }
            DesenharPainel(etiqueta, ZappyVisual.ScoreWell, Moldura);
            Rotulo(etiqueta, rotulo, estilo, lugar == 1 ? ZappyVisual.Yellow : ZappyVisual.White);
        }

        internal static void DesenharNumeroNaPista(Rect area, string numero, GUIStyle estilo, Color bolinha)
        {
            var sombra = new Rect(area.x + 1f, area.y + 1f, area.width, area.height);
            bool adaptarContraste = ZappyVisual.UsaPaineisClaros || ZappyVisual.UsaTrophyRoom || ZappyVisual.UsaJellyfishFields;
            Color cor = adaptarContraste ? AnimacaoDaVitoria.TextoLegivel(bolinha, ZappyVisual.Background) : ZappyVisual.White;
            Color contorno = adaptarContraste ? AnimacaoDaVitoria.TextoLegivel(cor, ZappyVisual.Background) : ZappyVisual.ScoreWell;
            Rotulo(sombra, numero, estilo, contorno);
            Rotulo(area, numero, estilo, cor);
        }

        internal static void DesenharCartao(Rect area, bool emDestaque = false, float opacidade = 1f)
        {
            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharCartaoDaJellyfish(area, emDestaque, opacidade);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharCartaoDoAtlas(area, emDestaque, opacidade);
                return;
            }
            if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive || ZappyVisual.UsaPlaybookClassic)
            {
                Color faixa = ZappyVisual.Telas.IdentidadeAtiva switch
                {
                    PaletaDeCores.IdentidadeDaInterface.LegendArchive => Moldura,
                    PaletaDeCores.IdentidadeDaInterface.PlaybookClassic => ZappyVisual.Telas.destaqueNoGrupo,
                    _ => ZappyVisual.Blue
                };
                DesenharCartaoClaro(area, emDestaque, faixa, opacidade);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                Color papel = emDestaque ? Color.Lerp(ZappyVisual.Surface, ZappyVisual.Yellow, 0.30f) : ZappyVisual.Surface;
                DesenharQuadroDoComicClash(area, papel, Moldura, emDestaque ? ZappyVisual.Brand : Moldura, opacidade);
                return;
            }
            if (ZappyVisual.UsaOceanCup || ZappyVisual.UsaTrophyRoom)
            {
                DesenharMolduraArredondada(area, emDestaque ? ZappyVisual.Brand : ZappyVisual.Surface,
                    emDestaque ? ZappyVisual.Yellow : Moldura, 10f, opacidade);
                return;
            }
            Texture2D forma = ZappyVisual.Telas.IdentidadeAtiva switch
            {
                PaletaDeCores.IdentidadeDaInterface.CupHeritage => ArteDaCopa.Cartao,
                PaletaDeCores.IdentidadeDaInterface.DerbyNight => ArteDoDerby.Cartao,
                PaletaDeCores.IdentidadeDaInterface.HardwoodClassic => Texture2D.whiteTexture,
                _ => ArteDoGreatHall.Arco
            };
            DesenharMoldura(area, emDestaque ? ZappyVisual.Brand : ZappyVisual.Surface,
                emDestaque ? ZappyVisual.Yellow : Moldura, forma, opacidade);
        }

        internal static void DesenharEtiqueta(Rect area, string rotulo, GUIStyle estilo, bool resultado = false)
        {
            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharEtiquetaDaJellyfish(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharEtiquetaDoAtlas(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaPlaybookClassic)
            {
                DesenharEtiquetaDoPlaybook(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaTrophyRoom)
            {
                DesenharEtiquetaDoTrophyRoom(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive)
            {
                DesenharEtiquetaClara(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                DesenharEtiquetaDoComicClash(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaOceanCup)
            {
                DesenharEtiquetaDoOcean(area, rotulo, estilo, resultado);
                return;
            }
            if (ZappyVisual.UsaHardwoodClassic)
            {
                DesenharEtiquetaDoHardwood(area, rotulo, estilo, resultado);
                return;
            }

            Color borda = resultado ? ZappyVisual.Yellow : Moldura;
            if (ZappyVisual.UsaCupHeritage)
            {
                Textura(area, Texture2D.whiteTexture, ZappyVisual.Surface);
                Textura(new Rect(area.x, area.y, area.width, 1.5f), Texture2D.whiteTexture, borda);
                Textura(new Rect(area.x, area.yMax - 1.5f, area.width, 1.5f), Texture2D.whiteTexture, borda);
            }
            else if (ZappyVisual.UsaDerbyNight)
            {
                Color fundo = Color.Lerp(ZappyVisual.Surface, ZappyVisual.Blue, 0.10f);
                DesenharMoldura(area, fundo, resultado ? borda : ZappyVisual.Blue, ArteDoDerby.Etiqueta);
            }
            else
                DesenharMoldura(area, ZappyVisual.Brand, borda, ArteDoGreatHall.Estandarte);

            Color cor = ZappyVisual.UsaCupHeritage ? ZappyVisual.White : ZappyVisual.Blue;
            Rotulo(area, rotulo.ToUpperInvariant(), estilo, resultado ? ZappyVisual.Yellow : cor);
        }

        internal static void DesenharPainel(Rect area, Color fundo, Color borda, float opacidade = 1f)
        {
            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharMolduraArredondada(area, fundo, borda, 10f, opacidade);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                DesenharQuadroDoComicClash(area, fundo, borda, Moldura, opacidade);
                return;
            }
            if (ZappyVisual.UsaOceanCup || ZappyVisual.UsaAcademySelect || ZappyVisual.UsaTrophyRoom
                || ZappyVisual.UsaLegendArchive || ZappyVisual.UsaMatchdayAtlas || ZappyVisual.UsaPlaybookClassic)
            {
                DesenharMolduraArredondada(area, fundo, borda, 6f, opacidade);
                return;
            }
            Texture2D forma = ZappyVisual.Telas.IdentidadeAtiva switch
            {
                PaletaDeCores.IdentidadeDaInterface.DerbyNight => ArteDoDerby.Cartao,
                PaletaDeCores.IdentidadeDaInterface.HardwoodClassic => Texture2D.whiteTexture,
                _ => Arte.Placa
            };
            DesenharMoldura(area, fundo, borda, forma, opacidade);
        }

        internal static void DesenharBrasao(Rect area)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (ZappyVisual.UsaJellyfishFields)
            {
                DesenharEmblemaDaJellyfish(area);
                return;
            }
            if (ZappyVisual.UsaMatchdayAtlas)
            {
                DesenharEmblemaDoAtlas(area);
                return;
            }
            if (ZappyVisual.UsaPlaybookClassic)
            {
                DesenharEmblemaDoPlaybook(area);
                return;
            }
            if (ZappyVisual.UsaLegendArchive)
            {
                DesenharOrbitaDoLegendArchive(area);
                return;
            }
            if (ZappyVisual.UsaTrophyRoom)
            {
                DesenharTrofeuDoTrophyRoom(area);
                return;
            }
            if (ZappyVisual.UsaAcademySelect)
            {
                DesenharEmblemaDoAcademy(area);
                return;
            }
            if (ZappyVisual.UsaComicClash)
            {
                DesenharEmblemaDoComicClash(area);
                return;
            }
            if (ZappyVisual.UsaOceanCup)
            {
                DesenharGloboDoOcean(area);
                return;
            }
            if (ZappyVisual.UsaHardwoodClassic)
            {
                DesenharBolaDoHardwood(area);
                return;
            }
            if (ZappyVisual.UsaDerbyNight)
            {
                DesenharLosangoDoDerby(area);
                return;
            }

            bool copa = ZappyVisual.UsaCupHeritage;
            if (copa)
                Textura(area, Arte.Brasao, ZappyVisual.Yellow);
            else
                DesenharMoldura(area, ZappyVisual.ScoreWell, ZappyVisual.Yellow, Arte.Brasao);

            Vector2 centro = new Vector2(area.center.x, area.y + area.height * 0.42f);
            float lado = Mathf.Min(area.width, area.height) * 0.28f;
            Matrix4x4 anterior = GUI.matrix;
            GUIUtility.RotateAroundPivot(45f, centro);
            Textura(new Rect(centro.x - lado * 0.5f, centro.y - lado * 0.5f, lado, lado),
                Texture2D.whiteTexture, copa ? ZappyVisual.ScoreWell : ZappyVisual.Yellow);
            GUI.matrix = anterior;
        }

        internal static void DesenharOrnamentos(Rect area)
        {
            Texture2D arte = ZappyVisual.Telas.IdentidadeAtiva switch
            {
                PaletaDeCores.IdentidadeDaInterface.CupHeritage => ArteDaCopa.Campo,
                PaletaDeCores.IdentidadeDaInterface.DerbyNight => ArteDoDerby.Campo,
                PaletaDeCores.IdentidadeDaInterface.HardwoodClassic => ArteDoHardwood.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.OceanCup => ArteDoOcean.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.ComicClash => ArteDoComicClash.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.AcademySelect => ArteDoAcademy.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.TrophyRoom => ArteDoTrophyRoom.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.LegendArchive => ArteDoLegendArchive.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.MatchdayAtlas => ArteDoAtlas.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.PlaybookClassic => ArteDoPlaybook.FundoDasTelas,
                PaletaDeCores.IdentidadeDaInterface.JellyfishFields => ArteDaJellyfish.FundoDasTelas,
                _ => ArteDoGreatHall.Arquitetura
            };
            if (arte != null)
                Textura(area, arte, new Color(1f, 1f, 1f, ZappyVisual.UsaPlaybookClassic || ZappyVisual.UsaJellyfishFields ? 1f : 0.60f));
        }

        internal static void DesenharMarcaDaPaleta(Rect area, GUIStyle estilo = null)
        {
            if (ZappyVisual.UsaJellyfishFields)
                DesenharMarcaDaJellyfish(area, estilo);
            else if (ZappyVisual.UsaMatchdayAtlas)
                DesenharMarcaDoAtlas(area, estilo);
            else if (ZappyVisual.UsaPlaybookClassic)
                DesenharMarcaDoPlaybook(area, estilo);
            else if (ZappyVisual.UsaTrophyRoom)
                DesenharMarcaDoTrophyRoom(area, estilo);
            else if (ZappyVisual.UsaAcademySelect || ZappyVisual.UsaLegendArchive)
            {
                string marca = ZappyVisual.Telas.NomeDoCanal;
                int inicioDoNumero = ZappyVisual.UsaLegendArchive && marca.StartsWith("All ", StringComparison.Ordinal) ? 4 : 0;
                DesenharMarcaClara(area, marca, estilo, inicioDoNumero);
            }
            else if (ZappyVisual.UsaComicClash)
                DesenharMarcaDoComicClash(area, estilo);
        }

        private static void DesenharMoldura(Rect area, Color fundo, Color borda, Texture2D forma, float opacidade = 1f)
        {
            if (Event.current.type != EventType.Repaint || area.width <= 0f || area.height <= 0f)
                return;

            float recuo = Mathf.Min(1.5f, Mathf.Min(area.width, area.height) * 0.17f);
            var interior = new Rect(area.x + recuo, area.y + recuo, area.width - 2f * recuo, area.height - 2f * recuo);
            Textura(area, forma, PaletaDeCores.ComAlpha(borda, borda.a * opacidade));
            Textura(interior, forma, PaletaDeCores.ComAlpha(fundo, fundo.a * opacidade));
        }

        private static void DesenharMolduraArredondada(Rect area, Color fundo, Color borda, float raio, float opacidade = 1f)
        {
            if (Event.current.type != EventType.Repaint || area.width <= 0f || area.height <= 0f)
                return;

            float metade = Mathf.Min(area.width, area.height) * 0.5f;
            float recuo = Mathf.Min(1.35f, metade * 0.25f);
            float canto = Mathf.Min(metade, raio);
            var interior = new Rect(area.x + recuo, area.y + recuo, area.width - 2f * recuo, area.height - 2f * recuo);
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                GUI.color * PaletaDeCores.ComAlpha(borda, borda.a * opacidade), 0f, canto);
            GUI.DrawTexture(interior, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                GUI.color * PaletaDeCores.ComAlpha(fundo, fundo.a * opacidade), 0f, Mathf.Max(0f, canto - recuo));
        }

        private static void Textura(Rect area, Texture2D textura, Color cor)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color anterior = GUI.color;
            GUI.color = anterior * cor;
            GUI.DrawTexture(area, textura, ScaleMode.StretchToFill, true);
            GUI.color = anterior;
        }

        private static void Rotulo(Rect area, string texto, GUIStyle estilo, Color cor)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Color anterior = estilo.normal.textColor;
            estilo.normal.textColor = cor;
            GUI.Label(area, texto, estilo);
            estilo.normal.textColor = anterior;
        }

        private static void RotuloComNumeroEmDestaque(Rect area, string texto, GUIStyle estilo, Color cor,
            Color destaque, int inicioDoNumero = 0)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            int fimDoNumero = texto.IndexOf(' ', inicioDoNumero);
            string numero = fimDoNumero > inicioDoNumero ? texto.Substring(inicioDoNumero, fimDoNumero - inicioDoNumero) : null;
            if (!int.TryParse(numero, out _))
            {
                Rotulo(area, texto, estilo, cor);
                return;
            }

            bool richText = estilo.richText;
            estilo.richText = true;
            try
            {
                string hex = ColorUtility.ToHtmlStringRGB(destaque);
                Rotulo(area, $"{texto.Substring(0, inicioDoNumero)}<color=#{hex}>{numero}</color>{texto.Substring(fimDoNumero)}",
                    estilo, cor);
            }
            finally
            {
                estilo.richText = richText;
            }
        }

        private static GUIStyle CriarRotulo(Font fonte, int tamanho, TextAnchor alinhamento)
        {
            var estilo = ZappyVisual.Style(GUI.skin.label, fonte, tamanho, Color.white, alinhamento);
            estilo.fontStyle = FontStyle.Bold;
            estilo.padding = new RectOffset();
            return estilo;
        }

        private static float DistanciaDoCanto(float x, float y, float raio)
        {
            if (x >= raio || y >= raio)
                return 1f;

            float dx = raio - x;
            float dy = raio - y;
            return raio - Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static Texture2D CriarForma(string nome, Func<float, float, float> distanciaDaBorda)
        {
            const int lado = 80;
            var pixels = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float alpha = Mathf.Clamp01(distanciaDaBorda((x + 0.5f) / lado, 1f - (y + 0.5f) / lado) * lado + 0.5f);
                pixels[y * lado + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
            var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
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
    }
}
