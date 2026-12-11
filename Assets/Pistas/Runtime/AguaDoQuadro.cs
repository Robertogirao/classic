using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    [Serializable]
    public struct EnchimentoDaPista
    {
        [Min(0.1f), Tooltip("Segundos que a água leva para atingir o nível final antes da largada.")]
        public float segundos;
        [Range(0f, 1f), Tooltip("Fração da altura da arena ocupada pela água ao terminar de encher.")]
        public float nivelFinal;
        [Range(0f, 0.9f), Tooltip("Fração da gravidade compensada em uma bolinha totalmente submersa.")]
        public float empuxo;
        [Min(0f), Tooltip("Quanto a água desacelera as bolinhas submersas.")]
        public float resistencia;
        [Tooltip("Cria bolhas de ar que capturam bolinhas e as levam para cima.")]
        public bool bolhasAscendentes;

        public static EnchimentoDaPista Padrao => new EnchimentoDaPista
        {
            segundos = 3.2f,
            nivelFinal = 0.86f,
            empuxo = 0.36f,
            resistencia = 1.2f
        };

        public bool Ativo => segundos > 0f && !float.IsInfinity(segundos) && nivelFinal > 0f;
    }

    [AddComponentMenu("")]
    internal sealed partial class AguaDoQuadro : MonoBehaviour
    {
        private TesteDaPista pista;
        private Rect area;
        private EnchimentoDaPista ajustes;
        private float alturaDaAgua;
        private bool aplicarForcas;

        internal static AguaDoQuadro Criar(TesteDaPista pista, Camera camera, EnchimentoDaPista ajustes)
        {
            if (camera == null || !camera.orthographic)
                return null;

            Scene cena = pista.gameObject.scene;
            SpriteRenderer fundo = EnquadramentoDaPista.ObterFundoVisivel(camera, cena);
            Rect area = AreaDaAgua(camera, cena, fundo);
            if (area.width <= 0f || area.height <= 0f || ArteDaAgua.SpriteShader == null)
                return null;

            var objeto = new GameObject("Água do quadro")
            {
                layer = fundo != null ? fundo.gameObject.layer : pista.gameObject.layer
            };
            SceneManager.MoveGameObjectToScene(objeto, cena);
            objeto.transform.position = new Vector3(area.xMin, area.yMin,
                fundo != null ? fundo.transform.position.z : pista.transform.position.z);

            var agua = objeto.AddComponent<AguaDoQuadro>();
            agua.pista = pista;
            agua.area = area;
            agua.ajustes = ajustes;
            agua.CriarVisual();
            agua.PrepararAguaNaInterface(camera);
            if (ajustes.bolhasAscendentes)
                agua.PrepararBolhasDeAr();
            return agua;
        }

        private static Rect AreaDaAgua(Camera camera, Scene cena, SpriteRenderer fundo)
        {
            if (ContencaoDaArena.EncontrarArena(cena, out BoxCollider2D esquerda, out BoxCollider2D direita) is Transform arena)
            {
                Bounds e = esquerda.bounds;
                Bounds d = direita.bounds;
                float topo = ContencaoDaArena.ObterTetoDaArena(arena, out BoxCollider2D teto)
                    ? teto.bounds.min.y : Mathf.Min(e.max.y, d.max.y);
                float baseDaPista = fundo != null ? fundo.bounds.min.y : Mathf.Min(e.min.y, d.min.y);
                if (d.min.x > e.max.x && topo > baseDaPista)
                    return Rect.MinMaxRect(e.max.x, baseDaPista, d.min.x, topo);
            }

            if (fundo != null && fundo.bounds.size.x > 0f && fundo.bounds.size.y > 0f)
                return Rect.MinMaxRect(fundo.bounds.min.x, fundo.bounds.min.y, fundo.bounds.max.x, fundo.bounds.max.y);

            Vector3 centro = camera.transform.position;
            float meiaAltura = camera.orthographicSize;
            float meiaLargura = meiaAltura * camera.aspect;
            return Rect.MinMaxRect(centro.x - meiaLargura, centro.y - meiaAltura,
                centro.x + meiaLargura, centro.y + meiaAltura);
        }

        internal IEnumerator EncherAntesDaLargada(float esperaNaLargada)
        {
            float inicio = Time.unscaledTime;
            float duracao = Mathf.Max(ajustes.segundos, esperaNaLargada);
            float alturaFinal = area.height * Mathf.Clamp01(ajustes.nivelFinal);
            while (this != null && pista != null && pista.isActiveAndEnabled)
            {
                float tempo = Time.unscaledTime - inicio;
                alturaDaAgua = Mathf.SmoothStep(0f, alturaFinal, Mathf.Clamp01(tempo / ajustes.segundos));
                if (tempo >= duracao)
                    break;
                yield return null;
            }
            // Mostra o nível já completo com as bolinhas ainda presas por um quadro.
            yield return null;
            aplicarForcas = true;
        }

        private void FixedUpdate()
        {
            if (!aplicarForcas || pista == null || !pista.isActiveAndEnabled || pista.RodadaConcluida)
                return;

            AtualizarBolhasDeAr();
            float nivel = area.yMin + alturaDaAgua;
            float empuxo = Mathf.Clamp(ajustes.empuxo, 0f, 0.9f);
            float resistencia = Mathf.Clamp(ajustes.resistencia, 0f, 1f / Time.fixedDeltaTime);
            foreach (Bolinha bolinha in pista.BolinhasEmPista)
            {
                if (bolinha == null || !bolinha.Corpo.simulated || bolinhasTransportadas.Contains(bolinha))
                    continue;

                Bounds esfera = bolinha.Circulo.bounds;
                if (esfera.size.y <= 0f || esfera.center.x < area.xMin || esfera.center.x > area.xMax || esfera.max.y < area.yMin)
                    continue;

                float submersao = Mathf.Clamp01((nivel - esfera.min.y) / esfera.size.y);
                if (submersao <= 0f)
                    continue;

                Rigidbody2D corpo = bolinha.Corpo;
                Vector2 aceleracao = -Physics2D.gravity * (corpo.gravityScale * empuxo)
                    - corpo.linearVelocity * resistencia;
                corpo.AddForce(aceleracao * (corpo.mass * submersao), ForceMode2D.Force);
            }
        }
    }
}
