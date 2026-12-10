using System;
using UnityEditor;
using UnityEngine;
using Ajustes = PistasModulares.MovimentoDeObstaculo.Ajustes;
using Configuracao = PistasModulares.MovimentoDeObstaculo.Configuracao;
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
                    Desenhar(campo(nameof(Configuracao.efeitosPersonalizados)), "Efeitos");
                    DesenharDeslocamento(campo);
                    Desenhar(campo(nameof(Configuracao.grausPorSegundo)), "Giro (°/s)");
                    Desenhar(campo(nameof(Configuracao.anguloDoBalanco)), "Ângulo do balanço (°)");
                    SerializedProperty pulsar = ajustes.FindPropertyRelative(nameof(Ajustes.pulsarNoPersonalizado));
                    Desenhar(pulsar, "Escala pulsante");
                    if (pulsar.boolValue || pulsar.hasMultipleDifferentValues)
                        DesenharEscala(ajustes);
                    break;
                case Movimento.EscalaPulsante:
                    DesenharEscala(ajustes);
                    break;
                case Movimento.Orbita:
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.raiosDaOrbita)), "Raios X / Y",
                        "Raios da órbita. A peça inicia na posição em que foi colocada.");
                    Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
                    break;
                case Movimento.GiroEmPassos:
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.anguloPorPasso)), "Passo (°)",
                        "Um valor negativo inverte o sentido do giro.");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDeGiro)), "Giro (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaDoGiro)), "Pausa (s)");
                    break;
                case Movimento.TrajetoPorPontos:
                    Desenhar(campo(nameof(Configuracao.duracaoDoCiclo)), "Ciclo (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pontosDoTrajeto)), "Pontos do trajeto",
                        "Coordenadas em relação ao pivô da peça. O último trecho fecha o trajeto na posição inicial.");
                    break;
                case Movimento.VaiEVemComPausa:
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.direcaoDaIda)), "Direção X / Y");
                    Desenhar(campo(nameof(Configuracao.distancia)), "Distância da ida", "Distância entre as duas pontas.");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDaIda)), "Ida (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDaVolta)), "Volta (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaNasPontas)), "Pausa nas pontas (s)");
                    break;
                case Movimento.RecuoAoToque:
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.distanciaDoRecuo)), "Distância do recuo");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDoRecuo)), "Recuo (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.pausaDoRecuo)), "Pausa (s)");
                    Desenhar(ajustes.FindPropertyRelative(nameof(Ajustes.tempoDoRetorno)), "Retorno (s)");
                    break;
            }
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
