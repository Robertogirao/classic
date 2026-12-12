using UnityEngine;

namespace PistasModulares
{
    [AddComponentMenu("Pistas/Movimento de Obstáculo")]
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody2D))]
    public sealed partial class MovimentoDeObstaculo : MonoBehaviour
    {
        public enum Movimento
        {
            [InspectorName("Vai e vem horizontal")] Horizontal,
            [InspectorName("Sobe e desce")] Vertical,
            [InspectorName("Vai e vem diagonal")] Diagonal,
            [InspectorName("Giro contínuo")] Giro,
            [InspectorName("Balanço")] Balanco,
            [InspectorName("Vai e vem horizontal + giro")] HorizontalComGiro,
            [InspectorName("Personalizado")] Personalizado,
            [InspectorName("Escala pulsante")] EscalaPulsante,
            [InspectorName("Órbita")] Orbita,
            [InspectorName("Giro em passos")] GiroEmPassos,
            [InspectorName("Trajeto por pontos")] TrajetoPorPontos,
            [InspectorName("Vai e vem com pausa")] VaiEVemComPausa,
            [InspectorName("Recuo ao toque")] RecuoAoToque
        }

        [System.Flags]
        public enum Efeitos
        {
            [InspectorName("Nenhum")] Nenhum = 0,
            [InspectorName("Horizontal")] Horizontal = 1,
            [InspectorName("Vertical")] Vertical = 2,
            [InspectorName("Giro contínuo")] Giro = 4,
            [InspectorName("Balanço")] Balanco = 8,
            [InspectorName("Todos")] Todos = Horizontal | Vertical | Giro | Balanco
        }

        [System.Serializable]
        public sealed class Configuracao
        {
            public Movimento predefinicao;
            public Efeitos efeitosPersonalizados = Efeitos.Horizontal | Efeitos.Giro;
            [Min(0f)] public float distancia = 1.5f;
            [Min(0.2f)] public float duracaoDoCiclo = 3f;
            public float grausPorSegundo = 90f;
            [Range(0f, 180f)] public float anguloDoBalanco = 40f;
            public Ajustes ajustes = new Ajustes();
        }

        [SerializeField] private Movimento predefinicao;
        [SerializeField, Tooltip("No modo Personalizado, selecione um ou mais efeitos.")]
        private Efeitos efeitosPersonalizados = Efeitos.Horizontal | Efeitos.Giro;
        [SerializeField, Min(0f), Tooltip("Distância do centro até cada ponta do percurso.")]
        private float distancia = 1.5f;
        [SerializeField, Min(0.2f), Tooltip("Tempo de um ciclo completo do vai e vem ou balanço.")]
        private float duracaoDoCiclo = 3f;
        [SerializeField, Tooltip("Velocidade do giro, inclusive no movimento combinado. Um valor negativo inverte o sentido.")]
        private float grausPorSegundo = 90f;
        [SerializeField, Range(0f, 180f), Tooltip("Ângulo máximo do balanço para cada lado.")]
        private float anguloDoBalanco = 40f;
        [SerializeField] private Ajustes ajustes = new Ajustes();

        private Rigidbody2D corpo;
        private Vector2 centro;
        private float anguloInicial;
        private float fase;
        private float giroPersonalizado;

        public void ConfigurarGiro()
        {
            predefinicao = Movimento.Giro;
        }

        public void Configurar(Configuracao configuracao)
        {
            predefinicao = configuracao.predefinicao;
            efeitosPersonalizados = configuracao.efeitosPersonalizados;
            distancia = configuracao.distancia;
            duracaoDoCiclo = configuracao.duracaoDoCiclo;
            grausPorSegundo = configuracao.grausPorSegundo;
            anguloDoBalanco = configuracao.anguloDoBalanco;
            ajustes = configuracao.ajustes?.Copiar() ?? new Ajustes();
        }

        public Configuracao CopiarConfiguracao() => new Configuracao
        {
            predefinicao = predefinicao,
            efeitosPersonalizados = efeitosPersonalizados,
            distancia = distancia,
            duracaoDoCiclo = duracaoDoCiclo,
            grausPorSegundo = grausPorSegundo,
            anguloDoBalanco = anguloDoBalanco,
            ajustes = ajustes?.Copiar() ?? new Ajustes()
        };

        private void OnEnable()
        {
            if ((TryGetComponent(out PecaGiratoria giro) && giro.enabled) ||
                (TryGetComponent(out PlataformaVaiEVem plataforma) && plataforma.enabled))
            {
                Debug.LogWarning("Desative o movimento original da peça para usar Movimento de Obstáculo.", this);
                enabled = false;
                return;
            }

            corpo = GetComponent<Rigidbody2D>();
            corpo.bodyType = RigidbodyType2D.Kinematic;
            corpo.interpolation = RigidbodyInterpolation2D.Interpolate;
            centro = corpo.position;
            anguloInicial = corpo.rotation;
            fase = 0f;
            giroPersonalizado = 0f;
            PrepararPredefinicoes();
        }

        private void FixedUpdate()
        {
            if (AtualizarPredefinicoes())
                return;

            if (predefinicao == Movimento.Giro)
            {
                corpo.MoveRotation(corpo.rotation + grausPorSegundo * Time.fixedDeltaTime);
                return;
            }

            fase = Mathf.Repeat(fase + Time.fixedDeltaTime / Mathf.Max(0.2f, duracaoDoCiclo), 1f);
            float onda = Mathf.Sin(fase * 2f * Mathf.PI);
            if (predefinicao == Movimento.Personalizado)
            {
                AplicarEfeitos(onda);
                return;
            }
            if (predefinicao == Movimento.Balanco)
            {
                corpo.MoveRotation(anguloInicial + anguloDoBalanco * onda);
                return;
            }

            Vector2 posicao = centro + Direcao() * (distancia * onda);
            if (predefinicao == Movimento.HorizontalComGiro)
                corpo.MovePositionAndRotation(posicao, corpo.rotation + grausPorSegundo * Time.fixedDeltaTime);
            else
                corpo.MovePosition(posicao);
        }

        private bool Usa(Efeitos efeito)
        {
            return (efeitosPersonalizados & efeito) != 0;
        }

        private void AplicarEfeitos(float onda)
        {
            Vector2 direcao = Direcao();
            bool desloca = direcao != Vector2.zero || Usa(EfeitosAdicionais.Orbita | EfeitosAdicionais.TrajetoPorPontos |
                EfeitosAdicionais.VaiEVemComPausa) || (recuando && Usa(EfeitosAdicionais.RecuoAoToque));
            bool gira = Usa(Efeitos.Giro);
            bool balanca = Usa(Efeitos.Balanco);
            bool giraEmPassos = Usa(EfeitosAdicionais.GiroEmPassos);
            if (gira)
                giroPersonalizado = Mathf.Repeat(giroPersonalizado + grausPorSegundo * Time.fixedDeltaTime, 360f);

            Vector2 posicao = centro + direcao * (Finito(distancia) * onda);
            if (desloca)
                posicao += DeslocamentoDosEfeitosAdicionais();
            float angulo = anguloInicial + giroPersonalizado + (balanca ? anguloDoBalanco * onda : 0f);
            if (giraEmPassos)
                angulo = AnguloMaisProximo(angulo + RotacaoEmPassos());

            bool rotaciona = gira || balanca || giraEmPassos;
            if (desloca && rotaciona)
                corpo.MovePositionAndRotation(posicao, angulo);
            else if (rotaciona)
                corpo.MoveRotation(angulo);
            else if (desloca)
                corpo.MovePosition(posicao);
        }

        private Vector2 Direcao()
        {
            switch (predefinicao)
            {
                case Movimento.Vertical: return Vector2.up;
                case Movimento.Diagonal: return Vector2.one.normalized;
                case Movimento.Personalizado:
                    return new Vector2(Usa(Efeitos.Horizontal) ? 1f : 0f, Usa(Efeitos.Vertical) ? 1f : 0f).normalized;
                default: return Vector2.right;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origem = Application.isPlaying && corpo != null
                ? new Vector3(centro.x, centro.y, transform.position.z)
                : transform.position;
            if (DesenharGizmosDaPredefinicao(origem) || predefinicao == Movimento.Giro || predefinicao == Movimento.Balanco)
                return;

            Vector2 direcao = Direcao();
            if (direcao == Vector2.zero)
                return;

            Vector3 limite = direcao * distancia;
            Gizmos.color = new Color32(183, 112, 255, 255);
            Gizmos.DrawLine(origem - limite, origem + limite);
        }
    }
}
