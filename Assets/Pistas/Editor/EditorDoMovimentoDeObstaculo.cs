using System;
using UnityEditor;
using UnityEngine;
using Ajustes = PistasModulares.MovimentoDeObstaculo.Ajustes;
using Configuracao = PistasModulares.MovimentoDeObstaculo.Configuracao;
using EfeitosAdicionais = PistasModulares.MovimentoDeObstaculo.EfeitosAdicionais;
using Movimento = PistasModulares.MovimentoDeObstaculo.Movimento;

namespace PistasModulares
{
    [CustomEditor(typeof(MovimentoDeObstaculo)), CanEditMultipleObjects]
    internal sealed class EditorDoMovimentoDeObstaculo : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            DesenharCampos(serializedObject.FindProperty);
            if (serializedObject.ApplyModifiedProperties())
                SceneView.RepaintAll();
        }

        internal static void DesenharCampos(Func<string, SerializedProperty> campo)
        {
            SerializedProperty predefinicao = campo(nameof(Configuracao.predefinicao));
            Desenhar(predefinicao, "Movimento");
            if (predefinicao.hasMultipleDifferentValues)
                return;

            SerializedProperty ajustes = campo(nameof(Configuracao.ajustes));
            var tipo = (Movimento)predefinicao.intValue;
            switch (tipo)
            {
                case Movimento.Horizontal:
                case Movimento.Vertical:
                case Movimento.Diagonal:
                    DesenharDeslocamento(campo);
                    break;
                case Movimento.Giro:
                    Desenhar(campo(nameof(Configuracao.grausPorSegundo)), "Giro (°/s)");
                    break;
                case Movimento.Balanco:
                    Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
                    Desenhar(campo(nameof(Configuracao.anguloDoBalanco)), "Ângulo (°)");
                    break;
                case Movimento.HorizontalComGiro:
                    DesenharDeslocamento(campo);
                    Desenhar(campo(nameof(Configuracao.grausPorSegundo)), "Giro (°/s)");
                    break;
                case Movimento.Personalizado:
                    DesenharPersonalizado(campo, ajustes);
                    break;
                case Movimento.EscalaPulsante:
                    DesenharEscala(ajustes);
                    break;
                case Movimento.Orbita:
                    DesenharOrbita(ajustes);
                    Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
                    break;
                case Movimento.GiroEmPassos:
                    DesenharGiroEmPassos(ajustes);
                    break;
                case Movimento.TrajetoPorPontos:
                    Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
                    DesenharPontosDoTrajeto(ajustes);
                    break;
                case Movimento.VaiEVemComPausa:
                    DesenharVaiEVemComPausa(ajustes, campo(nameof(Configuracao.distancia)), "Distância entre as duas pontas.");
                    break;
                case Movimento.RecuoAoToque:
                    DesenharRecuo(ajustes);
                    break;
            }
        }

        private static void DesenharPersonalizado(Func<string, SerializedProperty> campo, SerializedProperty ajustes)
        {
            Desenhar(campo(nameof(Configuracao.efeitosPersonalizados)), "Efeitos");
            SerializedProperty adicionais = ajustes.FindPropertyRelative(nameof(Ajustes.efeitosAdicionais));
            Desenhar(adicionais, "Movimentos adicionais", "Combine estes movimentos entre si e com os efeitos acima.");
            DesenharDeslocamento(campo);
            Desenhar(campo(nameof(Configuracao.grausPorSegundo)), "Giro (°/s)");
            Desenhar(campo(nameof(Configuracao.anguloDoBalanco)), "Ângulo do balanço (°)");
            SerializedProperty pulsar = ajustes.FindPropertyRelative(nameof(Ajustes.pulsarNoPersonalizado));
            Desenhar(pulsar, "Escala pulsante");
            if (pulsar.boolValue || pulsar.hasMultipleDifferentValues)
                DesenharEscala(ajustes);

            var ativos = (EfeitosAdicionais)adicionais.intValue;
            bool mistos = adicionais.hasMultipleDifferentValues;
            const string dicaDoCiclo = "Use zero para usar o valor do campo Ciclo (s).";
            if (mistos || (ativos & EfeitosAdicionais.Orbita) != 0)
            {
                EditorGUILayout.LabelField("Órbita", EditorStyles.boldLabel);
                DesenharOrbita(ajustes);
                Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.cicloDaOrbitaNoPersonalizado)), "Ciclo da órbita (s)", dicaDoCiclo);
            }
            if (mistos || (ativos & EfeitosAdicionais.GiroEmPassos) != 0)
            {
                EditorGUILayout.LabelField("Giro em passos", EditorStyles.boldLabel);
                DesenharGiroEmPassos(ajustes);
            }
            if (mistos || (ativos & EfeitosAdicionais.TrajetoPorPontos) != 0)
            {
                EditorGUILayout.LabelField("Trajeto por pontos", EditorStyles.boldLabel);
                Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.cicloDoTrajetoNoPersonalizado)), "Ciclo do trajeto (s)", dicaDoCiclo);
                DesenharPontosDoTrajeto(ajustes);
            }
            if (mistos || (ativos & EfeitosAdicionais.VaiEVemComPausa) != 0)
            {
                EditorGUILayout.LabelField("Vai e vem com pausa", EditorStyles.boldLabel);
                DesenharVaiEVemComPausa(ajustes, ajustes.FindPropertyRelative(nameof(Ajustes.distanciaDaIdaNoPersonalizado)),
                    "Distância entre as duas pontas. Use zero para usar o valor do campo Distância.");
            }
            if (mistos || (ativos & EfeitosAdicionais.RecuoAoToque) != 0)
            {
                EditorGUILayout.LabelField("Recuo ao toque", EditorStyles.boldLabel);
                DesenharRecuo(ajustes);
            }
        }

        private static void DesenharOrbita(SerializedProperty ajustes) =>
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.raiosDaOrbita)), "Raios X / Y",
                "Raios da órbita. A peça inicia na posição em que foi colocada.");

        private static void DesenharGiroEmPassos(SerializedProperty ajustes)
        {
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.anguloPorPasso)), "Passo (°)",
                "Um valor negativo inverte o sentido do giro.");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDeGiro)), "Giro (s)");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaDoGiro)), "Pausa (s)");
        }

        private static void DesenharPontosDoTrajeto(SerializedProperty ajustes) =>
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pontosDoTrajeto)), "Pontos do trajeto",
                "Coordenadas em relação ao pivô da peça. O último trecho fecha o trajeto na posição inicial.");

        private static void DesenharVaiEVemComPausa(SerializedProperty ajustes, SerializedProperty distancia, string dica)
        {
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.direcaoDaIda)), "Direção X / Y");
            Desenhar(distancia, "Distância da ida", dica);
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDaIda)), "Ida (s)");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDaVolta)), "Volta (s)");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaNasPontas)), "Pausa nas pontas (s)");
        }

        private static void DesenharRecuo(SerializedProperty ajustes)
        {
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.distanciaDoRecuo)), "Distância do recuo");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDoRecuo)), "Recuo (s)");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaDoRecuo)), "Pausa (s)");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDoRetorno)), "Retorno (s)");
        }

        private static void DesenharDeslocamento(Func<string, SerializedProperty> campo)
        {
            Desenhar(campo(nameof(Configuracao.distancia)), "Distância", "Distância do centro até cada ponta.");
            Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
        }

        private static void DesenharEscala(SerializedProperty ajustes)
        {
            const string tamanhoOriginal = "100% corresponde ao tamanho definido na peça.";
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.eixosDaEscala)), "Eixos da escala");
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.escalaMinima)), "Escala mínima (%)", tamanhoOriginal);
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.escalaMaxima)), "Escala máxima (%)", tamanhoOriginal);
            Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.duracaoDaEscala)), "Ciclo da escala (s)");
        }

        private static void Desenhar(SerializedProperty campo, string rotulo, string dica = "") =>
            EditorGUILayout.PropertyField(campo, new GUIContent(rotulo, dica), includeChildren: true);
    }
}
