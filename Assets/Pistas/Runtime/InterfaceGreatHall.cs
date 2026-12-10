using UnityEngine;

namespace PistasModulares
{
    internal static partial class InterfaceComMoldura
    {
        private static class ArteDoGreatHall
        {
            internal static readonly Texture2D Estandarte = CriarForma("Great Hall banner", (x, y) =>
                Mathf.Min(x, 1f - x) - Mathf.Max(0f, y - 0.71f) * 0.31f);

            internal static readonly Texture2D Arco = CriarForma("Great Hall arch", (x, y) =>
            {
                float curva = Mathf.Max(0f, 1f - y / 0.30f);
                return 0.5f * Mathf.Sqrt(1f - curva * curva) - Mathf.Abs(x - 0.5f);
            });

            internal static readonly Texture2D Arquitetura = Resources.Load<Texture2D>("Zappy/GreatHallArches");
        }
    }
}
