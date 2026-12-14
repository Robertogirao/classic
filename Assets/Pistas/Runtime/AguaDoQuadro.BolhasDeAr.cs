using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    internal sealed partial class AguaDoQuadro
    {
        private const int MaximoDeBolhasDeAr = 4;
        private const float IntervaloEntreBolhas = 0.84f;
        private const float IntervaloParaRecaptura = 1.20f;
        private const float DuracaoDoEstouro = 0.22f;
        private const float FolgaParaSeparar = 0.025f;
        private const float AvancoMinimo = 0.035f;
        private const float TempoDeSubidaBloqueada = 0.32f;
        private static readonly float[] SaidasDeAr = { 0.43f, 0.32f, 0.51f, 0.69f, 0.32f, 0.70f, 0.60f, 0.44f, 0.30f };

        private enum EstadoDaBolha { Inativa, Livre, Carregando, Estourando }

        private sealed class BolhaDeAr
        {
            internal SpriteRenderer visual;
            internal EstadoDaBolha estado;
            internal Vector2 centro;
            internal float raio;
            internal float subida;
            internal float fase;
            internal float instanteDoEstouro;
            internal float expiraEm;
            internal PecaWater emissor;
            internal float alturaDoUltimoAvanco;
            internal float instanteDoUltimoAvanco;
            internal Bolinha passageira;
            internal readonly List<Collider2D> contatosIniciais = new List<Collider2D>(4);
        }

        private readonly HashSet<Bolinha> bolinhasTransportadas = new HashSet<Bolinha>();
        private readonly Dictionary<Bolinha, float> recapturaApos = new Dictionary<Bolinha, float>();
        private readonly List<RaycastHit2D> impactosDaBolha = new List<RaycastHit2D>(16);
        private readonly List<Collider2D> contatosDaBolha = new List<Collider2D>(16);
        private readonly ContactFilter2D filtroDasBolhas = new ContactFilter2D { useTriggers = false };
        private BolhaDeAr[] bolhasDeAr;
        private PhysicsScene2D fisicaDasBolhas;
        private Sprite spriteDaBolhaDeAr;
        private Material materialDaBolhaDeAr;
        private float proximoSopro;
        private int totalDeSopros;

        private void PrepararBolhasDeAr(int capacidade = MaximoDeBolhasDeAr, Texture2D textura = null, Shader shaderWater = null)
        {
            if (shaderWater == null) textura = Resources.Load<Texture2D>("Zappy/BolhaDeAr") ?? ArteDaAgua.Bolha;
            if (textura == null)
                return;

            spriteDaBolhaDeAr = Sprite.Create(textura, new Rect(0f, 0f, textura.width, textura.height),
                new Vector2(0.5f, 0.5f), textura.width, 0, SpriteMeshType.FullRect);
            materialDaBolhaDeAr = new Material(shaderWater != null ? shaderWater : ArteDaAgua.SpriteShader)
            { renderQueue = shaderWater != null ? 3000 : FilaDaAgua + 2 };
            SortingLayer[] camadas = SortingLayer.layers;
            fisicaDasBolhas = gameObject.scene.GetPhysicsScene2D();
            bolhasDeAr = new BolhaDeAr[capacidade];
            for (int i = 0; i < bolhasDeAr.Length; i++)
            {
                var suporte = new GameObject("Bolha de ar") { layer = gameObject.layer };
                suporte.transform.SetParent(transform, false);
                var visual = suporte.AddComponent<SpriteRenderer>();
                visual.sprite = spriteDaBolhaDeAr;
                visual.sharedMaterial = materialDaBolhaDeAr;
                visual.sortingLayerID = shaderWater != null ? 0 : camadas[camadas.Length - 1].id;
                visual.sortingOrder = shaderWater != null ? 9 : short.MaxValue;
                visual.enabled = false;
                bolhasDeAr[i] = new BolhaDeAr { visual = visual };
            }
        }

        private void AtualizarBolhasDeAr()
        {
            if (bolhasDeAr == null)
                return;

            float agora = Time.fixedTime;
            foreach (BolhaDeAr bolha in bolhasDeAr)
            {
                switch (bolha.estado)
                {
                    case EstadoDaBolha.Livre:
                        SubirBolhaLivre(bolha, agora);
                        break;
                    case EstadoDaBolha.Carregando:
                        SubirComBolinha(bolha, agora);
                        break;
                    case EstadoDaBolha.Estourando:
                        if (agora - bolha.instanteDoEstouro >= DuracaoDoEstouro)
                            bolha.estado = EstadoDaBolha.Inativa;
                        break;
                }
            }

            if (agora < proximoSopro)
                return;

            foreach (BolhaDeAr bolha in bolhasDeAr)
            {
                if (bolha.estado != EstadoDaBolha.Inativa)
                    continue;
                proximoSopro = agora + IntervaloEntreBolhas;
                SoprarBolha(bolha);
                return;
            }
        }

        private void SoprarBolha(BolhaDeAr bolha)
        {
            int sopro = totalDeSopros++;
            bool grande = (sopro & 1) == 0;
            float raio = grande ? 0.34f : 0.18f;
            float margem = raio + 0.06f;
            if (area.width <= margem * 2f || alturaDaAgua <= margem + raio)
                return;

            for (int tentativa = 0; tentativa < 3; tentativa++)
            {
                float faixa = SaidasDeAr[(sopro + tentativa) % SaidasDeAr.Length];
                float x = Mathf.Lerp(area.xMin + margem, area.xMax - margem, faixa);
                if (!EncontrarSaidaDeAr(x, raio, margem, out Vector2 centro))
                    continue;

                bolha.estado = EstadoDaBolha.Livre;
                bolha.centro = centro;
                bolha.raio = raio;
                bolha.subida = 3.22f * (grande ? 1f : 0.8f);
                bolha.fase = sopro * 1.66f;
                return;
            }
        }

        private bool EncontrarSaidaDeAr(float x, float raio, float margem, out Vector2 centro)
        {
            float baseDaPista = area.yMin + margem;
            float limite = Mathf.Min(baseDaPista + 0.9f, SuperficieDaBolha(x) - raio);
            for (float y = baseDaPista; y <= limite; y += 0.30f)
            {
                centro = new Vector2(x, y);
                if (PrimeiroContatoDaBolha(centro, centro, raio, null, out _) == null)
                    return true;
            }

            centro = default;
            return false;
        }

        private void SubirBolhaLivre(BolhaDeAr bolha, float agora)
        {
            float passo = Time.fixedDeltaTime;
            float deriva = Mathf.Sin(agora * 2.7f + bolha.fase) * 0.46f;
            Vector2 destino = bolha.centro + new Vector2(deriva, bolha.subida) * passo;
            float superficie = SuperficieDaBolha(destino.x);
            destino.y = Mathf.Min(destino.y, superficie - bolha.raio);

            Collider2D contato = PrimeiroContatoDaBolha(bolha.centro, destino, bolha.raio, null, out Vector2 centro);
            bolha.centro = centro;
            if (contato != null)
            {
                Rigidbody2D corpo = contato.attachedRigidbody;
                if (corpo != null && corpo.TryGetComponent(out Bolinha bolinha) && PodeCapturar(bolinha, agora))
                    Envolver(bolha, bolinha, agora);
                else
                    Estourar(bolha, agora);
                return;
            }

            if (destino.y + bolha.raio >= superficie - 0.001f)
                Estourar(bolha, agora);
        }

        private bool PodeCapturar(Bolinha bolinha, float agora)
        {
            return bolinha.Corpo.simulated && bolinha.Corpo.bodyType == RigidbodyType2D.Dynamic &&
                !bolinhasTransportadas.Contains(bolinha) &&
                (water == null || PermitirCapturaWater(bolinha)) &&
                (!recapturaApos.TryGetValue(bolinha, out float livreEm) || agora >= livreEm);
        }

        private void Envolver(BolhaDeAr bolha, Bolinha bolinha, float agora)
        {
            bolha.estado = EstadoDaBolha.Carregando;
            bolha.passageira = bolinha;
            bolha.centro = bolinha.Circulo.bounds.center;
            bolha.raio = Mathf.Max(bolha.raio, bolinha.Circulo.bounds.extents.x * 1.27f);
            bolha.alturaDoUltimoAvanco = bolha.centro.y;
            bolha.instanteDoUltimoAvanco = agora;
            bolha.contatosIniciais.Clear();
            ConsultarContatosDaBolha(bolha.centro, bolha.raio + FolgaParaSeparar);
            foreach (Collider2D contato in contatosDaBolha)
                if (ContaComoContato(contato, bolinha.Corpo))
                    bolha.contatosIniciais.Add(contato);

            bolinhasTransportadas.Add(bolinha);
            if (water != null) passagens[bolinha.IndiceDaLargada].capturas++;
            recapturaApos.Remove(bolinha);
            Vector2 velocidade = bolinha.Corpo.linearVelocity;
            bolinha.Corpo.linearVelocity = new Vector2(velocidade.x * 0.40f, Mathf.Max(velocidade.y, 0.35f));
        }

        private void SubirComBolinha(BolhaDeAr bolha, float agora)
        {
            Bolinha passageira = bolha.passageira;
            if (passageira == null || !passageira.Corpo.simulated || passageira.Corpo.bodyType != RigidbodyType2D.Dynamic)
            {
                Estourar(bolha, agora, frear: false);
                return;
            }

            Rigidbody2D corpo = passageira.Corpo;
            Vector2 centro = passageira.Circulo.bounds.center;
            Vector2 anterior = bolha.centro;
            bolha.centro = centro;
            // O retorno da pista pode reposicionar a bolinha entre passos de física.
            if ((centro - anterior).sqrMagnitude > 1.44f)
            {
                Estourar(bolha, agora, frear: false);
                return;
            }

            bool atingiuSuperficie = centro.y + bolha.raio >= SuperficieDaBolha(centro.x);
            if (atingiuSuperficie || PrimeiroContatoDaBolha(anterior, centro, bolha.raio, corpo, out _, bolha.contatosIniciais) != null)
            {
                Estourar(bolha, agora);
                return;
            }

            if (SubidaBloqueada(bolha, agora))
            {
                Estourar(bolha, agora);
                return;
            }

            float deriva = Mathf.Sin(agora * 2.7f + bolha.fase) * 0.23f;
            var velocidadeAlvo = new Vector2(deriva, bolha.subida * 1.05f);
            float resposta = Mathf.Min(11f, 1f / Time.fixedDeltaTime);
            Vector2 aceleracao = (velocidadeAlvo - corpo.linearVelocity) * resposta - Physics2D.gravity * corpo.gravityScale;
            corpo.AddForce(aceleracao * corpo.mass, ForceMode2D.Force);
        }

        private float SuperficieDaBolha(float x) => area.yMin + AlturaDaSuperficie(x - area.xMin, TempoDaSuperficie);

        private bool SubidaBloqueada(BolhaDeAr bolha, float agora)
        {
            if (water == null && bolha.contatosIniciais.Count == 0)
                return false;

            // A varredura já passou. Um contato da captura volta a contar depois que a bolha se afasta dele.
            ConsultarContatosDaBolha(bolha.centro, bolha.raio + FolgaParaSeparar);
            for (int i = bolha.contatosIniciais.Count - 1; i >= 0; i--)
                if (!contatosDaBolha.Contains(bolha.contatosIniciais[i]))
                    bolha.contatosIniciais.RemoveAt(i);

            if (bolha.centro.y - bolha.alturaDoUltimoAvanco >= AvancoMinimo)
            {
                bolha.alturaDoUltimoAvanco = bolha.centro.y;
                bolha.instanteDoUltimoAvanco = agora;
            }
            return (water != null || bolha.contatosIniciais.Count > 0) && agora - bolha.instanteDoUltimoAvanco >= TempoDeSubidaBloqueada;
        }

        private void ConsultarContatosDaBolha(Vector2 centro, float raio)
        {
            contatosDaBolha.Clear();
            fisicaDasBolhas.OverlapCircle(centro, raio, filtroDasBolhas, contatosDaBolha);
        }

        private Collider2D PrimeiroContatoDaBolha(Vector2 origem, Vector2 destino, float raio, Rigidbody2D ignorar,
            out Vector2 centro, List<Collider2D> contatosIniciais = null)
        {
            centro = destino;
            Vector2 caminho = destino - origem;
            float comprimento = caminho.magnitude;
            if (comprimento > 0.0001f)
            {
                impactosDaBolha.Clear();
                fisicaDasBolhas.CircleCast(origem, raio, caminho / comprimento, comprimento, filtroDasBolhas, impactosDaBolha);
                Collider2D primeiro = null;
                float distancia = float.PositiveInfinity;
                foreach (RaycastHit2D impacto in impactosDaBolha)
                {
                    if (!ContaComoContato(impacto.collider, ignorar, contatosIniciais) || impacto.distance >= distancia)
                        continue;
                    primeiro = impacto.collider;
                    distancia = impacto.distance;
                    centro = impacto.centroid;
                }
                if (primeiro != null)
                    return primeiro;
            }

            ConsultarContatosDaBolha(destino, raio);
            foreach (Collider2D contato in contatosDaBolha)
                if (ContaComoContato(contato, ignorar, contatosIniciais))
                    return contato;
            return null;
        }

        private static bool ContaComoContato(Collider2D colisor, Rigidbody2D ignorar, List<Collider2D> contatosIniciais = null) =>
            colisor != null && !colisor.isTrigger && (ignorar == null || colisor.attachedRigidbody != ignorar) &&
            (contatosIniciais == null || !contatosIniciais.Contains(colisor));

        private void Estourar(BolhaDeAr bolha, float agora, bool frear = true)
        {
            Bolinha bolinha = bolha.passageira;
            bolinhasTransportadas.Remove(bolinha);
            if (bolinha != null)
            {
                recapturaApos[bolinha] = agora + (water != null
                    ? Mathf.Clamp(water.protecaoAposEstouro, .5f, 10f) : IntervaloParaRecaptura);
                if (frear)
                {
                    Vector2 velocidade = bolinha.Corpo.linearVelocity;
                    bolinha.Corpo.linearVelocity = new Vector2(velocidade.x, Mathf.Min(0f, velocidade.y));
                }
            }
            bolha.contatosIniciais.Clear();
            bolha.passageira = null;
            bolha.instanteDoEstouro = agora;
            bolha.estado = EstadoDaBolha.Estourando;
        }

        private void DesenharBolhasDeAr()
        {
            if (bolhasDeAr == null)
                return;

            bool corridaAtiva = pista != null && pista.isActiveAndEnabled && !pista.RodadaConcluida;
            foreach (BolhaDeAr bolha in bolhasDeAr)
            {
                bolha.visual.enabled = corridaAtiva && bolha.estado != EstadoDaBolha.Inativa;
                if (!bolha.visual.enabled)
                    continue;

                Vector2 centro = bolha.centro;
                float raio = bolha.raio;
                float opacidade = 0.92f;
                if (bolha.estado == EstadoDaBolha.Carregando && bolha.passageira != null)
                {
                    CircleCollider2D circulo = bolha.passageira.Circulo;
                    centro = circulo.transform.TransformPoint(circulo.offset);
                    opacidade = 1f;
                }
                else if (bolha.estado == EstadoDaBolha.Estourando)
                {
                    float progresso = Mathf.Clamp01((Time.time - bolha.instanteDoEstouro) / DuracaoDoEstouro);
                    raio *= Mathf.Lerp(1f, 1.54f, progresso);
                    opacidade = (1f - progresso) * (1f - progresso);
                }

                bolha.visual.transform.position = new Vector3(centro.x, centro.y, transform.position.z);
                bolha.visual.transform.localScale = new Vector3(raio * 2f, raio * 2f, 1f);
                bolha.visual.color = new Color(1f, 1f, 1f, opacidade);
            }
        }
    }
}
