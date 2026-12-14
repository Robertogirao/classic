using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed class OficinaFire : OficinaElemental
    {
        protected override string Elemento => "FIRE";
        protected override string Exemplo => "Volcanic Chaos";

        [MenuItem("Pistas/FIRE/Oficina e quadros", false, 12)]
        internal static void Abrir() => AbrirJanela<OficinaFire>("FIRE");

        [MenuItem("Pistas/FIRE/Mostrar biblioteca de obstáculos", false, 13)]
        private static void Mostrar() => Biblioteca("FIRE");

        protected override MonoBehaviour Ambiente(Scene cena) =>
            Componentes<ArenaFire>(cena.GetRootGameObjects()).FirstOrDefault();

        protected override string ConferirPecas(GameObject[] raizes, MonoBehaviour ambiente,
            System.Collections.Generic.List<string> erros)
        {
            var arena = (ArenaFire)ambiente;
            var pecas = Componentes<PecaFire>(raizes).Where(p => p.isActiveAndEnabled).ToArray();
            if (Componentes<PecaWater>(raizes).Length != 0 || Componentes<ArenaWater>(raizes).Length != 0)
                erros.Add("Remova os componentes WATER deste quadro FIRE.");
            if (arena.efeitos == null) erros.Add("Atribua o atlas Brasa no ambiente FIRE.");
            if (arena.ambiente == null) erros.Add("Configure o ambiente FIRE.");
            foreach (var p in pecas)
            {
                if (!p.TryGetComponent(out SpriteRenderer sr) || sr.sprite == null)
                    erros.Add(p.name + " sem sprite.");
                bool solido = p.GetComponents<Collider2D>().Any(c => c.enabled && !c.isTrigger);
                if (solido == (p.tipo == TipoFire.FireVortex))
                    erros.Add(p.name + (solido ? " não deve ter colisor sólido." : " sem colisor sólido."));
                if (p.tipo != TipoFire.FireVortex && (!p.TryGetComponent(out Rigidbody2D corpo) ||
                    !corpo.simulated || corpo.bodyType != RigidbodyType2D.Kinematic))
                    erros.Add(p.name + " precisa de um corpo cinemático ativo.");
                if (p.Emissor && p.Configuracao(arena.ambiente) == null)
                    erros.Add(p.name + " sem ajustes de erupção.");
            }
            return $"{pecas.Length} peças ativas. {pecas.Count(p => p.incendiaria)} incendiárias.";
        }
    }
}
