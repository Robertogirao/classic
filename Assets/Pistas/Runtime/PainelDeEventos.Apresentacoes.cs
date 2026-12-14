using System;
using System.Collections.Generic;
using UnityEngine;

namespace PistasModulares
{
    public sealed partial class PainelDeEventos
    {
        private RodaElemental previa;
        private Texture2D fundoDaRoleta;
        private bool degradeDaRoleta;
        private RetratosDasEliminadas filtroDoRetorno;
        public static string NomeDoElemento(int i) => RodaElemental.Nomes[i];

        // Preparados junto com os outros recursos, antes de carregar a primeira pista.
        internal void PrepararFiltroDoRetorno() => filtroDoRetorno ??= new RetratosDasEliminadas();

        public void PrepararFundoDaRoleta(Torneio.Apresentacao config)
        {
            if (config == null || fundoDaRoleta != null) return;
            fundoDaRoleta = config.WallpaperDaPista().imagem;
            degradeDaRoleta = fundoDaRoleta == null;
            if (!degradeDaRoleta) return;
            var cores = config.paleta != null ? config.paleta.Pista : PaletaDeCores.PistaOriginal;
            fundoDaRoleta = ZappyVisual.CriarDegrade("Fundo do giro", cores.fundoDaArena, 2, 128);
        }

        internal void FundoDaRoleta(Rect area, float desdeRevelacao, float revelacao)
        {
            float transicao = Mathf.Clamp(revelacao * .7f, .1f, .6f);
            float cobertura = 1f - Suave(desdeRevelacao / transicao);
            if (cobertura <= 0f) return;
            Color anterior = GUI.color;
            try
            {
                // A parcela transparente do wallpaper deixa passar só a base neutra, nunca o elemento.
                GUI.color = Alfa(Tinta, cobertura);
                GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
                if (fundoDaRoleta == null) return;
                GUI.color = Alfa(Color.white, .90f * cobertura);
                GUI.DrawTexture(area, fundoDaRoleta, degradeDaRoleta ? ScaleMode.StretchToFill : ScaleMode.ScaleAndCrop, true);
            }
            finally { GUI.color = anterior; }
        }

