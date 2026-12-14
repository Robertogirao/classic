using UnityEngine;

namespace PistasModulares
{
    public enum TipoFire
    {
        VolcanicRock, MiniVolcano, FireGeyser, LavaBoulder, FireWheel, ObsidianSpikes,
        MagmaPlatform, BurningChain, FireCannon, FireVortex
    }

    [DisallowMultipleComponent, AddComponentMenu("Pistas/FIRE/Peça vulcânica")]
    public sealed class PecaFire : MonoBehaviour
    {
        public TipoFire tipo;
        [Tooltip("Em sólidos, acende ao tocar. No canhão vale para o projétil e no vórtice para a área.")]
        public bool incendiaria;
        public bool tempoProprio;
        [Range(.25f, 10)] public float segundosEmChamas = 3;
        public bool impulsoEspecial;
        [Range(0, 10)] public float impulso = 3.6f;
        public bool rachaduras;
        public Sprite rochaFria, rochaAcesa;
        [Range(0, 8), Tooltip("Segundos de corrida até o início do primeiro aviso.")]
        public float atraso;
        public bool erupcaoPropria;
        public ErupcaoFire erupcao = new ErupcaoFire();
        [Tooltip("Mesmo sem contato sólido, o jato pode acender. Requer Incendiária.")]
        public bool incendiarNaErupcao = true;
        [Range(-180, 180), Tooltip("Direção local, em graus. 0 = acima, -90 = direita.")]
        public float direcao;
        [Range(.4f, 12)] public float intervalo = 2.6f;
        [Range(1, 12)] public float velocidade = 5.5f;
        [Range(.2f, 5)] public float vida = 1.65f;
        [Range(1, 8)] public int simultaneos = 3;
        [Range(.3f, 5)] public float raio = 1.9f;
        [Range(0, 6)] public float atracao = 5.7f;
        [Range(.15f, 1.4f)] public float duracao = .64f;

        internal ArenaFire arena;
        public bool Emissor => tipo == TipoFire.MiniVolcano || tipo == TipoFire.FireGeyser;
        public float Escala
        {
            get
            {
                Vector3 s = transform.lossyScale;
                return Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
            }
        }
        public float Alcance(float valor) => Mathf.Clamp(valor * Escala, .1f, 6f);
        public Vector2 Eixo(float angulo) => (Vector2)(transform.rotation *
            (Quaternion.Euler(0, 0, angulo) * Vector3.up));
        public Vector2 Boca => (Vector2)transform.position + Eixo(direcao) * (.75f * Escala);
        public ErupcaoFire Configuracao(AjustesFire a) => erupcaoPropria || a == null ? erupcao : a.padrao;
        public bool Radial(ErupcaoFire e) => erupcaoPropria ? e.radial : tipo == TipoFire.MiniVolcano && e.radial;

        private void OnEnable()
        {
            if (tipo != TipoFire.VolcanicRock || !TryGetComponent(out SpriteRenderer sr)) return;
            Sprite arte = rachaduras ? rochaAcesa : rochaFria;
            if (arte != null) sr.sprite = arte;
        }

        private void OnCollisionEnter2D(Collision2D contato)
        {
            if (arena == null || !isActiveAndEnabled || contato.rigidbody == null ||
                !contato.rigidbody.TryGetComponent(out Bolinha bolinha)) return;
            arena.Contato(this, bolinha);
        }
    }
}
