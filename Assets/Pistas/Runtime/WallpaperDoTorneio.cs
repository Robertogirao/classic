using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class WallpaperDoTorneio : MonoBehaviour
    {
        private Camera cameraDaPista;
        private Texture2D imagem;
        private SpriteRenderer fundo;
        private SpriteRenderer visual;
        private Sprite sprite;
        private float proporcaoDoSprite;

        internal static void Aplicar(Camera camera, Scene cena, Texture2D imagem, float opacidade)
        {
            if (camera.TryGetComponent(out WallpaperDoTorneio wallpaper))
                wallpaper.LimparVisual();
            if (imagem == null || !(opacidade > 0f) || !camera.orthographic)
                return;

            SpriteRenderer fundo = EnquadramentoDaPista.ObterFundoVisivel(camera, cena);
            if (PaletaNaPista.PreservarFundoElemental(cena, fundo))
                return;

            if (wallpaper == null)
                wallpaper = camera.gameObject.AddComponent<WallpaperDoTorneio>();
            wallpaper.Configurar(camera, imagem, fundo, Mathf.Clamp01(opacidade));
        }

        private void Configurar(Camera camera, Texture2D textura, SpriteRenderer fundoVisivel, float opacidade)
        {
            cameraDaPista = camera;
            imagem = textura;
            fundo = fundoVisivel;
            GameObject objeto = CriarSuporte();
            visual = objeto.AddComponent<SpriteRenderer>();
            objeto.layer = fundo != null ? fundo.gameObject.layer : ObterCamadaVisivel();
            objeto.transform.SetParent(fundo != null ? fundo.transform : transform, false);
            visual.sortingLayerID = fundo != null ? fundo.sortingLayerID : SortingLayer.layers[0].id;
            visual.sortingOrder = fundo != null ? Mathf.Min(fundo.sortingOrder + 1, short.MaxValue) : short.MinValue;
            visual.color = new Color(1f, 1f, 1f, opacidade);
            OnPreCull();
        }

        private GameObject CriarSuporte()
        {
            const string nome = "Wallpaper do torneio";
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                GameObject objeto = UnityEditor.EditorUtility.CreateGameObjectWithHideFlags(nome, HideFlags.HideAndDontSave);
                SceneManager.MoveGameObjectToScene(objeto, gameObject.scene);
                return objeto;
            }
#endif
            return new GameObject(nome);
        }

        private int ObterCamadaVisivel()
        {
            for (int camada = 0; camada < 32; camada++)
                if ((cameraDaPista.cullingMask & (1 << camada)) != 0)
                    return camada;
            return gameObject.layer;
        }

        private void OnPreCull()
        {
            if (visual == null || cameraDaPista.pixelWidth <= 0 || cameraDaPista.pixelHeight <= 0)
                return;

            Transform suporte = visual.transform.parent;
            Vector3 escala = suporte.lossyScale;
            if (escala.x == 0f || escala.y == 0f || escala.z == 0f)
                return;

            Bounds area = fundo != null ? fundo.localBounds : AreaDaCamera(escala);
            float largura = area.size.x * Mathf.Abs(escala.x);
            float altura = area.size.y * Mathf.Abs(escala.y);
            if (largura <= 0f || altura <= 0f)
                return;

            float proporcao = largura / altura;
            if (sprite == null || !Mathf.Approximately(proporcao, proporcaoDoSprite))
                RecriarSprite(proporcao);

            visual.transform.localPosition = area.center;
            visual.transform.localScale = new Vector3(area.size.x / sprite.bounds.size.x, area.size.y / sprite.bounds.size.y, 1f);
        }

        private Bounds AreaDaCamera(Vector3 escala)
        {
            float altura = cameraDaPista.orthographicSize * 2.002f;
            float distancia = Mathf.Lerp(cameraDaPista.nearClipPlane, cameraDaPista.farClipPlane, 0.95f);
            return new Bounds(new Vector3(0f, 0f, distancia / escala.z),
                new Vector3(altura * cameraDaPista.aspect / Mathf.Abs(escala.x), altura / Mathf.Abs(escala.y), 0f));
        }

        private void RecriarSprite(float proporcao)
        {
            // Recorte central, mantendo a proporção da imagem ao cobrir o fundo.
            float largura = Mathf.Min(imagem.width, imagem.height * proporcao);
            float altura = Mathf.Min(imagem.height, imagem.width / proporcao);
            var recorte = new Rect((imagem.width - largura) * 0.5f, (imagem.height - altura) * 0.5f, largura, altura);
            Sprite anterior = sprite;
            sprite = Sprite.Create(imagem, recorte, new Vector2(0.5f, 0.5f), Mathf.Max(largura, altura), 0, SpriteMeshType.FullRect);
            visual.sprite = sprite;
            proporcaoDoSprite = proporcao;
            ZappyVisual.Descartar(anterior);
        }

        private void OnDestroy() => LimparVisual();

        internal void LimparVisual()
        {
            if (visual != null)
            {
                visual.enabled = false;
                ZappyVisual.Descartar(visual.gameObject);
            }
            ZappyVisual.Descartar(sprite);
            visual = null;
            sprite = null;
            imagem = null;
            fundo = null;
        }
    }
}
