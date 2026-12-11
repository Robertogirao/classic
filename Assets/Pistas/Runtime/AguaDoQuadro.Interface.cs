using UnityEngine;

namespace PistasModulares
{
    internal sealed partial class AguaDoQuadro
    {
        private static readonly int AguaNaTela = Shader.PropertyToID("_AguaNaTela");
        private static readonly int TelaParaAguaX = Shader.PropertyToID("_TelaParaAguaX");
        private static readonly int TelaParaAguaY = Shader.PropertyToID("_TelaParaAguaY");
        private static readonly int ViewportDaAgua = Shader.PropertyToID("_ViewportDaAgua");
        private static readonly int LimitesDaAgua = Shader.PropertyToID("_LimitesDaAgua");
        private static readonly int PistaVisivel = Shader.PropertyToID("_PistaVisivel");

        private Camera cameraDaAgua;
        private Material materialDaInterface;

        private void PrepararAguaNaInterface(Camera camera)
        {
            cameraDaAgua = camera;
            if (usaShaderDaAgua)
            {
                materialDaInterface = new Material(material);
                materialDaInterface.SetFloat(AguaNaTela, 1f);
            }
        }

        internal void DesenharAguaNaInterface(bool pistaVisivel)
        {
            if (Event.current.type != EventType.Repaint || alturaDaAgua <= 0.001f || cameraDaAgua == null ||
                materialDaInterface == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            Vector3 origem = cameraDaAgua.WorldToScreenPoint(transform.position);
            Vector3 horizontal = cameraDaAgua.WorldToScreenPoint(transform.position + Vector3.right) - origem;
            Vector3 vertical = cameraDaAgua.WorldToScreenPoint(transform.position + Vector3.up) - origem;
            if (!ProjetarNaInterface(origem, horizontal, vertical, Screen.width, Screen.height,
                    out Vector4 eixoX, out Vector4 eixoY))
                return;

            Rect viewport = cameraDaAgua.pixelRect;
            materialDaInterface.SetVector(TelaParaAguaX, eixoX);
            materialDaInterface.SetVector(TelaParaAguaY, eixoY);
            materialDaInterface.SetVector(ViewportDaAgua, new Vector4(viewport.xMin / Screen.width,
                viewport.yMin / Screen.height, viewport.xMax / Screen.width, viewport.yMax / Screen.height));
            float tempo = Time.unscaledTime;
            materialDaInterface.SetVector(LimitesDaAgua, new Vector4(area.width, alturaDaAgua,
                AlturaDaSuperficie(0f, tempo), AlturaDaSuperficie(area.width, tempo)));
            materialDaInterface.SetFloat(PistaVisivel, pistaVisivel ? 1f : 0f);
            materialDaInterface.SetFloat(TempoDaAgua, tempo);
            Graphics.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), materialDaInterface.mainTexture,
                materialDaInterface);
        }

        private static bool ProjetarNaInterface(Vector2 origem, Vector2 horizontal, Vector2 vertical,
            float largura, float altura, out Vector4 eixoX, out Vector4 eixoY)
        {
            eixoX = eixoY = default;
            float determinante = horizontal.x * vertical.y - vertical.x * horizontal.y;
            if (Mathf.Abs(determinante) <= 0.0001f)
                return false;

            float a = vertical.y / determinante;
            float b = -vertical.x / determinante;
            float c = -horizontal.y / determinante;
            float d = horizontal.x / determinante;
            eixoX = new Vector4(a * largura, b * altura, -a * origem.x - b * origem.y, 0f);
            eixoY = new Vector4(c * largura, d * altura, -c * origem.x - d * origem.y, 0f);
            return true;
        }
    }
}
