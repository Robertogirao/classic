using System;
using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    public sealed partial class PainelDeEventos
    {
        private RodaElemental previa;
        public static string NomeDoElemento(int i) => RodaElemental.Nomes[i];

        private readonly struct Camada : IDisposable
        {
            private readonly Matrix4x4 matriz;
            private readonly Color cor;

            internal Camada(Rect area, Texture2D sombra, float alpha)
            {
                cor = GUI.color;
                matriz = GUI.matrix;
                GUI.color = Alfa(cor, alpha);
                Pintar(area, sombra, Color.white);
                float escala = Mathf.Min(area.width / 960f, area.height / 454f);
                GUI.matrix = matriz * Matrix4x4.TRS(
                    new Vector3(area.center.x - 480f * escala, area.center.y - 227f * escala, 0f),
                    Quaternion.identity, new Vector3(escala, escala, 1));
            }

            internal Camada(float x, float y, float angulo, float alpha = 1f)
            {
                matriz = GUI.matrix;
                cor = GUI.color;
                GUI.color = Alfa(cor, alpha);
                GUI.matrix = matriz * Matrix4x4.TRS(new Vector3(x,y,0f),
                    Quaternion.Euler(0,0,angulo), Vector3.one);
            }

            public void Dispose()
            {
                GUI.matrix = matriz;
                GUI.color = cor;
            }
        }

        private void Faiscas(float x, float y, float raio, float t, Color cor, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float k = Mathf.Repeat(i * 7.52f + t * .15f, 1);
                float a = i * 2.39996f, d = raio * (.58f + .45f * k);
                float r = i % 4 == 0 ? 7 + i % 5 : 3 + i % 3;
                Pintar(Centro(x + d * Mathf.Cos(a), y + .56f * d * Mathf.Sin(a), r, r),
                    Imagem(i % 4 == 0 ? "Brilho" : "Luz"), Alfa(cor, Mathf.Sin(Mathf.PI * k) * .86f));
            }
        }

        private void Filete(float y, float w) =>
            Pintar(Centro(480, y, w, 2.4f), Imagem("Luz"), Ouro);

        internal void Entrada(Rect area, int ficha, int n, int vagas, float progresso)
        {
            if (ficha >= 2 && EntradaPronta(ficha))
            {
                entradas[ficha].Desenhar(area, progresso, n, vagas);
                return;
            }
            // Se todas as entradas estiverem desligadas, preserva apenas o aviso estático.
            float t = ficha == 1 ? progresso * 2.19f : 1.28f;
            float u = EntradaRapida(t / .42f), v = EntradaRapida((t - .13f) / .48f);
            using var camada = new Camada(area, Imagem("Sombra"), u * (1 - Suave((t - 1.88f) / .31f)));
            float y = 159 + 26 * (1 - u);
            if (ficha == 1)
            {
                using (new Camada(480,y,37f*t))
                    Pintar(Centro(0,0,368,368),Imagem("Asas"),Color.white);
                Faiscas(480,y,240,t,Ouro,34);
            }
            Pintar(Centro(480,y,194*u,157*u),b2,Color.white);
            if (ficha == 1)
            {
                float tam = 12f + Mathf.Sin(t * 6f) * 6f;
                Pintar(Centro(514 + 14 * Mathf.Sin(t*2f), y-57, tam, tam), Imagem("Brilho"), Marfim);
            }
            using var titulo = new Camada(0,15*(1-v),0,v);
            Texto(Centro(480,278,715,74),"SECOND CHANCE",52,Tinta);
            Texto(Centro(480,275,715,74),"SECOND CHANCE",52,Marfim);
            Filete(309,620);
            Caixa(Centro(480,342,362,38),new Color32(9,47,45,255),Menta,1.5f,19);
            Texto(Centro(381,342,134,30),n+" RACERS",17,Color.white);
            Pintar(new Rect(456,331,1,22),Texture2D.whiteTexture,Menta);
            Texto(Centro(556,342,189,30),vagas+(vagas==1?" RETURN SPOT":" RETURN SPOTS"),18,Menta);
        }

        internal void Retornos(Rect area, IReadOnlyList<ParticipanteDoTorneio> lista, float progresso)
        {
            float t = progresso * 2.91f;
            using var camada = new Camada(area, Imagem("Sombra"),
                EntradaRapida(t / .36f) * (1 - Suave((t - 2.49f) / .42f)));
            Luz(480,225,640,Alfa(Menta,.12f));
            Pintar(Centro(480,68,81,65.6f),b2,Color.white);
            Texto(Centro(480,124,628,55),"BACK IN THE RACE",36,Marfim);
            Filete(155,630);
            Faiscas(480,209,410,t,Ouro,44);
            int n = lista.Count;
            float passo = Mathf.Min(205,835f/n);
            for (int i=0;i<n;i++)
            {
                ParticipanteDoTorneio p = lista[i];
                float k = EntradaRapida((t - i * .055f) / .45f);
                if (k <= 0f) continue;
                float r = (n==1 ? 73 : n>4 ? 41 : 58) * (.78f + .22f*k);
                using var item = new Camada(480+(i-(n-1)*.5f)*passo,243+36*(1-k),0,k);
                Luz(0,0,r*3.6f,Alfa(Menta,.49f));
                Pintar(Centro(0,0,2*r+13,2*r+13),Imagem("Medalha"),Color.white);
                var retrato = Centro(0,0,2*r-4,2*r-4);
                if (p.Foto != null)
                    GUI.DrawTexture(retrato,p.Foto.texture,ScaleMode.ScaleToFit,true);
                else
                {
                    Pintar(retrato,Texture2D.whiteTexture,p.Cor,r);
                    Texto(retrato,p.Numero.ToString("00"),Mathf.RoundToInt(r*.77f),Tinta);
                }
                Pintar(Centro(0,r,26,26),Imagem("Seta"),Color.white);
                string nome = string.IsNullOrWhiteSpace(p.Nome) ? "RACER "+p.Numero.ToString("00") : p.Nome;
                float w = n == 1 ? 440 : Mathf.Min(192,passo-5);
                if (n >= 4 && nome.Length > 12 && nome.Contains(" "))
                {
                    int meio = nome.Length/2, a = nome.LastIndexOf(' ',meio), b = nome.IndexOf(' ',meio);
                    int pos = a<0?b:b<0||meio-a<=b-meio?a:b;
                    Texto(Centro(0,r+31,w,26),nome.Substring(0,pos),16,Color.white);
                    Texto(Centro(0,r+50,w,26),nome.Substring(pos+1),16,Color.white);
                }
                else Texto(Centro(0,r+34,w,33),nome,n>4?15:19,Color.white);
            }
        }

        internal void Roleta(Rect area, RodaElemental roda, float segundos, float giro)
        {
            using var camada = new Camada(area, Imagem("Sombra"), 1f);
            Texto(Centro(480,54,500,45),"SPECIAL STAGE",25,Marfim);
            Luz(480,239,450,Alfa(Ouro,.24f));
            float angulo = roda.Angulo(segundos / giro);
            using (new Camada(480,244,angulo))
            {
                Pintar(Centro(0,0,308,308),Imagem("Aro"),Color.white);
                for (int i=0;i<6;i++)
                {
                    using var setor = new Camada(0,0,i*60f);
                    float tom = i % 2 == 0 ? .83f : 1f;
                    Pintar(new Rect(-72,-139,144,142),setores[roda.Setores[i]],new Color(tom,tom,tom,1));
                }
            }
            Pintar(Centro(480,244,84,84),Imagem("Centro"),Color.white);
            Pintar(Centro(480,100,39,39),Imagem("Ponteiro"),Color.white);
            if (segundos >= giro)
            {
                Luz(480,155,100,Alfa(Luzes[roda.Escolhido],.43f));
                Pintar(Centro(480,244,51,51),simbolos[roda.Escolhido],Color.white);
            }
            else Pintar(Centro(480,244,56,56),Imagem("Brilho"),Ouro);
        }

        internal void Revelar(Rect area, RodaElemental roda, float progresso, int n, int vagas)
        {
            int idx = roda.Escolhido;
            Color luz = Luzes[idx];
            float t = progresso * 2.28f;
            using var camada = new Camada(area, Imagem("Sombra"), 1 - Suave((t-1.92f)/.36f));
            Filete(61,443);
            Texto(Centro(480,85,414,40),"SPECIAL STAGE",18,Marfim);
            Faiscas(480,220,315,t,luz,31);
            float u = EntradaRapida(t/.39f);
            var ficha = elementos[idx];
            if (ficha != null && ficha.Pronta)
                ficha.Desenhar(Centro(480,180,196,180),progresso,n,vagas);
            else if (idx == 1)
            {
                Pintar(Centro(480,180,244*u,244*u),Imagem("Agua"),Color.white);
                using var agua = new Camada(480,180,14.3f*t);
                Pintar(Centro(0,0,246*u,246*u),Imagem("Fluxo"),Color.white);
            }
            else
            {
                Luz(480,180,220*u,Alfa(luz,.56f));
                Pintar(Centro(480,180,112*u,112*u),simbolos[idx],Color.white);
            }
            Texto(Centro(480,291,615,68),RodaElemental.Nomes[idx],47,luz);
            using var aviso = new Camada(0,0,0,EntradaRapida((t-.21f)/.38f));
            Caixa(Centro(480,358,412,60),Tinta,Ouro,1.7f,30);
            int fonte = 42+Mathf.RoundToInt(7.6f*Mathf.Sin(Mathf.PI*Suave((t-.27f)/.42f)));
            Texto(Centro(332,358,93,67),"×2",fonte,Ouro);
            Pintar(new Rect(388,341,1.5f,34),Texture2D.whiteTexture,Ouro);
            Texto(Centro(532,358,260,41),"DOUBLE ELIMINATION",21,Color.white);
        }

        // Chamado somente pela janela de prévia, sem tocar no catálogo ou iniciar uma cena.
        public void PreviaElemento(Rect area, int indice, float segundos, float giro, float revelacao)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (previa == null || previa.Escolhido != indice)
                previa = new RodaElemental(NomeDoElemento(indice), RodaElemental.Nomes);
            if (segundos < giro+.32f) Roleta(area,previa,segundos,giro);
            else Revelar(area,previa,Mathf.Clamp01((segundos-giro-.32f)/revelacao),30,26);
        }
    }
}
