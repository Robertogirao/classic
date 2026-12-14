using UnityEngine;

namespace PistasModulares
{
    [DisallowMultipleComponent, RequireComponent(typeof(TesteDaPista)), DefaultExecutionOrder(150)]
    [AddComponentMenu("Pistas/WATER/Flooded Arena")]
    public sealed class ArenaWater : MonoBehaviour
    {
        [Tooltip("Ajustes salvos somente nesta cena.")] public AjustesWater ambiente = new AjustesWater();
        [Tooltip("Textura BolhaDeAr já incluída na cena, sem busca durante a corrida.")]
        public Texture2D arteDaBolha;
        private TesteDaPista pista;
        private Torneio torneio;
        private AguaDoQuadro agua;
        private bool noTorneio, tentou;
        private float? inicioDoEnchimento;
        private int quadroCheio = -1;

        private void OnEnable()
        {
            pista = GetComponent<TesteDaPista>();
            pista.EstadoDaChegadaMudou += NovaRodada;
            noTorneio = Torneio.EmExecucao;
            if (noTorneio) torneio = FindAnyObjectByType<Torneio>();
        }

        private void NovaRodada(bool fechou) => Limpar();

        private bool Preparar()
        {
            if (!isActiveAndEnabled || pista == null || !pista.isActiveAndEnabled || !pista.RodadaIniciada ||
                pista.RodadaConcluida || (noTorneio ? torneio == null || !torneio.PermiteInundacao(pista) : Torneio.EmExecucao))
            {
                if (tentou) Limpar();
                return false;
            }
            if (!tentou)
            {
                tentou = true;
                ambiente ??= new AjustesWater();
                agua = AguaDoQuadro.MontarWater(pista, ambiente, arteDaBolha);
                if (agua == null) Debug.LogError("WATER precisa da câmera principal 2D e de uma arena com paredes.", this);
            }
            return agua != null;
        }

        internal bool AguardarEnchimento()
        {
            if (!Preparar()) return false;
            float duracao = ambiente.TempoDeEnchimento;
            inicioDoEnchimento ??= Time.unscaledTime;
            float decorrido = Time.unscaledTime - inicioDoEnchimento.Value;
            agua.MostrarEnchimento(decorrido);
            if (duracao <= 0f) return false;
            if (decorrido < duracao) return true;

            // O LateUpdate da superfície precisa de um quadro completo antes da largada.
            if (quadroCheio < 0) quadroCheio = Time.frameCount;
            return quadroCheio == Time.frameCount;
        }

        private void FixedUpdate()
        {
            if (!Preparar()) return;
            float t = pista.TempoDaRodada;
            if (t > 0f) agua.SimularWater(t);
        }

        private void OnDisable()
        {
            if (pista != null) pista.EstadoDaChegadaMudou -= NovaRodada;
            Limpar();
            torneio = null;
        }

        private void Limpar()
        {
            inicioDoEnchimento = null;
            quadroCheio = -1;
            tentou = false;
            if (agua == null) return;
            agua.EncerrarWater();
            agua = null;
        }
    }
}
