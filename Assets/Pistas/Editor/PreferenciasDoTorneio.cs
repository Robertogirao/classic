using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    [FilePath("ProjectSettings/PistasTorneio.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class PreferenciasDoTorneio : ScriptableSingleton<PreferenciasDoTorneio>
    {
        [SerializeField] private bool gravadas;

        public int quantidade = 4;
        public int eliminacoes = 1;
        public int semente = 42;
        public bool usarSementeManual;
        public int ultimaSementeSorteada;
        public bool permitirReuso;
        public bool usarSoPacote;
        public string guidDoTema;
        public string guidDaPaleta;
        public string guidDoWallpaper;
        public bool wallpaperConfigurado;
        public bool tempoDaAberturaConfigurado;
        public bool volumeDaMusicaConfigurado;
        public string pastaDasMusicas;
        public bool gravarAutomaticamente;
        public string guidDaAbertura;
        public string guidDoQuadroEspecial;
        public int etapaDoQuadroEspecial = 1;
        public Torneio.Apresentacao apresentacao = new Torneio.Apresentacao();
        public string nomes = "";

        public bool Gravadas => gravadas;

        public void Gravar()
        {
            gravadas = true;
            Save(true);
        }
    }
}
