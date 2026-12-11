using UnityEditor;
using UnityEngine;

namespace PistasModulares
{
    [CreateAssetMenu(fileName = "Novo quadro especial", menuName = "Pistas/Quadro especial")]
    public sealed class QuadroEspecial : ScriptableObject
    {
        [SerializeField] private SceneAsset cena;
        [SerializeField, Range(2, TesteDaPista.MaximoDeBolinhas)] private int minimo = 2;
        [SerializeField, Range(2, TesteDaPista.MaximoDeBolinhas)] private int maximo = TesteDaPista.MaximoDeBolinhas;
        [SerializeField] private EnchimentoDaPista agua = EnchimentoDaPista.Padrao;

        internal bool Validar(int quantidade, out string aviso)
        {
            if (cena == null)
                aviso = $"Escolha a cena do quadro especial {name}.";
            else if (!agua.Ativo)
                aviso = $"Informe o tempo de enchimento e o nível final da água no quadro especial {name}.";
            else if (quantidade < minimo || quantidade > maximo)
                aviso = $"O quadro especial {name} aceita de {minimo} a {maximo} bolinhas. Escolha uma etapa compatível.";
            else
                aviso = null;
            return aviso == null;
        }

        internal Torneio.Quadro Descrever() => new Torneio.Quadro
        {
            nome = name,
            caminho = AssetDatabase.GetAssetPath(cena),
            agua = agua
        };

        private void OnValidate() => maximo = Mathf.Max(minimo, maximo);
    }
}
