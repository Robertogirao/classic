using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed class OficinaWater : OficinaElemental
    {
        protected override string Elemento => "WATER";
        protected override string Exemplo => "Flooded Arena";

        [MenuItem("Pistas/WATER/Oficina e quadros", false, 12)]
        internal static void Abrir() => AbrirJanela<OficinaWater>("WATER");

        [MenuItem("Pistas/WATER/Mostrar biblioteca de obstáculos", false, 13)]
        private static void Mostrar() => Biblioteca("WATER");

        protected override MonoBehaviour Ambiente(Scene cena) =>
            Componentes<ArenaWater>(cena.GetRootGameObjects()).FirstOrDefault();

        protected override string ConferirPecas(GameObject[] raizes, MonoBehaviour ambiente,
            System.Collections.Generic.List<string> erros)
        {
            var arena = (ArenaWater)ambiente;
            var pecas = Componentes<PecaWater>(raizes).Where(p => p.isActiveAndEnabled).ToArray();
            if (Componentes<PecaFire>(raizes).Length != 0 || Componentes<ArenaFire>(raizes).Length != 0)
                erros.Add("Remova os componentes FIRE deste quadro WATER.");
            foreach (var p in pecas)
            {
                if (p.tipo == TipoWater.CorrenteLocal || p.tipo == TipoWater.SaidaDeAr) continue;
                if (!p.TryGetComponent(out SpriteRenderer sr) || sr.sprite == null)
                    erros.Add(p.name + " sem sprite.");
                if (p.tipo != TipoWater.Whirlpool && !p.GetComponents<Collider2D>().Any(c => c.enabled && !c.isTrigger))
                    erros.Add(p.name + " sem colisor sólido.");
            }
            int fontes = pecas.Count(p => p.Fonte);
            if (arena.ambiente.bolhas && fontes > 0 && arena.arteDaBolha == null)
                erros.Add("Atribua a textura BolhaDeAr ou desligue as bolhas.");
            string aviso = fontes == 0 && arena.ambiente.bolhas ? "\nAdicione uma saída de ar para gerar bolhas." : "";
            return $"{pecas.Length} peças e regiões ativas. {fontes} fontes de ar." + aviso;
        }

        protected override void Extras(Scene cena)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("+ Corrente local")) Regiao(cena, TipoWater.CorrenteLocal);
                if (GUILayout.Button("+ Saída de ar")) Regiao(cena, TipoWater.SaidaDeAr);
            }
        }

        private void Regiao(Scene cena, TipoWater tipo)
        {
            var obj = new GameObject(tipo == TipoWater.SaidaDeAr ? "WATER - Saída de ar" : "WATER - Corrente local");
            SceneManager.MoveGameObjectToScene(obj, cena);
            var p = obj.AddComponent<PecaWater>();
            p.tipo = tipo;
            if (p.Fonte) p.larguraDaSaida = 1f;
            Adicionar(obj, cena);
        }
    }
}
