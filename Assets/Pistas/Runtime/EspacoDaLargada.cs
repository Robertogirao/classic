using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    internal sealed class EspacoDaLargada
    {
        private const float Folga = 0.01f;
        private const float ToleranciaDaBorda = 0.0001f;
        private readonly List<Collider2D> contatos = new List<Collider2D>();

        internal readonly struct Consulta
        {
            private readonly CircleCollider2D circulo;
            private readonly PhysicsScene2D fisica;
            private readonly ContactFilter2D filtro;
            private readonly List<Collider2D> contatos;
            private readonly bool pontoUnico;

            internal readonly float RaioDoColisor;
            internal float Raio => RaioDoColisor + Folga;
            internal readonly Vector2 Deslocamento;

            internal Consulta(CircleCollider2D circulo, List<Collider2D> contatos, bool pontoUnico)
            {
                this.circulo = circulo;
                this.contatos = contatos;
                this.pontoUnico = pontoUnico;
                Transform referencia = circulo.transform;
                Vector3 escala = referencia.lossyScale;
                RaioDoColisor = circulo.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.y));
                Deslocamento = Quaternion.Inverse(referencia.rotation) * referencia.TransformVector(circulo.offset);
                fisica = circulo.gameObject.scene.GetPhysicsScene2D();
                int camada = circulo.gameObject.layer;
                int mascara = Physics2D.GetLayerCollisionMask(camada);
                var filtroDeCamadas = new ContactFilter2D();
                filtroDeCamadas.SetLayerMask(pontoUnico ? mascara | (1 << camada) : mascara);
                filtro = filtroDeCamadas;
            }

            internal bool EstaLivre(Vector3 candidata, bool alternativa)
            {
                ContactFilter2D filtroDaConsulta = filtro;
                filtroDaConsulta.useTriggers = pontoUnico || alternativa;
                fisica.OverlapCircle((Vector2)candidata + Deslocamento, Raio, filtroDaConsulta, contatos);
                foreach (Collider2D contato in contatos)
                {
                    if (contato == circulo)
                        continue;
                    if (contato.TryGetComponent(out Bolinha _))
                    {
                        if (pontoUnico)
                            return false;
                        if (!alternativa)
                            continue;
                    }
                    if (!Physics2D.GetIgnoreCollision(circulo, contato))
                        return false;
                }

                return true;
            }
        }

        internal Consulta Consultar(CircleCollider2D circulo, bool pontoUnico = false) =>
            new Consulta(circulo, contatos, pontoUnico);

        internal static bool DentroDaArea(Vector3 candidata, Rect limite) =>
            candidata.x >= limite.xMin - ToleranciaDaBorda && candidata.x <= limite.xMax + ToleranciaDaBorda &&
            candidata.y >= limite.yMin - ToleranciaDaBorda && candidata.y <= limite.yMax + ToleranciaDaBorda;

        internal bool TentarEncontrar(CircleCollider2D circulo, Vector3 preferida, float espacamento, Rect? areaDaArena,
            Vector2? evitar, out Vector3 posicao, bool procurarAlternativa = true, bool pontoUnico = false,
            bool exigirLivre = false)
        {
            Consulta consulta = Consultar(circulo, pontoUnico);
            bool EstaLivre(Vector3 candidata, bool alternativa) =>
                (!evitar.HasValue || (Vector2)candidata != evitar.Value) &&
                (!areaDaArena.HasValue || DentroDaArea(candidata, areaDaArena.Value)) &&
                consulta.EstaLivre(candidata, alternativa);

            posicao = preferida;
            if (EstaLivre(preferida, alternativa: exigirLivre))
                return true;
            if (pontoUnico || !procurarAlternativa)
                return false;

            // Procura para os lados ou acima da fileira, sem adiantar a bolinha no percurso.
            float passo = Mathf.Max(consulta.Raio, espacamento * 0.5f);
            Rect area = areaDaArena ?? new Rect(preferida.x - 24 * passo, preferida.y, 48 * passo, 12 * passo);
            int esquerda = Mathf.CeilToInt((preferida.x - area.xMin) / passo);
            int direita = Mathf.CeilToInt((area.xMax - preferida.x) / passo);
            int acima = Mathf.CeilToInt((area.yMax - preferida.y) / passo);
            int lateral = Mathf.Max(esquerda, direita);

            // As alternativas também precisam estar livres de chegadas e pontos de retorno.
            for (int distancia = 1; distancia <= lateral + acima; distancia++)
            {
                for (int linha = Mathf.Max(0, distancia - lateral); linha <= Mathf.Min(distancia, acima); linha++)
                {
                    int coluna = distancia - linha;
                    float y = Mathf.Min(area.yMax, preferida.y + linha * passo);
                    if (coluna <= esquerda)
                    {
                        posicao = new Vector3(Mathf.Max(area.xMin, preferida.x - coluna * passo), y, preferida.z);
                        if (EstaLivre(posicao, alternativa: true))
                            return true;
                    }
                    if (coluna > 0 && coluna <= direita)
                    {
                        posicao = new Vector3(Mathf.Min(area.xMax, preferida.x + coluna * passo), y, preferida.z);
                        if (EstaLivre(posicao, alternativa: true))
                            return true;
                    }
                }
            }

            posicao = preferida;
            return false;
        }
    }
}
