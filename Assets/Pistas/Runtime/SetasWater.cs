using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    // Uma malha, um material compartilhado e buffers reutilizados para todas as setas.
    internal sealed class SetasWater
    {
        private readonly Mesh malha;
        private readonly MeshRenderer visual;
        private readonly List<Vector3> vertices;
        private readonly List<Color32> cores;
        private readonly List<int> indices;
        private Rect area;
        private float nivel;

        internal SetasWater(Transform pai, Material material, int regioes)
        {
            int n = (9 + regioes * 3) * 12;
            vertices = new List<Vector3>(n);
            cores = new List<Color32>(n);
            indices = new List<int>(n);
            malha = new Mesh { name = "WATER • fluxo" };
            malha.MarkDynamic();
            var objeto = new GameObject("Correntes") { layer = pai.gameObject.layer };
            objeto.transform.SetParent(pai, false);
            objeto.AddComponent<MeshFilter>().sharedMesh = malha;
            visual = objeto.AddComponent<MeshRenderer>();
            visual.sortingOrder = -3;
            visual.sharedMaterial = material;
            visual.enabled = false;
        }

        internal void Iniciar(Rect arena, float altura, float geral, float t)
        {
            area = arena;
            nivel = altura;
            vertices.Clear();
            cores.Clear();
            indices.Clear();
            if (altura < 1.25f || Mathf.Abs(geral) < .04f) return;
            for (int i = 0; i < 3; i++)
                Grupo(new Vector2(arena.width * (.18f + i * .32f), altura - .34f), geral, t, false, 1.1f);
        }

        internal void Local(Vector2 centro, float raio, float fluxo, float t)
        {
            if (Mathf.Abs(fluxo) < .04f) return;
            Vector2 p = centro - area.min;
            float baixo = p.y - raio * .68f;
            float alto = p.y + raio * .68f;
            if (baixo > nivel - .18f || alto < .3f) return;
            p.y = alto < nivel - .18f ? alto : Mathf.Max(baixo, nivel - .18f);
            Grupo(p, fluxo, t, true, raio);
        }

        private void Grupo(Vector2 centro, float fluxo, float t, bool local, float raio)
        {
            float forca = Mathf.Clamp01(Mathf.Abs(fluxo) / 6f);
            float lado = Mathf.Sign(fluxo);
            int n = forca < .34f ? 1 : forca < .68f ? 2 : 3;
            float s = Mathf.Min(.085f + .062f * forca, raio / (2f * n + 1f));
            for (int i = 0; i < n; i++)
            {
                float pulso = .73f + .27f * Mathf.Sin(t * (2f + 5f * forca) - i * 1.4f);
                Vector2 p = centro + Vector2.right * (lado * s * (i - (n - 1f) * .5f) * 2.25f);
                if (p.x < s || p.x > area.width - s || p.y > nivel - s || p.y < .28f) continue;
                Color32 cor = new Color(0.72f, 1f, 1f, pulso * (local ? .85f : .48f));
                float x = lado * s;
                Vector2 a = p + new Vector2(-x, s), b = p + new Vector2(x, 0), c = p + new Vector2(-x, -s);
                Vector2 d = p + new Vector2(-x, -.49f * s), e = p + new Vector2(.02f * x, 0);
                Vector2 f = p + new Vector2(-x, .49f * s);
                Triangulo(a, b, f, cor);
                Triangulo(f, b, e, cor);
                Triangulo(e, b, d, cor);
                Triangulo(d, b, c, cor);
            }
        }

        private void Triangulo(Vector2 a, Vector2 b, Vector2 c, Color32 cor)
        {
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            cores.Add(cor); cores.Add(cor); cores.Add(cor);
            indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
        }

        internal void Publicar()
        {
            visual.enabled = vertices.Count > 0;
            if (!visual.enabled) return;
            malha.Clear();
            malha.SetVertices(vertices);
            malha.SetColors(cores);
            malha.SetTriangles(indices, 0, true);
        }

        internal void Descartar() => ZappyVisual.Descartar(malha);
    }
}
