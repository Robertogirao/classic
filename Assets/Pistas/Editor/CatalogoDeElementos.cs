using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Quadro = PistasModulares.PlanejadorDeEventos.Quadro;

namespace PistasModulares
{
    // Cadastro independente. Uma referência de cena serve apenas para validar a prévia.
    [CreateAssetMenu(fileName = "Elementos", menuName = "Pistas/Catálogo de elementos (prévia)")]
    public sealed class CatalogoDeElementos : ScriptableObject
    {
        [Serializable]
        private sealed class Ficha
        {
            [Tooltip("Quadro exclusivo futuro. Deixe vazio para simular apenas o elemento.")]
            public SceneAsset cena = null;
            [Range(2, TesteDaPista.MaximoDeBolinhas)] public int minimo = 2;
            [Range(2, TesteDaPista.MaximoDeBolinhas)] public int maximo = TesteDaPista.MaximoDeBolinhas;
        }

        [SerializeField] private Ficha FIRE = new Ficha();
        [SerializeField] private Ficha WATER = new Ficha();
        [SerializeField] private Ficha ICE = new Ficha();
        [SerializeField] private Ficha LIGHTNING = new Ficha();
        [SerializeField] private Ficha NATURE = new Ficha();
        [SerializeField] private Ficha EARTH = new Ficha();

        internal static string Adicionar(CatalogoDeElementos catalogo, List<Quadro> biblioteca)
        {
            var fichas = new (string nome, Ficha dados)[]
            {
                (nameof(FIRE), catalogo != null ? catalogo.FIRE : null),
                (nameof(WATER), catalogo != null ? catalogo.WATER : null),
                (nameof(ICE), catalogo != null ? catalogo.ICE : null),
                (nameof(LIGHTNING), catalogo != null ? catalogo.LIGHTNING : null),
                (nameof(NATURE), catalogo != null ? catalogo.NATURE : null),
                (nameof(EARTH), catalogo != null ? catalogo.EARTH : null)
            };
            var ocupadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rejeitadas = new List<string>();
            foreach (Quadro q in biblioteca)
                ocupadas.Add(q.Caminho);

            foreach (var item in fichas)
            {
                Ficha ficha = item.dados ?? new Ficha();
                if (ficha.minimo < 2 || ficha.maximo > TesteDaPista.MaximoDeBolinhas || ficha.minimo > ficha.maximo)
                {
                    rejeitadas.Add($"{item.nome} (limites inválidos, {ficha.minimo} a {ficha.maximo})");
                    continue;
                }

                string caminho = ficha.cena == null ? null : AssetDatabase.GetAssetPath(ficha.cena);
                if (caminho != null && (string.IsNullOrEmpty(caminho) || !ocupadas.Add(caminho) ||
                    caminho.StartsWith("Assets/Pistas/Quadros PNG/", StringComparison.OrdinalIgnoreCase)))
                {
                    rejeitadas.Add($"{item.nome} (a cena precisa ser exclusiva e válida)");
                    continue;
                }

                biblioteca.Add(new Quadro
                {
                    Elemento = item.nome, Nome = ficha.cena == null ? "Sem quadro · simulação" : ficha.cena.name,
                    Caminho = caminho, Minimo = ficha.minimo, Maximo = ficha.maximo
                });
            }
            return rejeitadas.Count == 0 ? null : "Fora do sorteio de elementos — " + string.Join(", ", rejeitadas) + ".";
        }
    }
}
