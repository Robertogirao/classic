using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    public sealed class PaletaNaPista : IDisposable
    {
        private readonly PaletaDeCores.CoresDaPista cores;
        private readonly Texture2D texturaDoFundo;
        private readonly Dictionary<Renderer, Material> materiaisOriginais = new Dictionary<Renderer, Material>();
        private Sprite fundoDaCena;
        private Camera cameraDaPrevia;

        internal PaletaNaPista(PaletaDeCores.CoresDaPista cores)
        {
            this.cores = cores;
            if (cores.fundoDaArena.Alterado(PaletaDeCores.PistaOriginal.fundoDaArena))
                texturaDoFundo = ZappyVisual.CriarDegrade("Fundo da arena da paleta", cores.fundoDaArena, 128, 76);
        }

        private static TesteDaPista PistaDaCena(Scene cena) => cena.GetRootGameObjects()
            .SelectMany(raiz => raiz.GetComponentsInChildren<TesteDaPista>())
            .FirstOrDefault(teste => teste.Configurada);

        // A mesma regra vale para o sprite da arena e para sua cópia no enquadramento de gravação.
        // Consulta somente a cena em preparação, inclusive quando a Oficina salva uma cópia com outro nome.
        internal static bool PreservarFundoElemental(Scene cena, SpriteRenderer fundo, TesteDaPista pista = null)
        {
            if (fundo == null || fundo.sprite == null || !fundo.enabled || fundo.forceRenderingOff ||
                !fundo.gameObject.activeInHierarchy)
                return false;

            if (pista == null)
                pista = PistaDaCena(cena);
            return pista != null && ((pista.TryGetComponent(out ArenaWater agua) && agua.isActiveAndEnabled) ||
                                     (pista.TryGetComponent(out ArenaFire fogo) && fogo.isActiveAndEnabled));
        }

        public static IDisposable AplicarNaPrevia(Scene cena, Camera camera, PaletaDeCores paleta)
        {
            if (paleta == null)
                return null;

            PaletaDeCores.CoresDaPista cores = paleta.Pista;
            var visual = new PaletaNaPista(cores) { cameraDaPrevia = camera };
            try
            {
                TesteDaPista pista = PistaDaCena(cena);
                visual.Aplicar(cena, pista, camera);

                SpriteRenderer renascimento = pista != null ? pista.VisualDoRenascimento : null;
                if (renascimento != null)
                    renascimento.color = cores.renascimento;
                WallpaperDoTorneio.Aplicar(camera, cena, cores.wallpaper, cores.opacidadeDoWallpaper);
                return visual;
            }
            catch
            {
                visual.Descartar();
                throw;
            }
        }

        internal void Aplicar(Scene cena, TesteDaPista pista, Camera camera)
        {
            // As cenas anteriores podem já ter sido descarregadas.
            foreach (Renderer visual in materiaisOriginais.Keys.Where(item => item == null).ToArray())
                materiaisOriginais.Remove(visual);
            ZappyVisual.Descartar(fundoDaCena);
            fundoDaCena = null;
            PaletaDeCores.CoresDaPista original = PaletaDeCores.PistaOriginal;
            if (camera != null && cores.fundoDaCamera != original.fundoDaCamera)
                camera.backgroundColor = cores.fundoDaCamera;

            var tratados = new HashSet<SpriteRenderer>();
            if (pista != null)
                Guardar(tratados, pista.VisualDoRenascimento);
            Transform arena = ContencaoDaArena.EncontrarArena(cena, out _, out _);
            if (arena != null)
            {
                Transform baseDoFundo = arena.Find("Fundo");
                if (baseDoFundo != null)
                {
                    SpriteRenderer fundo = baseDoFundo.GetComponentInChildren<SpriteRenderer>(true);
                    Guardar(tratados, PreservarFundoElemental(cena, fundo, pista) ? fundo : AplicarFundo(fundo));
                }
                PintarGrupo(arena.Find("Parede esquerda"), cores.paredesEMoldura, original.paredesEMoldura, tratados);
                PintarGrupo(arena.Find("Parede direita"), cores.paredesEMoldura, original.paredesEMoldura, tratados);
                PintarGrupo(arena.Find("Teto"), cores.paredesEMoldura, original.paredesEMoldura, tratados);
                AplicarMaterialDasParedes(arena);
            }
            if (pista != null && pista.TransformDaLargada != null)
                foreach (SpriteRenderer visual in pista.TransformDaLargada.GetComponentsInChildren<SpriteRenderer>(true))
                    if (PaletaDeCores.MesmaCor(visual.color, original.largada))
                    {
                        if (cores.largada != original.largada)
                            visual.color = PaletaDeCores.ComAlpha(cores.largada, visual.color.a);
                        tratados.Add(visual);
                    }

            foreach (GameObject raiz in cena.GetRootGameObjects())
            {
                foreach (Chegada chegada in raiz.GetComponentsInChildren<Chegada>(true))
                    Guardar(tratados, chegada.AplicarPaleta(cores));
                foreach (PontoDeRetorno retorno in raiz.GetComponentsInChildren<PontoDeRetorno>(true))
                    PintarGrupo(retorno.transform, cores.retorno, original.retorno, tratados);
                foreach (ComportaTemporizada comporta in raiz.GetComponentsInChildren<ComportaTemporizada>(true))
                    Guardar(tratados, comporta.AplicarPaleta(cores));
                foreach (BlocoQuebravel bloco in raiz.GetComponentsInChildren<BlocoQuebravel>(true))
                    Guardar(tratados, bloco.AplicarPaleta(cores));
                foreach (FormaGeometrica forma in raiz.GetComponentsInChildren<FormaGeometrica>(true))
                {
                    if (forma.GetComponentInParent<Bolinha>(true) != null)
                        continue;
                    Color cor = cores.CorDaPeca(forma.Cor);
                    if (cor != forma.Cor)
                        forma.DefinirCor(cor);
                    if (cores.materialDasPecas != null && forma.TryGetComponent(out MeshRenderer visualDaForma))
                        AplicarMaterialDaPeca(visualDaForma);
                }

                foreach (SpriteRenderer visual in raiz.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (tratados.Contains(visual))
                        continue;
                    Color cor = cores.CorDaPeca(visual.color);
                    if (cor != visual.color && visual.GetComponentInParent<Bolinha>(true) == null)
                    {
                        visual.color = cor;
                        AplicarMaterialDaPeca(visual);
                    }
                }
            }
        }

        private void AplicarMaterialDasParedes(Transform arena)
        {
            if (cores.materialDasPecas == null)
                return;

            foreach (string nome in new[] { "Parede esquerda", "Parede direita", "Teto" })
            {
                Transform grupo = arena.Find(nome);
                if (grupo != null)
                    foreach (SpriteRenderer visual in grupo.GetComponentsInChildren<SpriteRenderer>(true))
                        AplicarMaterialDaPeca(visual);
            }
        }

        private void AplicarMaterialDaPeca(Renderer visual)
        {
            Material material = cores.materialDasPecas;
            if (material == null || material.shader == null || !material.shader.isSupported ||
                materiaisOriginais.ContainsKey(visual))
                return;

            materiaisOriginais.Add(visual, visual.sharedMaterial);
            visual.sharedMaterial = material;
        }

        private void RestaurarMateriais()
        {
            foreach (var entrada in materiaisOriginais)
                if (entrada.Key != null && entrada.Key.sharedMaterial == cores.materialDasPecas)
                    entrada.Key.sharedMaterial = entrada.Value;
            materiaisOriginais.Clear();
        }

        private SpriteRenderer AplicarFundo(SpriteRenderer visual)
        {
            if (visual == null || visual.sprite == null || texturaDoFundo == null)
                return visual;

            Sprite original = visual.sprite;
            Vector2 pivo = new Vector2(original.pivot.x / original.rect.width, original.pivot.y / original.rect.height);
            fundoDaCena = Sprite.Create(texturaDoFundo, new Rect(0, 0, texturaDoFundo.width, texturaDoFundo.height),
                pivo, original.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            fundoDaCena.name = "Degradê da arena";
            fundoDaCena.hideFlags = HideFlags.HideAndDontSave;
            if (visual.drawMode == SpriteDrawMode.Simple)
            {
                Vector3 tamanho = original.bounds.size;
                Vector3 novoTamanho = fundoDaCena.bounds.size;
                Vector3 escala = visual.transform.localScale;
                escala.x *= tamanho.x / novoTamanho.x;
                escala.y *= tamanho.y / novoTamanho.y;
                visual.transform.localScale = escala;
            }
            visual.sprite = fundoDaCena;
            visual.color = PaletaDeCores.ComAlpha(Color.white, visual.color.a);
            return visual;
        }

        private static void PintarGrupo(Transform grupo, Color cor, Color original, HashSet<SpriteRenderer> tratados)
        {
            if (grupo == null)
                return;
            foreach (SpriteRenderer visual in grupo.GetComponentsInChildren<SpriteRenderer>(true))
                if (tratados.Add(visual) && cor != original)
                    visual.color = PaletaDeCores.ComAlpha(cor, visual.color.a);
        }

        private static void Guardar(HashSet<SpriteRenderer> tratados, SpriteRenderer visual)
        {
            if (visual != null)
                tratados.Add(visual);
        }

        internal void Descartar()
        {
            RestaurarMateriais();
            if (cameraDaPrevia != null && cameraDaPrevia.TryGetComponent(out WallpaperDoTorneio wallpaper))
                wallpaper.LimparVisual();
            cameraDaPrevia = null;
            ZappyVisual.Descartar(fundoDaCena);
            ZappyVisual.Descartar(texturaDoFundo);
        }

        void IDisposable.Dispose() => Descartar();
    }
}
