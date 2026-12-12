using System;
using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    public sealed partial class MovimentoDeObstaculo
    {
        public enum EixosDaEscala
        {
            [InspectorName("X e Y")] Ambos,
            [InspectorName("Só X")] X,
            [InspectorName("Só Y")] Y
        }

        [Flags]
        public enum EfeitosAdicionais
        {
            [InspectorName("Nenhum")] Nenhum = 0,
            [InspectorName("Órbita")] Orbita = 1,
            [InspectorName("Giro em passos")] GiroEmPassos = 2,
            [InspectorName("Trajeto por pontos")] TrajetoPorPontos = 4,
            [InspectorName("Vai e vem com pausa")] VaiEVemComPausa = 8,
            [InspectorName("Recuo ao toque")] RecuoAoToque = 16
        }

        [Serializable]
        public sealed class Ajustes
        {
            public EfeitosAdicionais efeitosAdicionais;
            public bool pulsarNoPersonalizado;
            public EixosDaEscala eixosDaEscala;
            [Min(1f)] public float escalaMinima = 70f;
            [Min(1f)] public float escalaMaxima = 130f;
            [Min(0.2f)] public float duracaoDaEscala = 3f;

            public Vector2 raiosDaOrbita = new Vector2(1.5f, 1f);
            [Min(0f)] public float cicloDaOrbitaNoPersonalizado;

            public float anguloPorPasso = 90f;
            [Min(0.02f)] public float tempoDeGiro = 0.4f;
            [Min(0f)] public float pausaDoGiro = 0.4f;

            public List<Vector2> pontosDoTrajeto = new List<Vector2>();
            [Min(0f)] public float cicloDoTrajetoNoPersonalizado;

            public Vector2 direcaoDaIda = Vector2.right;
            [Min(0f)] public float distanciaDaIdaNoPersonalizado;
            [Min(0.02f)] public float tempoDaIda = 0.55f;
            [Min(0.02f)] public float tempoDaVolta = 1.3f;
            [Min(0f)] public float pausaNasPontas = 0.25f;

            [Min(0f)] public float distanciaDoRecuo = 0.45f;
            [Min(0.02f)] public float tempoDoRecuo = 0.12f;
            [Min(0f)] public float pausaDoRecuo = 0.15f;
            [Min(0.02f)] public float tempoDoRetorno = 0.45f;

            internal Ajustes Copiar()
            {
                var copia = (Ajustes)MemberwiseClone();
                copia.pontosDoTrajeto = pontosDoTrajeto == null ? new List<Vector2>() : new List<Vector2>(pontosDoTrajeto);
                return copia;
            }
        }

        private double tempoDoMovimento;
        private Vector3 escalaInicial;
        private float faseDaEscala;
        private bool escalaAplicada;
        private bool recuando;
        private Vector2 direcaoDoRecuo;
        private double inicioDoRecuo;

        private void PrepararPredefinicoes()
        {
            ajustes ??= new Ajustes();
            tempoDoMovimento = 0d;
            escalaInicial = transform.localScale;
            faseDaEscala = 0f;
            recuando = false;
        }

        private void OnDisable() => RestaurarEscala();

        private bool AtualizarPredefinicoes()
        {
            float delta = Time.fixedDeltaTime;
            tempoDoMovimento += delta;
            AtualizarEscala(delta);
            switch (predefinicao)
            {
                case Movimento.EscalaPulsante:
                    return true;
                case Movimento.Orbita:
                    corpo.MovePosition(centro + DeslocamentoDaOrbita(ProgressoDoCiclo()));
                    return true;
                case Movimento.GiroEmPassos:
                    corpo.MoveRotation(AnguloMaisProximo(anguloInicial + RotacaoEmPassos()));
                    return true;
                case Movimento.TrajetoPorPontos:
                    corpo.MovePosition(centro + Rotacionar(DeslocamentoNoTrajeto(ProgressoDoCiclo()), anguloInicial));
                    return true;
                case Movimento.VaiEVemComPausa:
                    corpo.MovePosition(centro + DeslocamentoComPausa(distancia));
                    return true;
                case Movimento.RecuoAoToque:
                    if (recuando)
                        corpo.MovePosition(centro + DeslocamentoDoRecuo());
                    return true;
                default:
                    return false;
            }
        }

        private bool Usa(EfeitosAdicionais efeito) => (ajustes.efeitosAdicionais & efeito) != 0;

        private Vector2 DeslocamentoDosEfeitosAdicionais()
        {
            Vector2 deslocamento = Vector2.zero;
            if (Usa(EfeitosAdicionais.Orbita))
                deslocamento += DeslocamentoDaOrbita(ProgressoDoCiclo(ajustes.cicloDaOrbitaNoPersonalizado));
            if (Usa(EfeitosAdicionais.TrajetoPorPontos))
                deslocamento += Rotacionar(DeslocamentoNoTrajeto(ProgressoDoCiclo(ajustes.cicloDoTrajetoNoPersonalizado)), anguloInicial);
            if (Usa(EfeitosAdicionais.VaiEVemComPausa))
                deslocamento += DeslocamentoComPausa(DistanciaDaIdaPersonalizada());
            if (Usa(EfeitosAdicionais.RecuoAoToque) && recuando)
                deslocamento += DeslocamentoDoRecuo();
            return deslocamento;
        }

        private void AtualizarEscala(float delta)
        {
            bool pulsar = predefinicao == Movimento.EscalaPulsante ||
                (predefinicao == Movimento.Personalizado && ajustes.pulsarNoPersonalizado);
            if (!pulsar)
            {
                RestaurarEscala();
                return;
            }

            float minimo = Mathf.Max(1f, Finito(ajustes.escalaMinima, 70f));
            float maximo = Mathf.Max(1f, Finito(ajustes.escalaMaxima, 130f));
            faseDaEscala = Mathf.Repeat(faseDaEscala + delta / Duracao(ajustes.duracaoDaEscala, 0.2f), 1f);
            float onda = 0.5f + 0.5f * Mathf.Sin(faseDaEscala * 2f * Mathf.PI);
            float fator = 0.01f * Mathf.Lerp(Mathf.Min(minimo, maximo), Mathf.Max(minimo, maximo), onda);
            var escala = escalaInicial;
            if (ajustes.eixosDaEscala != EixosDaEscala.Y)
                escala.x *= fator;
            if (ajustes.eixosDaEscala != EixosDaEscala.X)
                escala.y *= fator;
            if (transform.localScale != escala)
                transform.localScale = escala;
            escalaAplicada = true;
        }

        private void RestaurarEscala()
        {
            if (!escalaAplicada)
                return;

            transform.localScale = escalaInicial;
            escalaAplicada = false;
            faseDaEscala = 0f;
        }

        private float ProgressoDoCiclo(float ciclo = 0f)
        {
            float duracao = Duracao(Finito(ciclo) > 0f ? ciclo : duracaoDoCiclo, 0.2f);
            return (float)(tempoDoMovimento % duracao / duracao);
        }

        private Vector2 DeslocamentoDaOrbita(float progresso)
        {
            float angulo = progresso * 2f * Mathf.PI;
            float raioX = Mathf.Abs(Finito(ajustes.raiosDaOrbita.x));
            float raioY = Mathf.Abs(Finito(ajustes.raiosDaOrbita.y));
            return new Vector2(raioX * (Mathf.Cos(angulo) - 1f), raioY * Mathf.Sin(angulo));
        }

        private float RotacaoEmPassos()
        {
            float duracao = Duracao(ajustes.tempoDeGiro);
            double ciclo = duracao + (double)Mathf.Max(0f, Finito(ajustes.pausaDoGiro));
            double passosCompletos = Math.Floor(tempoDoMovimento / ciclo);
            float progresso = Suavizar((float)(tempoDoMovimento % ciclo) / duracao);
            float passo = Finito(ajustes.anguloPorPasso);
            return (float)(passosCompletos * passo % 360d) + passo * progresso;
        }

        private float AnguloMaisProximo(float angulo) => corpo.rotation + Mathf.DeltaAngle(corpo.rotation, angulo);

        private Vector2 DeslocamentoNoTrajeto(float progresso)
        {
            List<Vector2> pontos = ajustes.pontosDoTrajeto;
            if (pontos == null || pontos.Count == 0)
                return Vector2.zero;

            float total = 0f;
            Vector2 anterior = Vector2.zero;
            foreach (Vector2 ponto in pontos)
            {
                Vector2 destino = Finito(ponto);
                total += Vector2.Distance(anterior, destino);
                anterior = destino;
            }
            float restante = progresso * (total + anterior.magnitude);
            anterior = Vector2.zero;
            for (int i = 0; i <= pontos.Count; i++)
            {
                Vector2 destino = i == pontos.Count ? Vector2.zero : Finito(pontos[i]);
                float trecho = Vector2.Distance(anterior, destino);
                if (trecho > 0f && restante <= trecho)
                    return Vector2.Lerp(anterior, destino, restante / trecho);
                restante -= trecho;
                anterior = destino;
            }
            return Vector2.zero;
        }

        private float DistanciaDaIdaPersonalizada() => Finito(ajustes.distanciaDaIdaNoPersonalizado) > 0f
            ? ajustes.distanciaDaIdaNoPersonalizado : distancia;

        private Vector2 DeslocamentoDaIda(float distanciaDaIda) =>
            Finito(ajustes.direcaoDaIda).normalized * Mathf.Max(0f, Finito(distanciaDaIda));

        private Vector2 DeslocamentoComPausa(float distanciaDaIda)
        {
            float ida = Duracao(ajustes.tempoDaIda);
            float volta = Duracao(ajustes.tempoDaVolta);
            float pausa = Mathf.Max(0f, Finito(ajustes.pausaNasPontas));
            float tempo = (float)(tempoDoMovimento % (ida + (double)volta + 2d * pausa));
            float progresso = ProgressoDaIdaEVolta(tempo, ida, pausa, volta);
            return DeslocamentoDaIda(distanciaDaIda) * progresso;
        }

        private void OnCollisionEnter2D(Collision2D colisao)
        {
            if (!isActiveAndEnabled || recuando || corpo == null)
                return;
            if (predefinicao != Movimento.RecuoAoToque &&
                !(predefinicao == Movimento.Personalizado && Usa(EfeitosAdicionais.RecuoAoToque)))
                return;

            Bolinha bolinha = colisao.gameObject.GetComponentInParent<Bolinha>();
            if (bolinha == null)
                return;

            direcaoDoRecuo = (corpo.position - (Vector2)bolinha.transform.position).normalized;
            if (direcaoDoRecuo == Vector2.zero)
                direcaoDoRecuo = Vector2.up;
            inicioDoRecuo = tempoDoMovimento;
            recuando = true;
        }

        private Vector2 DeslocamentoDoRecuo()
        {
            float tempo = (float)(tempoDoMovimento - inicioDoRecuo);
            float ida = Duracao(ajustes.tempoDoRecuo);
            float pausa = Mathf.Max(0f, Finito(ajustes.pausaDoRecuo));
            float volta = Duracao(ajustes.tempoDoRetorno);
            if (tempo >= ida + pausa + volta)
            {
                recuando = false;
                return Vector2.zero;
            }

            float progresso = ProgressoDaIdaEVolta(tempo, ida, pausa, volta);
            float distancia = Mathf.Max(0f, Finito(ajustes.distanciaDoRecuo));
            return direcaoDoRecuo * (distancia * progresso);
        }

        private bool DesenharGizmosDaPredefinicao(Vector3 origem)
        {
            if (ajustes == null || predefinicao is Movimento.EscalaPulsante or Movimento.GiroEmPassos or Movimento.RecuoAoToque)
                return true;

            Gizmos.color = new Color32(183, 112, 255, 255);
            switch (predefinicao)
            {
                case Movimento.Orbita:
                    DesenharGuiaDaOrbita(origem);
                    return true;
                case Movimento.TrajetoPorPontos:
                    DesenharGuiaDoTrajeto(origem);
                    return true;
                case Movimento.VaiEVemComPausa:
                    Gizmos.DrawLine(origem, origem + (Vector3)DeslocamentoDaIda(distancia));
                    return true;
                case Movimento.Personalizado:
                    if (Usa(EfeitosAdicionais.Orbita))
                        DesenharGuiaDaOrbita(origem);
                    if (Usa(EfeitosAdicionais.TrajetoPorPontos))
                        DesenharGuiaDoTrajeto(origem);
                    if (Usa(EfeitosAdicionais.VaiEVemComPausa))
                        Gizmos.DrawLine(origem, origem + (Vector3)DeslocamentoDaIda(DistanciaDaIdaPersonalizada()));
                    return false;
                default:
                    return false;
            }
        }

        private void DesenharGuiaDaOrbita(Vector3 origem)
        {
            const int segmentos = 48;
            Vector3 anterior = origem;
            for (int i = 1; i <= segmentos; i++)
            {
                Vector3 proximo = origem + (Vector3)DeslocamentoDaOrbita((float)i / segmentos);
                Gizmos.DrawLine(anterior, proximo);
                anterior = proximo;
            }
        }

        private void DesenharGuiaDoTrajeto(Vector3 origem)
        {
            Vector3 anterior = origem;
            float angulo = Application.isPlaying && corpo != null ? anguloInicial : transform.eulerAngles.z;
            if (ajustes.pontosDoTrajeto != null)
                foreach (Vector2 ponto in ajustes.pontosDoTrajeto)
                {
                    Vector3 destino = origem + (Vector3)Rotacionar(Finito(ponto), angulo);
                    Gizmos.DrawLine(anterior, destino);
                    anterior = destino;
                }
            Gizmos.DrawLine(anterior, origem);
        }

        private static float Suavizar(float progresso) => Mathf.SmoothStep(0f, 1f, progresso);

        private static float ProgressoDaIdaEVolta(float tempo, float ida, float pausa, float volta) =>
            tempo < ida ? Suavizar(tempo / ida) : 1f - Suavizar((tempo - ida - pausa) / volta);

        private static float Duracao(float tempo, float minimo = 0.02f) => Mathf.Max(minimo, Finito(tempo));

        private static float Finito(float valor, float padrao = 0f) =>
            float.IsNaN(valor) || float.IsInfinity(valor) ? padrao : valor;

        private static Vector2 Finito(Vector2 vetor) => new Vector2(Finito(vetor.x), Finito(vetor.y));

        private static Vector2 Rotacionar(Vector2 ponto, float graus)
        {
            float angulo = graus * Mathf.Deg2Rad;
            float cosseno = Mathf.Cos(angulo);
            float seno = Mathf.Sin(angulo);
            return new Vector2(ponto.x * cosseno - ponto.y * seno, ponto.x * seno + ponto.y * cosseno);
        }
    }
}
