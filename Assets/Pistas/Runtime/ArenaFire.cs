using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    [DisallowMultipleComponent, RequireComponent(typeof(TesteDaPista))]
    [AddComponentMenu("Pistas/FIRE/Volcanic Chaos")]
    public sealed class ArenaFire : MonoBehaviour
    {
        public AjustesFire ambiente = new AjustesFire();
        [Tooltip("Atlas Brasa da cena FIRE. Não requer leitura em disco durante a corrida.")]
        public Texture2D efeitos;

        private sealed class Atleta
        {
            internal Bolinha bola;
            internal CicloFire ciclo;
            internal Vector2 centro, delta;
            internal PassagemWater passagem; // mesmo limite de permanência e controle de progresso do Whirlpool
            internal bool NaPista => bola != null && ciclo.estado != EstadoFire.Encerrada &&
                !ciclo.Oculta && bola.Corpo.simulated && bola.gameObject.activeInHierarchy;
        }

        private sealed class Fonte
        {
            internal PecaFire p;
            internal RelogioFire relogio;
            internal int[] atingida;
            internal int disparo, emVoo;
            internal bool ligada, radial;
            internal float raio;
            internal Vector2 centro, eixo;
        }

        private struct Projetil
        {
            internal Fonte fonte;
            internal Vector2 posicao, eixo;
            internal float expira;
        }

        private TesteDaPista pista;
        private Torneio torneio;
        private bool noTorneio;
        private Atleta[] atletas;
        private Fonte[] fontes;
        private Projetil[] tiros;
        private readonly List<RaycastHit2D> impactos = new List<RaycastHit2D>(32);
        private PhysicsScene2D fisica;
        private BrasasFire visual;
        private float tempo, atividade;

        private void OnEnable()
        {
            pista = GetComponent<TesteDaPista>();
            noTorneio = Torneio.EmExecucao;
            if (noTorneio) torneio = FindAnyObjectByType<Torneio>();
            pista.EstadoDaChegadaMudou += NovaRodada;
            pista.ChegadaConfirmada += Chegou;
            pista.DepoisDasChegadas += Passo;
            pista.Recolocada += Voltou;
        }

        private void OnDisable()
        {
            if (pista != null)
            {
                pista.EstadoDaChegadaMudou -= NovaRodada;
                pista.ChegadaConfirmada -= Chegou;
                pista.DepoisDasChegadas -= Passo;
                pista.Recolocada -= Voltou;
            }
            Limpar(false, true);
            torneio = null;
        }

        private bool Permitido => pista != null && pista.isActiveAndEnabled && pista.RodadaIniciada &&
            !pista.RodadaConcluida && (noTorneio ? torneio != null && torneio.PermiteFogo(pista) : !Torneio.EmExecucao);

        private void NovaRodada(bool fechada) => Limpar(fechada, false);

        private void Preparar()
        {
            pista.AmbienteFireAtivo = true;
            ambiente ??= new AjustesFire();
            ambiente.padrao ??= new ErupcaoFire();
            atletas = new Atleta[TesteDaPista.MaximoDeBolinhas];
            foreach (Bolinha b in pista.BolinhasEmPista)
                if (b != null)
                    atletas[b.IndiceDaLargada] = new Atleta { bola = b };
            var lista = new List<Fonte>();
            foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
                foreach (PecaFire p in raiz.GetComponentsInChildren<PecaFire>(true))
                {
                    p.arena = this;
                    var fonte = new Fonte { p = p };
                    if (p.Emissor || p.tipo == TipoFire.FireCannon)
                    {
                        fonte.relogio = new RelogioFire(unchecked(pista.SementeDaRodada ^ (7919 * (lista.Count + 1))), p.atraso);
                        if (p.Emissor) fonte.atingida = new int[atletas.Length];
                    }
                    lista.Add(fonte);
                }
            fontes = lista.ToArray();
            tiros = new Projetil[Mathf.Clamp(ambiente.limiteDeProjeteis, 1, 48)];
            fisica = gameObject.scene.GetPhysicsScene2D();
            if (efeitos != null) visual = BrasasFire.Criar(transform, efeitos);
        }

        private Atleta Encontrar(Bolinha b)
        {
            if (atletas == null || b == null || (uint)b.IndiceDaLargada >= atletas.Length) return null;
            Atleta a = atletas[b.IndiceDaLargada];
            return a != null && a.bola == b ? a : null;
        }

        private void Chegou(Bolinha b, bool ultima)
        {
            Atleta a = Encontrar(b);
            if (a != null) a.ciclo.Fechar();
            // Antes do ranking, inclusive em teste livre com todas as vagas abertas.
            if (ultima) Limpar(true, false);
        }

        private void Voltou(Bolinha b)
        {
            Atleta a = Encontrar(b);
            if (a == null) return;
            a.ciclo.Recolocada(tempo, ambiente.protecao);
            a.passagem = default;
            a.delta = default;
        }

        private void Incendiar(PecaFire p, Atleta a)
        {
            if (p.incendiaria && ambiente.PodeAcender(tempo, atividade))
                a.ciclo.Acender(tempo, p.tempoProprio ? p.segundosEmChamas : ambiente.tempoEmChamas);
        }

        internal void Contato(PecaFire p, Bolinha b)
        {
            Atleta a = Encontrar(b);
            if (a == null || !a.NaPista || !Permitido || p.tipo == TipoFire.FireCannon ||
                p.tipo == TipoFire.FireVortex) return;
            Incendiar(p, a);
            if (p.impulsoEspecial && !p.Emissor)
                a.delta += (b.Corpo.position - (Vector2)p.transform.position).normalized * Mathf.Clamp(p.impulso, 0, 10);
        }

        // Executado no FixedUpdate da pista depois dos sensores do passo recém-simulado.
        // Não há coroutine de explosão que possa disputar a ordem com a chegada.
        private void Passo()
        {
            if (!Permitido)
            {
                Limpar(false, true);
                return;
            }
            if (atletas == null) Preparar();
            tempo = Mathf.Max(0, pista.TempoDaRodada);
            atividade = ambiente.Atividade(tempo);
            foreach (Atleta a in atletas)
            {
                if (a == null || a.bola == null || a.ciclo.estado == EstadoFire.Encerrada) continue;
                if (a.ciclo.Avancar(tempo, ambiente))
                {
                    a.centro = a.bola.Corpo.position;
                    a.delta = default;
                    pista.SuspenderParaRenascimento(a.bola);
                    if (ambiente.ondas && atividade > 0)
                        foreach (Atleta outra in atletas)
                            if (outra != null && outra.NaPista)
                                outra.delta += ambiente.Onda(outra.bola.Corpo.position - a.centro);
                }
                if (a.ciclo.PedirUmaVez(tempo)) pista.PedirRetorno(a.bola);
            }

            foreach (Fonte f in fontes) AtualizarFonte(f);
            for (int i = 0; i < tiros.Length; i++)
                if (tiros[i].fonte != null) Mover(ref tiros[i]);

            foreach (Atleta a in atletas)
            {
                if (a == null || !a.NaPista) continue;
                Rigidbody2D corpo = a.bola.Corpo;
                if (a.passagem.PrecisaRetornar(corpo.position.y, tempo, ambiente.retornoSemProgresso, false))
                {
                    pista.PedirRetorno(a.bola);
                    a.delta = default;
                    continue;
                }
                if (atividade > 0) Regioes(a, corpo.position);
                if (atividade > 0 && a.delta.sqrMagnitude > .000001f)
                    corpo.linearVelocity = ambiente.Velocidade(corpo.linearVelocity, a.delta * atividade);
                a.delta = default;
            }
        }

        private void AtualizarFonte(Fonte f)
        {
            PecaFire p = f.p;
            f.ligada = atividade > 0 && p != null && p.isActiveAndEnabled;
            if (!f.ligada) return;
            f.centro = p.transform.position;
            if (p.Emissor)
            {
                f.ligada = ambiente.erupcoes && f.relogio != null && f.atingida != null &&
                    (p.impulsoEspecial || (p.incendiaria && p.incendiarNaErupcao));
                if (!f.ligada) return;
                ErupcaoFire e = p.Configuracao(ambiente);
                f.raio = p.Alcance(e.raio);
                f.eixo = p.Eixo(e.direcao);
                f.radial = p.Radial(e);
                f.relogio.Passo(tempo, atividade, Mathf.Clamp(e.intervalo, .6f, 12f), e.aviso, e.duracao, e.aleatoria);
            }
            else if (p.tipo == TipoFire.FireVortex)
            {
                f.ligada = ambiente.vortices && (p.impulsoEspecial || p.incendiaria);
                f.raio = p.Alcance(p.raio);
            }
            else if (p.tipo == TipoFire.FireCannon)
            {
                f.ligada = ambiente.disparos && f.relogio != null && (p.impulsoEspecial || p.incendiaria);
                if (!f.ligada) return;
                f.relogio.Passo(tempo, atividade, Mathf.Clamp(p.intervalo, .4f, 12f), .23f, .08f, false);
                if (!f.relogio.Ativa || f.disparo == f.relogio.Pulso) return;
                f.disparo = f.relogio.Pulso;
                if (f.emVoo >= Mathf.Clamp(p.simultaneos, 1, 8)) return;
                for (int i = 0; i < tiros.Length; i++)
                    if (tiros[i].fonte == null)
                    {
                        tiros[i] = new Projetil { fonte = f, posicao = p.Boca, eixo = p.Eixo(p.direcao),
                            expira = tempo + Mathf.Clamp(p.vida, .2f, 5f) };
                        f.emVoo++;
                        break;
                    }
            }
        }

        private void Regioes(Atleta a, Vector2 centro)
        {
            Fonte vortex = null;
            float melhor = 0f;
            foreach (Fonte f in fontes)
            {
                if (!f.ligada) continue;
                PecaFire p = f.p;
                Vector2 vetor = centro - f.centro;
                if (p.tipo == TipoFire.FireVortex)
                {
                    float grau = 1f - vetor.sqrMagnitude / (f.raio * f.raio);
                    if (grau <= 0) continue;
                    Incendiar(p, a);
                    if (p.impulsoEspecial && grau > melhor) { melhor = grau; vortex = f; }
                    continue;
                }
                if (!p.Emissor || !f.relogio.Ativa || vetor.sqrMagnitude >= f.raio * f.raio) continue;
                int i = a.bola.IndiceDaLargada;
                if (f.atingida[i] == f.relogio.Pulso) continue;
                if (!f.radial && Vector2.Dot(vetor, f.eixo) < vetor.magnitude * .6f) continue;
                f.atingida[i] = f.relogio.Pulso;
                if (p.incendiarNaErupcao) Incendiar(p, a);
                if (p.impulsoEspecial)
                {
                    float potencia = Mathf.Clamp(p.Configuracao(ambiente).intensidade, 0, 10);
                    a.delta += (f.radial ? vetor.normalized : f.eixo) * (potencia * (1f - .65f * vetor.magnitude / f.raio));
                }
            }
            // Uma única janela por atleta, mesmo em vórtices sobrepostos. Exige saída para rearmar.
            if (vortex == null)
                a.passagem.Girar(default, 0, 0, 0, tempo);
            else
            {
                Vector2 giro = a.passagem.Girar(vortex.centro - centro, vortex.raio,
                    vortex.p.atracao, vortex.p.duracao, tempo);
                a.delta += giro * (Time.fixedDeltaTime * 2.1f);
            }
        }

        private void Mover(ref Projetil tiro)
        {
            Fonte f = tiro.fonte;
            PecaFire p = f.p;
            if (f.ligada && tempo < tiro.expira)
            {
                float distancia = Time.fixedDeltaTime * Mathf.Clamp(p.velocidade, 1, 12);
                fisica.CircleCast(tiro.posicao, .113f, tiro.eixo, distancia,
                    new ContactFilter2D { useTriggers = false }, impactos);
                float menor = float.PositiveInfinity;
                Atleta alvo = null;
                foreach (RaycastHit2D hit in impactos)
                {
                    Collider2D c = hit.collider;
                    if (c == null || c.gameObject == p.gameObject || hit.distance >= menor) continue;
                    Atleta candidato = null;
                    if (c.TryGetComponent(out Bolinha b))
                    {
                        candidato = Encontrar(b);
                        if (candidato == null || !candidato.NaPista) continue;
                    }
                    alvo = candidato;
                    menor = hit.distance;
                }
                if (float.IsPositiveInfinity(menor))
                {
                    tiro.posicao += tiro.eixo * distancia;
                    return;
                }
                if (alvo != null)
                {
                    Incendiar(p, alvo);
                    if (p.impulsoEspecial) alvo.delta += tiro.eixo * Mathf.Clamp(p.impulso, 0, 10);
                }
            }
            f.emVoo--;
            tiro = default;
        }

        private void LateUpdate()
        {
            if (atletas == null) return;
            if (!Permitido) { Limpar(false, true); return; }
            if (visual == null) return;
            visual.Iniciar(ambiente.brilho);
            foreach (Atleta a in atletas)
            {
                if (a == null || a.bola == null) continue;
                if (a.ciclo.estado == EstadoFire.Explodindo)
                    visual.Explosao(a.centro, a.ciclo.Progresso(tempo), ambiente.ondas ? ambiente.raio : .65f);
                else if (a.NaPista)
                    visual.Bolinha(a.bola.transform.position, a.ciclo.estado, tempo, a.ciclo.Progresso(tempo));
            }
            foreach (Fonte f in fontes)
            {
                if (!f.ligada || f.relogio == null || f.p == null) continue;
                if (f.p.Emissor)
                    visual.Erupcao(f.centro, f.raio, f.eixo, f.radial, f.relogio.Aviso, f.relogio.Ativa, tempo);
                else if (f.relogio.Aviso > 0) visual.Aviso(f.p.Boca, .85f, f.relogio.Aviso);
            }
            foreach (Projetil tiro in tiros)
                if (tiro.fonte != null) visual.Projetil(tiro.posicao, tiro.eixo);
            visual.Publicar();
        }

        private void Limpar(bool congelar, bool interrompida)
        {
            if (atletas == null) return;
            foreach (Atleta a in atletas)
            {
                if (a == null || a.bola == null) continue;
                if (a.ciclo.Oculta)
                {
                    if (congelar)
                    {
                        // Só o retrato no último local. Sem simulação, mantém o critério normal
                        // de uma bolinha em fila de retorno e permite o zoom das eliminadas.
                        a.bola.Corpo.simulated = false;
                        a.bola.gameObject.SetActive(true);
                    }
                    else if (interrompida && pista != null &&
                        !pista.RodadaConcluida && !a.ciclo.pediu)
                        pista.PedirRetorno(a.bola);
                }
                a.ciclo.Fechar();
            }
            if (pista != null) pista.AmbienteFireAtivo = false;
            foreach (Fonte f in fontes)
                if (f.p != null && f.p.arena == this) f.p.arena = null;
            atletas = null;
            fontes = null;
            tiros = null;
            impactos.Clear();
            visual?.Descartar();
            visual = null;
            tempo = atividade = 0;
        }
    }

    public sealed partial class Torneio
    {
        internal bool PermiteFogo(TesteDaPista alvo) =>
            isActiveAndEnabled && pista == alvo && quadro != null && quadro.elemento == "FIRE"
            && !quadro.secondChance && !quadro.agua.Ativo && mensagem == null;
    }
}
