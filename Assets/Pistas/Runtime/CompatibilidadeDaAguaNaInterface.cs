namespace PistasModulares
{
    internal static class CompatibilidadeDaAguaNaInterface
    {
        // As primeiras versões desenham a água apenas na arena.
        // O compilador dá prioridade ao método de instância nas versões com água sobre o HUD.
        internal static void DesenharAguaNaInterface(this AguaDoQuadro agua, bool pistaVisivel)
        {
        }
    }
}
