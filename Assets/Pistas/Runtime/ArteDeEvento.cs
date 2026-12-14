using System;
using UnityEngine;

namespace PistasModulares
{
    // Uma ficha opcional por caminho de Resources. A arte recebe apenas dados de apresentação.
    public abstract class ArteDeEvento : ScriptableObject
    {
        public abstract bool Pronta { get; }
        public abstract void Desenhar(Rect area, float progresso, int participantes, int vagas);
        public static ArteDeEvento Buscar(string nome)
        {
            var arte = Resources.Load<ArteDeEvento>("Zappy/Eventos/" + nome);
            return arte != null && arte.Pronta ? arte : null;
        }
    }

    [Serializable]
    public sealed class AparenciaDosEventos
    {
        [Header("A1 · Faixa contínua")]
        public bool personalizarFaixa;
        public Font fonte;
        public Color fundo = new Color32(12, 43, 54, 255);
        public Color moldura = new Color32(172, 242, 226, 255);
        public Color texto = Color.white;
        public Color proximo = new Color32(255, 213, 121, 255);
        public Color atual = new Color32(98, 255, 202, 255);
        [Range(.4f, 1f)] public float opacidade = 1f;
        [Range(0f, 3f)] public float borda = 1.1f;
        [Range(0f, 14f)] public float arredondamento = 6f;
        [Range(0f, 1.5f)] public float brilho = 1f;

        [Header("D1 · Pulso Esmeralda")]
        [Tooltip("Desligado usa a adaptação automática. Os cinco controles abaixo valem apenas para esta paleta.")]
        public bool personalizarDark;
        [ColorUsage(false), Tooltip("Tom da energia que percorre as laterais, dos contornos e das partículas.")]
        public Color luzDaDark = new Color32(17, 238, 177, 255);
        [Range(0f, 1.25f)] public float escurecimento = 1f;
        [Range(0f, 1.5f)] public float contornos = 1f;
        [Range(0f, 1.5f)] public float marcaDAgua = 1f;
        [Range(0f, 1.5f)] public float molduraDark = 1f;
        [Range(0f, 1.5f)] public float particulas = 1f;

        internal static AparenciaDosEventos Resolver(PaletaDeCores paleta)
        {
            AparenciaDosEventos origem = paleta != null ? paleta.Eventos : null;
            var a = origem != null ? (AparenciaDosEventos)origem.MemberwiseClone() : new AparenciaDosEventos();
            var telas = paleta != null ? paleta.Telas : PaletaDeCores.TelasOriginais;
            var pista = paleta != null ? paleta.Pista : PaletaDeCores.PistaOriginal;
            if (!a.personalizarFaixa)
            {
                a.fundo = telas.fundoDoContador;
                if (a.fundo.grayscale > .42f) a.fundo = Color.Lerp(a.fundo, new Color32(4, 18, 31, 255), .78f);
                a.fundo.a = 1f;
                a.texto = Color.white;
                a.moldura = Color.Lerp(pista.paredesEMoldura, Color.white, .29f);
                a.proximo = Color.Lerp(telas.etapaFinalEVitoria, new Color32(255, 225, 135, 255), .46f);
                a.atual = new Color32(114, 255, 212, 255);
                a.arredondamento = ZappyVisual.UsaJellyfishFields ? 12f : ZappyVisual.UsaHardwoodClassic ? 1f : 5f;
                a.fonte = null;
                a.opacidade = a.brilho = 1f;
                a.borda = 1.1f;
            }
            if (a.fonte == null) a.fonte = ZappyVisual.ScoreFont;
            if (!a.personalizarDark)
            {
                a.escurecimento = a.contornos = a.marcaDAgua = a.molduraDark = a.particulas = 1f;
                a.luzDaDark = Color.Lerp(new Color32(17, 238, 177, 255), pista.largada, .12f);
            }
            a.luzDaDark.a = 1f;
            return a;
        }
    }
}
