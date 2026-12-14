namespace PistasModulares
{
    public sealed partial class Torneio
    {
        // Somente leitura. Nunca ativa o ambiente em um Classic, na DARK ou na água experimental.
        internal bool PermiteInundacao(TesteDaPista alvo) =>
            isActiveAndEnabled && pista == alvo && quadro != null && quadro.elemento == "WATER"
            && !quadro.secondChance && !quadro.agua.Ativo && mensagem == null;
    }
}
