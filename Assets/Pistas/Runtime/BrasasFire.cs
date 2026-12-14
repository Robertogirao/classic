using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    // Uma malha dinâmica, um atlas e um material por cena. Os retratos usam ordem 10.
    internal sealed class BrasasFire
    {
        private readonly Mesh malha = new Mesh { name = "Brasa" };
        private readonly Material material;
        private readonly MeshRenderer render;
        private readonly List<Vector3> pontos = new List<Vector3>(2048);
        private readonly List<Color32> cores = new List<Color32>(2048);
        private readonly List<Vector2> uv = new List<Vector2>(2048);
        private readonly List<int> indices = new List<int>(3072);
        private float ganho;

        internal static BrasasFire Criar(Transform pai, Texture2D atlas)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null) return new BrasasFire(pai, atlas, shader);
            Debug.LogWarning("FIRE sem shader Sprites/Default.", pai);
            return null;
        }

        private BrasasFire(Transform pai, Texture2D atlas, Shader shader)
        {
            var obj = new GameObject("FIRE • Brasa") { layer = pai.gameObject.layer };
            obj.transform.SetParent(pai, true);
            material = new Material(shader) { mainTexture = atlas, renderQueue = 3000 };
            malha.MarkDynamic();
            obj.AddComponent<MeshFilter>().sharedMesh = malha;
            render = obj.AddComponent<MeshRenderer>();
            render.sharedMaterial = material;
            render.sortingOrder = 8;
            render.enabled = false;
        }

        internal void Iniciar(float valor)
        {
            ganho = Mathf.Clamp(valor, .2f, 1.5f);
            pontos.Clear(); cores.Clear(); uv.Clear(); indices.Clear();
        }

        private void Selo(int faixa, Vector2 centro, Vector2 cima, float largura, float altura, float alpha)
        {
            int i = pontos.Count;
            if (i > 64000 || alpha <= 0f) return;
            Vector2 x = new Vector2(cima.y, -cima.x) * (largura * .5f);
            Vector2 y = cima * (altura * .5f);
            pontos.Add(centro - x - y); pontos.Add(centro - x + y);
            pontos.Add(centro + x + y); pontos.Add(centro + x - y);
            float a = faixa * .25f;
            uv.Add(new Vector2(a, 0)); uv.Add(new Vector2(a, 1));
            uv.Add(new Vector2(a + .25f, 1)); uv.Add(new Vector2(a + .25f, 0));
            Color32 cor = new Color(1, 1, 1, Mathf.Clamp01(alpha * ganho));
            for (int k = 0; k < 4; k++) cores.Add(cor);
            indices.Add(i); indices.Add(i+1); indices.Add(i+2);
            indices.Add(i); indices.Add(i+2); indices.Add(i+3);
        }

        internal void Bolinha(Vector2 p, EstadoFire estado, float t, float u)
        {
            if (estado == EstadoFire.EmChamas)
            {
                float tremor = Mathf.Sin(t * 22 + p.x);
                Selo(1, p, Vector2.up, .67f, .67f, .8f + .19f * tremor);
                Selo(0, p + Vector2.up * .254f, Vector2.up, .62f, .62f + u * .25f + tremor * .077f, 1);
            }
            else if (estado == EstadoFire.Protegida)
                Selo(3, p, Vector2.up, .691f, .691f, .93f * (1f - u*u));
        }

        internal void Explosao(Vector2 p, float u, float raio)
        {
            float d = .46f + Mathf.Min(3.4f, 2f * raio) * (1f - (1f-u)*(1f-u));
            Selo(1, p, Vector2.up, d, d, .93f * (1f-u));
            Selo(2, p, Vector2.up, .85f + u, .85f + u, 1f - u);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.25664f;
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Selo(0, p + dir * (.16f + u * .64f), dir, .21f, .35f, 1f - u);
            }
        }

        internal void Aviso(Vector2 p, float d, float u)
        {
            Selo(2, p, Vector2.up, d, d, .26f + u * .71f);
            float lado = d * (.97f - .34f * u);
            Selo(1, p, Vector2.up, lado, lado, .4f + u * .55f);
        }

        internal void Erupcao(Vector2 p, float r, Vector2 eixo, bool radial, float aviso, bool ativa, float t)
        {
            if (aviso > 0f) Aviso(p, 2f * r, aviso);
            if (!ativa && aviso <= 0f) return;
            int n = radial ? 8 : 1;
            for (int j = 0; j < n; j++)
            {
                float a = j * .7854f;
                Vector2 dir = radial ? new Vector2(Mathf.Cos(a), Mathf.Sin(a)) : eixo;
                float h = r * (ativa ? .92f + .11f * Mathf.Sin(t * 35f) : .16f + aviso * .3f);
                Selo(0, p + dir * (r * (ativa ? .6f : .35f)), dir,
                    Mathf.Min(radial ? .65f : 1.1f, r * .54f), h, ativa ? .96f : .3f + .55f * aviso);
            }
        }

        internal void Projetil(Vector2 p, Vector2 eixo)
        {
            Selo(0, p - eixo * .107f, -eixo, .33f, .57f, 1f);
            Selo(2, p, eixo, .41f, .41f, 1f);
        }

        internal void Publicar()
        {
            render.enabled = pontos.Count > 0;
            if (!render.enabled) return;
            malha.Clear();
            malha.SetVertices(pontos);
            malha.SetUVs(0, uv);
            malha.SetColors(cores);
            malha.SetTriangles(indices, 0, true);
        }

        internal void Descartar()
        {
            if (render != null)
            {
                render.enabled = false;
                ZappyVisual.Descartar(render.gameObject);
            }
            ZappyVisual.Descartar(material);
            ZappyVisual.Descartar(malha);
        }
    }
}
