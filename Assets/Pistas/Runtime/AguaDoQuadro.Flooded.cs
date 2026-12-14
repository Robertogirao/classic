using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    // O sistema antigo continua com aplicarForcas e o pré-enchimento originais.
    // Aqui a mesma superfície e o transporte por CircleCast são dirigidos pela cena WATER.
    internal sealed partial class AguaDoQuadro
    {
        private sealed class Regiao
        {
            public PecaWater peca;
            public Vector2 centro;
            public float raio, fluxo, proxima;
            public bool ligada;
            public int seq;
        }

        private AjustesWater water;
        private PassagemWater[] passagens;
        private Vector2[] anteriores;
        private Regiao[] regioes;
        private int primeiraFonte;
        private SetasWater setas;

        internal static AguaDoQuadro MontarWater(TesteDaPista alvo, AjustesWater config, Texture2D textura)
        {
            Camera camera = Camera.main;
            Scene cena = alvo.gameObject.scene;
            Shader shader = Shader.Find("Sprites/Default");
            if (camera == null || !camera.orthographic || shader == null || camera.gameObject.scene != cena ||
                ContencaoDaArena.EncontrarArena(cena, out _, out _) == null) return null;
            Rect a = AreaDaAgua(camera, cena, null);
            if (a.width <= 0f || a.height <= 0f) return null;

            var objeto = new GameObject("WATER • Flooded Arena") { layer = alvo.gameObject.layer };
            SceneManager.MoveGameObjectToScene(objeto, cena);
            objeto.transform.position = new Vector3(a.xMin, a.yMin, 0f);
            var sistema = objeto.AddComponent<AguaDoQuadro>();
            sistema.area = a;
            sistema.pista = alvo;
            sistema.PrepararWater(config ?? new AjustesWater(), textura, shader);
            return sistema;
        }

        private void PrepararWater(AjustesWater config, Texture2D textura, Shader shader)
        {
            water = config;
            passagens = new PassagemWater[TesteDaPista.MaximoDeBolinhas];
            anteriores = new Vector2[passagens.Length];
            var lista = new List<Regiao>();
            int fontes = 0;
            foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
                foreach (PecaWater peca in raiz.GetComponentsInChildren<PecaWater>(true))
                {
                    if (!peca.Fonte && !peca.Corrente && peca.tipo != TipoWater.Whirlpool) continue;
                    lista.Add(new Regiao { peca = peca, seq = lista.Count + 1 });
                    if (peca.Fonte) fontes++;
                }
            regioes = lista.ToArray();
            CriarVisual(shader);
            // O gradiente vem atrás de sensores, retratos e obstáculos, sobre o wallpaper.
            visual.sortingLayerID = 0;
            visual.sortingOrder = -5;
            material.renderQueue = 3000;
            setas = new SetasWater(transform, material, regioes.Length);
            if (fontes > 0 && config.bolhas)
            {
                if (textura == null) Debug.LogWarning("WATER • atribua a textura BolhaDeAr no componente da arena.", pista);
                else PrepararBolhasDeAr(Mathf.Clamp(config.limiteTotal, 1, 16), textura, shader);
            }
        }

        // Durante a espera atualiza só a superfície. A física, os emissores e as proteções
        // passam a usar o relógio da prova apenas após a liberação das bolinhas.
        internal void MostrarEnchimento(float tempo) => alturaDaAgua = area.height * water.Nivel(tempo);

        internal void SimularWater(float t)
        {
            float dt = Time.fixedDeltaTime;
            alturaDaAgua = area.height * water.NivelDaProva;
            float nivel = area.yMin + alturaDaAgua;
            float atividade = water.Atividade(t);
            float geral = water.correntes ? water.correnteGeral.Valor(t) : 0f;
            setas.Iniciar(area, alturaDaAgua, geral * atividade, t);
            foreach (Regiao r in regioes)
            {
                PecaWater p = r.peca;
                r.ligada = p != null && p.isActiveAndEnabled;
                if (!r.ligada) continue;
                r.centro = p.transform.position;
                r.raio = p.Alcance;
                r.fluxo = water.correntes && p.Corrente ? p.corrente.Valor(t) : 0f;
                if (r.fluxo != 0f) setas.Local(r.centro, r.raio, r.fluxo * atividade, t);
            }
            setas.Publicar();
            if (bolhasDeAr != null) MoverBolhasWater(Time.fixedTime, atividade);
            Vector2 gravidade = Physics2D.gravity;
            foreach (Bolinha b in pista.BolinhasEmPista)
            {
                if (b == null || !b.Corpo.simulated || b.Corpo.bodyType != RigidbodyType2D.Dynamic) continue;
                Bounds limites = b.Circulo.bounds;
                Vector2 pos = limites.center;
                int id = b.IndiceDaLargada;
                ref PassagemWater estado = ref passagens[id];
                bool voltou = (pos - anteriores[id]).sqrMagnitude > 1.44f;
                anteriores[id] = pos;
                if (voltou) estado.imersao = 0f;
                if (estado.PrecisaRetornar(pos.y, t, water.retornoSemProgresso, voltou))
                {
                    pista.PedirRetorno(b);
                    continue;
                }
                bool dentro = alturaDaAgua > .001f && area.Contains(pos);
                estado.imersao = water.Imersao(estado.imersao, dentro ? nivel - pos.y : -10f, limites.extents.y, dt);
                if (estado.imersao <= 0f || atividade <= 0f || bolinhasTransportadas.Contains(b))
                {
                    estado.Girar(default, 0, 0, 0, t);
                    continue;
                }

                // O fluxo cai até zero nos últimos centímetros antes dos sensores.
                float espaco = Mathf.SmoothStep(0, 1, (pos.y - area.yMin - .62f) / .8f);
                float corrente = geral;
                float maior = 0f;
                Regiao vortex = null;
                foreach (Regiao r in regioes)
                {
                    if (!r.ligada || r.peca.Fonte) continue;
                    float peso = 1f - (pos - r.centro).sqrMagnitude / (r.raio * r.raio);
                    if (peso <= 0f) continue;
                    corrente += r.fluxo * peso;
                    if (r.peca.tipo == TipoWater.Whirlpool && r.peca.atracao > 0 && peso > maior)
                    {
                        vortex = r;
                        maior = peso;
                    }
                }
                Vector2 giro = vortex == null ? estado.Girar(default, 0f, 0f, 0f, t)
                    : estado.Girar(vortex.centro - pos, vortex.raio, vortex.peca.atracao, vortex.peca.segundosDeInfluencia, t);
                Rigidbody2D corpo = b.Corpo;
                Vector2 aceleracao = water.Aceleracao(corpo.linearVelocity, gravidade * corpo.gravityScale,
                    estado.imersao, corrente * espaco, giro * espaco, atividade, dt);
                corpo.AddForce(aceleracao * corpo.mass, ForceMode2D.Force);
            }
        }

        private bool PermitirCapturaWater(Bolinha b)
        {
            Bounds esfera = b.Circulo.bounds;
            return b.transform.IsChildOf(pista.transform) && esfera.center.y > area.yMin + .93f &&
                esfera.max.y < area.yMin + alturaDaAgua &&
                passagens[b.IndiceDaLargada].PodeCapturar(water);
        }

        private void MoverBolhasWater(float agora, float atividade)
        {
            bool gerar = water.bolhas && atividade >= .999f && alturaDaAgua > .35f;
            foreach (BolhaDeAr b in bolhasDeAr)
            {
                if (b.estado == EstadoDaBolha.Inativa) continue;
                if (b.estado == EstadoDaBolha.Estourando)
                {
                    if (agora - b.instanteDoEstouro >= DuracaoDoEstouro)
                    {
                        b.estado = EstadoDaBolha.Inativa;
                        b.emissor = null;
                    }
                    continue;
                }
                if (!water.bolhas || atividade <= 0f || agora >= b.expiraEm || b.emissor == null || !b.emissor.isActiveAndEnabled)
                    Estourar(b, agora);
                else if (b.estado == EstadoDaBolha.Carregando) SubirComBolinha(b, agora);
                else if (!gerar) Estourar(b, agora);
                else SubirBolhaLivre(b, agora);
            }
            if (!gerar || regioes.Length == 0) return;

            // Rodízio determinístico. Jamais usa o sorteio do torneio, nem tenta "compensar" quadros atrasados.
            for (int i = 0; i < regioes.Length; i++)
            {
                Regiao r = regioes[(primeiraFonte + i) % regioes.Length];
                if (!r.ligada || !r.peca.Fonte || agora < r.proxima) continue;
                EmissaoWater e = r.peca.emissaoPropria ? r.peca.emissao : water.emissao;
                int ocupadas = 0;
                BolhaDeAr livre = null;
                foreach (BolhaDeAr b in bolhasDeAr)
                {
                    if (b.estado == EstadoDaBolha.Inativa) livre = b;
                    else if (b.emissor == r.peca) ocupadas++;
                }
                if (livre == null) break;
                if (ocupadas >= Mathf.Clamp(e.simultaneas, 1, 16)) continue;
                float raio = e.Raio(Mathf.Repeat(.618034f * r.seq, 1f));
                Vector2 origem = r.peca.Origem(Mathf.Repeat(.381966f * r.seq, 1f));
                r.proxima = agora + .12f;
                if (origem.y + raio >= area.yMin + alturaDaAgua || origem.y - raio < area.yMin ||
                    origem.x - raio <= area.xMin || origem.x + raio >= area.xMax) continue;
                r.seq++;
                if (PrimeiroContatoDaBolha(origem, origem, raio, null, out _) != null) continue;
                r.proxima = agora + Mathf.Clamp(e.intervalo, .15f, 5f);
                livre.emissor = r.peca;
                livre.estado = EstadoDaBolha.Livre;
                livre.centro = origem;
                livre.raio = raio;
                livre.subida = Mathf.Clamp(water.velocidadeDeSubida, .6f, 4.5f);
                livre.expiraEm = agora + Mathf.Clamp(water.duracaoDaBolha, .4f, 6f);
                livre.fase = r.seq * 1.66f;
            }
            primeiraFonte = (primeiraFonte + 1) % regioes.Length;
        }

        internal void EncerrarWater()
        {
            if (bolhasDeAr != null)
                foreach (BolhaDeAr b in bolhasDeAr)
                    if (b.estado == EstadoDaBolha.Carregando) Estourar(b, Time.fixedTime, false);
            bolinhasTransportadas.Clear();
            recapturaApos.Clear();
            submersas.Clear();
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
