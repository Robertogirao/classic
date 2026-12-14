using UnityEngine;

namespace PistasModulares
{
    public enum TipoWater
    {
        CoralReef, Anchor, GiantShell, Shipwreck, Seaweed, Starfish, Jellyfish, Propeller, BubbleVent,
        Whirlpool, CorrenteLocal, SaidaDeAr
    }

    [DisallowMultipleComponent, AddComponentMenu("Pistas/WATER/Peça ou região")]
    public sealed class PecaWater : MonoBehaviour
    {
        public TipoWater tipo;
        public bool gerarCorrente = true;
        [Tooltip("Raio em unidades locais. Acompanha o maior eixo da escala da peça.")]
        [Range(.25f, 5)] public float raio = 1.6f;
        public CorrenteWater corrente = new CorrenteWater { intensidade = 3.75f, intervalo = 1.6f };
        [Tooltip("Deslocamento local da saída. Para uma fonte livre, use zero.")]
        public Vector2 boca;
        [Range(0f, 4f)] public float larguraDaSaida;
        public bool emissaoPropria;
        public EmissaoWater emissao = EmissaoWater.Padrao;
        [Range(0, 6)] public float atracao = 4.5f;
        [Range(.15f, 1.4f)] public float segundosDeInfluencia = .8f;
        public bool rebatedor = true;
        public PhysicsMaterial2D materialElastico;
        public PhysicsMaterial2D materialNormal;
        private Collider2D campanula;
        private PhysicsMaterial2D anterior;
        public bool Fonte => tipo == TipoWater.BubbleVent || tipo == TipoWater.SaidaDeAr;
        public bool Corrente => tipo == TipoWater.CorrenteLocal || (tipo == TipoWater.Propeller && gerarCorrente);
        public float Alcance
        {
            get
            {
                Vector3 s = transform.lossyScale;
                return Mathf.Clamp(raio * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y)), .1f, 6f);
            }
        }
        public Vector2 Origem(float u) => transform.TransformPoint(boca +
            Vector2.right * ((u - .5f) * Mathf.Clamp(larguraDaSaida, 0, 4)));

        private void OnEnable()
        {
            if (tipo != TipoWater.Jellyfish || !TryGetComponent(out campanula)) return;
            anterior = campanula.sharedMaterial;
            PhysicsMaterial2D material = rebatedor ? materialElastico : materialNormal;
            if (material != null) campanula.sharedMaterial = material;
        }

        private void OnDisable()
        {
            if (campanula != null) campanula.sharedMaterial = anterior;
            campanula = null;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!enabled) return;
            if (Fonte)
            {
                Gizmos.color = new Color(.4f, .96f, 1f, .9f);
                Gizmos.DrawLine(Origem(0), Origem(1));
                Gizmos.DrawWireSphere(Origem(.5f), .12f);
                Gizmos.DrawLine(Origem(.5f), Origem(.5f) + Vector2.up * .55f);
            }
            if (Corrente || tipo == TipoWater.Whirlpool)
            {
                Gizmos.color = Corrente ? new Color(.1f, .96f, .87f, .72f) : new Color(.63f, .56f, 1f, .85f);
                Vector2 p = transform.position;
                Gizmos.DrawWireSphere(p, Alcance);
                if (!Corrente) return;
                Vector2 seta = Vector2.right * (corrente.direcao == SentidoWater.Esquerda ? -1 : 1);
                Vector2 ponta = p + seta * Alcance;
                Gizmos.DrawLine(p, ponta);
                Gizmos.DrawLine(ponta, ponta + (Vector2.up - seta) * .15f);
                Gizmos.DrawLine(ponta, ponta - (Vector2.up + seta) * .15f);
            }
        }
#endif
    }
}