        private readonly struct Camada : IDisposable
        {
            private readonly Matrix4x4 matriz;
            private readonly Color cor;

            internal Camada(Rect area, Texture2D sombra, float alpha, float intensidadeDaSombra = 1f)
            {
                cor = GUI.color;
                matriz = GUI.matrix;
                GUI.color = Alfa(cor, alpha);
                Pintar(area, sombra, Alfa(Color.white, intensidadeDaSombra));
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

        private readonly struct RetratoDeRetorno
        {
            internal readonly Texture2D foto;
            internal readonly Color cor;
            internal readonly string numero, primeira, segunda;
            internal readonly int fonte;
            internal readonly float largura;

            internal RetratoDeRetorno(ParticipanteDoTorneio participante, int total, float passo)
            {
                foto = participante.Foto != null ? participante.Foto.texture : null;
                cor = participante.Cor;
                numero = participante.Numero.ToString("00");
                string nome = string.IsNullOrWhiteSpace(participante.Nome)
                    ? "RACER " + numero : participante.Nome.Trim();
                largura = total == 1 ? 440 : Mathf.Min(192, passo - 5);
                primeira = nome;
                segunda = null;
                fonte = total > 4 ? 15 : 19;
                if (total < 4 || nome.Length <= 12) return;
                int meio = nome.Length / 2;
                int esquerda = nome.LastIndexOf(' ', meio);
                int direita = nome.IndexOf(' ', meio);
                int corte = esquerda < 0 ? direita : direita < 0 || meio - esquerda <= direita - meio ? esquerda : direita;
                if (corte < 1 || corte >= nome.Length - 1) return;
                primeira = nome.Substring(0, corte).TrimEnd();
                segunda = nome.Substring(corte + 1).TrimStart();
                fonte = 16;
            }
        }

        private RetratoDeRetorno[] retratos;
        private float passoDosRetratos;

        internal void PrepararRetornos(IReadOnlyList<ParticipanteDoTorneio> lista)
        {
            LimparRetornos();
            if (lista == null || lista.Count == 0) return;
            int n = lista.Count;
            passoDosRetratos = Mathf.Min(205, 835f / n);
            var dados = new RetratoDeRetorno[n];
            for (int i = 0; i < n; i++)
                dados[i] = new RetratoDeRetorno(lista[i], n, passoDosRetratos);
            retratos = dados;
        }

        internal void LimparRetornos() => retratos = null;

        internal void RetornoSimples(Rect area, string numeros)
        {
            float x = area.center.x, y = area.center.y;
            float largura = Mathf.Min(640, area.width - 24);
            Pintar(Centro(x, y, largura, 110), Texture2D.whiteTexture, Tinta);
            Texto(Centro(x, y - 22, largura - 16, 48), "BACK IN THE RACE", 30, Marfim);
            Texto(Centro(x, y + 22, largura - 16, 42), numeros, 23, Menta);
        }

        internal void Retornos(Rect area, float progresso, Rect[] origens = null, float subida = 1f)
        {
            if (retratos == null || area.width <= 0f || area.height <= 0f) return;
            int n = retratos.Length;
            bool daEsteira = origens != null && origens.Length == n;
            float voo = Suave((subida - .16f) / .84f);
            float cinza = 1f - Suave((subida - .24f) / .72f);
            float t = subida + progresso * 2.91f;
            float saida = 1f - Suave((progresso - .855f) / .145f);
            float visibilidade = EntradaRapida(subida / .28f) * saida;
            Color inicial = GUI.color;
            using var camada = new Camada(area, Imagem("Sombra"), visibilidade);
            Luz(480,225,640,Alfa(Menta,.12f));
            Pintar(Centro(480,68,81,65.6f),b2,Color.white);
            Texto(Centro(480,124,628,55),"BACK IN THE RACE",36,Marfim);
            Filete(155,630);
            Faiscas(480,209,410,t,Ouro,44);
            float raio = n == 1 ? 73 : n > 4 ? 41 : 58;
            float escala = Mathf.Min(area.width / 960f, area.height / 454f);
            float medalha = Suave((subida - .32f) / .55f);
            float legenda = Suave((subida - .77f) / .23f);
            // A matriz da camada é a mesma da revelação. A origem vem da esteira já em coordenadas do HUD.
            for (int i = 0; i < n; i++)
            {
                var p = retratos[i];
                float destino = 480 + (i - (n - 1) * .5f) * passoDosRetratos;
                float x = destino, y = 243, r = raio;
                if (daEsteira && voo < 1f)
                {
                    Rect origem = origens[i];
                    if (origem.height < 3f) continue;
                    x = Mathf.Lerp(480f + (origem.center.x - area.center.x) / escala, destino, voo);
                    y = Mathf.Lerp(227f + (origem.center.y - area.center.y) / escala, 243f, voo);
                    r = Mathf.Lerp(origem.height * .5f / escala, raio, voo);
                }
                Color anterior = GUI.color;
                try
                {
                    GUI.color = Alfa(inicial, saida * medalha);
                    Luz(x, y, r * 3.6f, Alfa(Menta, .49f));
                    Pintar(Centro(x,y,2*r+13,2*r+13),Imagem("Medalha"),Color.white);
                    GUI.color = Alfa(inicial, saida);
                    float lado = Mathf.Lerp(2*r*(p.foto != null ? .86f : 1f), 2*r-4, voo);
                    var imagem = Centro(x,y,lado,lado);
                    if (p.foto != null)
                    {
                        Texture foto = cinza > 0f && filtroDoRetorno != null
                            ? filtroDoRetorno.Obter(p.foto, cinza) : p.foto;
                        GUI.DrawTexture(imagem, foto, ScaleMode.ScaleToFit, true);
                    }
                    else
                    {
                        Pintar(imagem, circuloDeRetorno, RetratosDasEliminadas.Descolorir(p.cor, cinza));
                        Texto(imagem, p.numero, Mathf.RoundToInt(Mathf.Lerp(18f, raio * .7f, voo)), Tinta);
                    }
                    GUI.color = Alfa(inicial, saida * legenda);
                    Pintar(Centro(x,y+r,26,26),Imagem("Seta"),Color.white);
                    if (p.segunda != null)
                    {
                        Texto(Centro(x,y+r+31,p.largura,26),p.primeira,p.fonte,Color.white);
                        Texto(Centro(x,y+r+50,p.largura,26),p.segunda,p.fonte,Color.white);
                    }
                    else Texto(Centro(x,y+r+34,p.largura,33),p.primeira,p.fonte,Color.white);
                }
                finally { GUI.color = anterior; }
            }
        }


        internal void Roleta(Rect area, RodaElemental roda, float segundos, float giro)
        {
            // A antiga sombra de tela inteira encobriria o wallpaper de 90%.
            using var camada = new Camada(area, Imagem("Sombra"), 1f, fundoDaRoleta != null ? 0f : 1f);
            Texto(Centro(480,56,500,45),"SPECIAL STAGE",25,Tinta);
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
            using var camada = new Camada(area, Imagem("Sombra"), 1 - Suave((t-1.92f)/.36f),
                fundoDaRoleta != null ? Suave(progresso / .26f) : 1f);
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
            if (fundoDaRoleta != null)
                FundoDaRoleta(area, Mathf.Max(0f, segundos - giro - .32f), revelacao);
            if (segundos < giro+.32f) Roleta(area,previa,segundos,giro);
            else Revelar(area,previa,Mathf.Clamp01((segundos-giro-.32f)/revelacao),30,26);
        }
    }
}
