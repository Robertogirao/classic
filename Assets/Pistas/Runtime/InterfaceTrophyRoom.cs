using System;
using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoTrophyRoom
        {
            internal static readonly Texture2D FundoDasTelas = Resources.Load<Texture2D>("Zappy/TrophyRoomBackdrop");
            internal static readonly Texture2D Trofeu = Resources.Load<Texture2D>("Zappy/TrophyRoomTrophy");
        }

        private static GUIStyle numeroDaEtapaDoTrophyRoom;
        private static GUIStyle marcaDoTrophyRoom;

        private static void DesenharEtapaDoTrophyRoom(Rect area, int etapa, bool final)
        {
            var placa = new Rect(area.x, area.y, Mathf.Min(174f, area.width), area.height);
            DesenharMolduraArredondada(placa, ZappyVisual.Brand, final ? ZappyVisual.Yellow : Moldura, 13f);
            DesenharTrofeuDoTrophyRoom(new Rect(placa.x + 10f, placa.y + 5f, 18f, placa.height - 10f));

            textoDaEtapa ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleLeft);
            float esquerda = placa.x + 35f;
            var legenda = new Rect(esquerda, placa.y, final ? placa.width - 43f : placa.width - 88f, placa.height);
            Rotulo(legenda, final ? "FINAL STAGE" : "STAGE", textoDaEtapa, ZappyVisual.White);
            if (final)
                return;

            float divisoria = placa.xMax - 49f;
            DesenharDivisoriaDoTrophyRoom(placa, divisoria);
            numeroDaEtapaDoTrophyRoom ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            Rotulo(new Rect(divisoria + 1f, placa.y, 43f, placa.height), etapa.ToString(),
                numeroDaEtapaDoTrophyRoom, ZappyVisual.Yellow);
        }

        private static void DesenharClassificacaoDoTrophyRoom(Rect area, int classificadas, int vagas)
        {
            DesenharPlacaDoTrophyRoom(area, vagas > 0 && classificadas == vagas);
            float larguraDaContagem = area.width * 0.49f;
            float divisoria = area.x + larguraDaContagem;
            DesenharDivisoriaDoTrophyRoom(area, divisoria);

            totalClassificado ??= CriarRotulo(ZappyVisual.ScoreFont, 23, TextAnchor.MiddleCenter);
            textoDaClassificacao ??= CriarRotulo(ZappyVisual.SecondaryFont, 16, TextAnchor.MiddleCenter);
            Rotulo(new Rect(area.x + 6f, area.y, larguraDaContagem - 11f, area.height),
                $"{classificadas}/{vagas}", totalClassificado, ZappyVisual.Yellow);
            Rotulo(new Rect(divisoria + 4f, area.y, area.xMax - divisoria - 10f, area.height),
                "QUALIFIED", textoDaClassificacao, ZappyVisual.White);
        }

        private static void DesenharDivisoriaDoTrophyRoom(Rect area, float x) =>
            Textura(new Rect(x, area.y + 6f, 1f, area.height - 12f), Texture2D.whiteTexture, Moldura);

        private static void DesenharPlacaDoTrophyRoom(Rect area, bool completa = false)
        {
            Color fundo = completa ? ZappyVisual.Brand : ZappyVisual.ScoreWell;
            DesenharMolduraArredondada(area, fundo, completa ? ZappyVisual.Yellow : Moldura, 9f);
        }

        private static void DesenharEtiquetaDoTrophyRoom(Rect area, string rotulo, GUIStyle estilo, bool resultado)
        {
            DesenharMolduraArredondada(area, ZappyVisual.ScoreWell, resultado ? ZappyVisual.Yellow : Moldura, 8f);
            DesenharRotuloDoTrophyRoom(area, rotulo.ToUpperInvariant(), estilo,
                resultado ? ZappyVisual.Yellow : ZappyVisual.White, ZappyVisual.Blue);
        }

        private static void DesenharMarcaDoTrophyRoom(Rect area, GUIStyle estilo)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (estilo == null)
            {
                marcaDoTrophyRoom ??= CriarRotulo(ZappyVisual.HeadingFont, 25, TextAnchor.MiddleCenter);
                estilo = marcaDoTrophyRoom;
            }

            string marca = ZappyVisual.Telas.NomeDoCanal;
            int inicioDoNumero = marca.StartsWith("All ", StringComparison.Ordinal) ? 4 : 0;
            DesenharRotuloDoTrophyRoom(area, marca, estilo, ZappyVisual.White, ZappyVisual.Yellow, inicioDoNumero);
        }

        private static void DesenharRotuloDoTrophyRoom(Rect area, string texto, GUIStyle estilo, Color cor,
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

        private static void DesenharTrofeuDoTrophyRoom(Rect area)
        {
            Texture2D trofeu = ArteDoTrophyRoom.Trofeu;
            if (trofeu == null)
                return;

            float lado = Mathf.Min(area.width, area.height);
            Textura(new Rect(area.center.x - lado * 0.5f, area.center.y - lado * 0.5f, lado, lado), trofeu, ZappyVisual.Yellow);
        }
    }
}
