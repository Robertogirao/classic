using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Quadro = PistasModulares.PlanejadorDeEventos.Quadro;

namespace PistasModulares
{
    [CreateAssetMenu(fileName = "Elementos", menuName = "Pistas/Catálogo de elementos")]
    public sealed class CatalogoDeElementos : ScriptableObject
    {
        internal const string GuidPadrao = "02a71e4987dc4f7b85b34263c1b87d6d";
        internal const string PastaReservada = "Assets/Pistas/Quadros Especiais/";

        [Serializable]
        private sealed class Ficha
        {
            [Tooltip("Desligado = apenas simulação. Não participa do sorteio executável nem da prévia de corrida.")]
            public bool disponivel = false;
            [Tooltip("Cena exclusiva deste elemento, fora dos cadastros de quadros normais.")]
            public SceneAsset cena = null;
            [Range(2, TesteDaPista.MaximoDeBolinhas)] public int minimo = 2;
            [Range(2, TesteDaPista.MaximoDeBolinhas)] public int maximo = TesteDaPista.MaximoDeBolinhas;
            [Tooltip("Espaço para um perfil futuro. O quadro provisório usa a física normal.")]
            public ScriptableObject configuracaoDaMecanica = null;
        }

        [SerializeField] private Ficha FIRE = new Ficha();
        [SerializeField] private Ficha WATER = new Ficha();
        [SerializeField] private Ficha ICE = new Ficha();
        [SerializeField] private Ficha LIGHTNING = new Ficha();
        [SerializeField] private Ficha NATURE = new Ficha();
        [SerializeField] private Ficha EARTH = new Ficha();

        // Uma inspeção isolada por cena no planejamento, nunca no OnGUI ou durante a corrida.
        private static string ErroDaCena(string caminho, string elemento)
        {
            Scene cena = default;
            try
            {
                cena = EditorSceneManager.OpenPreviewScene(caminho);
                if (!cena.IsValid() || !cena.isLoaded)
                    return "não foi possível abrir a cena";
                GameObject[] raizes = cena.GetRootGameObjects();
                if (raizes.SelectMany(r => r.GetComponentsInChildren<TesteDaPista>())
                    .Count(t => t.Configurada) != 1)
                    return "é necessário um único Teste da pista ativo com modelo e largada";
                var fogo = raizes.SelectMany(r => r.GetComponentsInChildren<ArenaFire>()).ToArray();
                if (elemento == nameof(FIRE))
                {
                    if (fogo.Length != 1 || !fogo[0].isActiveAndEnabled || fogo[0].efeitos == null ||
                        !fogo[0].TryGetComponent(out TesteDaPista pista) || !pista.Configurada ||
                        raizes.Any(r => r.GetComponentInChildren<ArenaWater>() != null ||
                            r.GetComponentInChildren<PecaWater>() != null))
                        return "FIRE exige uma Arena Fire ativa na pista, atlas Brasa e nenhuma peça WATER";
                }
                else if (fogo.Length > 0 || raizes.Any(r => r.GetComponentInChildren<PecaFire>() != null))
                    return "cena reservada a FIRE";
                if (!raizes.SelectMany(r => r.GetComponentsInChildren<Chegada>()).Any(c =>
                    c.isActiveAndEnabled && c.GetComponents<Collider2D>().Any(col => col.enabled && col.isTrigger)))
                    return "falta uma chegada ativa com gatilho";
                if (!raizes.SelectMany(r => r.GetComponentsInChildren<Camera>())
                    .Any(c => c.isActiveAndEnabled && c.CompareTag("MainCamera")))
                    return "falta uma câmera principal ativa";
                return null;
            }
            catch (Exception erro)
            {
                return erro.Message;
            }
            finally
            {
                if (cena.IsValid())
                    EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        internal static string Adicionar(CatalogoDeElementos catalogo, List<Quadro> biblioteca, bool simulacao)
        {
            if (catalogo == null)
                return "Catálogo de elementos ausente. Restaure Elementos.asset e seu .meta ou selecione um catálogo.";

            var fichas = new (string nome, Ficha dados)[]
            {
                (nameof(FIRE), catalogo.FIRE), (nameof(WATER), catalogo.WATER),
                (nameof(ICE), catalogo.ICE), (nameof(LIGHTNING), catalogo.LIGHTNING),
                (nameof(NATURE), catalogo.NATURE), (nameof(EARTH), catalogo.EARTH)
            };
            var normais = new HashSet<string>(biblioteca.Select(q => q.Caminho), StringComparer.OrdinalIgnoreCase);
            var rejeitadas = new List<string>();
            foreach (var item in fichas)
            {
                Ficha ficha = item.dados;
                if (ficha == null || (!ficha.disponivel && !simulacao))
                    continue;
                string caminho = ficha.cena == null ? null : AssetDatabase.GetAssetPath(ficha.cena);
                string erro;
                if (ficha.minimo < 2 || ficha.maximo > TesteDaPista.MaximoDeBolinhas || ficha.minimo > ficha.maximo)
                    erro = $"limites inválidos, {ficha.minimo} a {ficha.maximo}";
                else if (!ficha.disponivel)
                {
                    // A simulação lógica da Etapa 01 nunca recebe um caminho carregável.
                    biblioteca.Add(new Quadro
                    {
                        Elemento = item.nome, Nome = "Somente simulação",
                        Minimo = ficha.minimo, Maximo = ficha.maximo
                    });
                    continue;
                }
                else if (string.IsNullOrEmpty(caminho) || AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null)
                    erro = "cena ausente";
                else if (normais.Contains(caminho) || caminho.StartsWith("Assets/Pistas/Quadros PNG/", StringComparison.OrdinalIgnoreCase)
                    || fichas.Count(f => f.dados != null && f.dados.disponivel && f.dados.cena == ficha.cena) > 1)
                    erro = "a cena precisa ser exclusiva";
                else
                    erro = ErroDaCena(caminho, item.nome);

                if (erro != null)
                    rejeitadas.Add($"{item.nome} ({erro})");
                else
                    biblioteca.Add(new Quadro
                    {
                        Elemento = item.nome, Nome = ficha.cena.name, Caminho = caminho,
                        Minimo = ficha.minimo, Maximo = ficha.maximo
                    });
            }
            if (rejeitadas.Count > 0)
                return "Fora do sorteio de elementos — " + string.Join(", ", rejeitadas) + ".";
            return biblioteca.Any(q => q.Especial) ? null : "Nenhum elemento disponível. Ative uma ficha com cena exclusiva.";
        }
    }
}
