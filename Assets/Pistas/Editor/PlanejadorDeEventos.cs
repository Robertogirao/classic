using System;
using System.Collections.Generic;
using System.Linq;

namespace PistasModulares
{
    // Dados comuns à prévia e à execução. As identidades só são definidas pelas chegadas.
    internal static class PlanejadorDeEventos
    {
        internal enum Tipo { Classic, SpecialStage, SecondChance }

        internal sealed class Opcoes
        {
            internal int Participantes, Eliminacoes, Semente;
            internal bool Especiais, Repescagens, Repetir, SoPacote, Simulacao;
            internal string Abertura;
            internal int BaseClassic => (Participantes + Eliminacoes - 2) / Eliminacoes;
        }

        internal sealed class Quadro
        {
            internal string Nome, Caminho, Elemento;
            internal int Minimo, Maximo;
            internal bool Final, Pacote;
            internal bool Especial => !string.IsNullOrEmpty(Elemento);
            internal bool Aceita(int n) => Minimo <= n && n <= Maximo;
        }

        internal sealed class Etapa
        {
            internal int Numero, Largada, Vagas, Eliminacoes, Retornos, Ativos, Fora;
            internal Tipo Tipo;
            internal Quadro Quadro;
            internal string NomeDoTipo => Nome(Tipo);
        }

        internal sealed class Plano
        {
            internal readonly Opcoes Config;
            internal readonly List<Etapa> Etapas = new List<Etapa>();
            internal int Especiais, Repescagens;
            internal string Erro, Observacao;
            internal bool Valido => Erro == null && Etapas.Count > 0;
            internal Plano(Opcoes config) => Config = config;
        }

        internal static string Nome(Tipo tipo) => tipo == Tipo.Classic ? "Classic" :
            tipo == Tipo.SpecialStage ? "Special Stage" : "Second Chance";

        internal static int Retornos(int elegiveis) => (elegiveis + 9) / 10;

        // O Classic puro recebe os quadros do sorteio original, incluindo as opções manuais.
        internal static Plano DescreverClassic(Opcoes config, IEnumerable<Quadro> quadros)
        {
            var plano = new Plano(config);
            int ativos = config.Participantes;
            foreach (Quadro quadro in quadros)
            {
                Etapa etapa = Simular(config, plano.Etapas.Count + 1, Tipo.Classic, ativos);
                etapa.Quadro = quadro;
                plano.Etapas.Add(etapa);
                ativos = etapa.Ativos;
            }
            return plano;
        }

        private static Etapa Simular(Opcoes config, int numero, Tipo tipo, int ativos)
        {
            // Na repescagem, as vagas são retornos. Os demais já estavam eliminados.
            bool repescagem = tipo == Tipo.SecondChance;
            int largada = repescagem ? config.Participantes - ativos : ativos;
            int retornos = repescagem ? Retornos(largada) : 0;
            int eliminacoes = repescagem ? 0 : tipo == Tipo.SpecialStage
                ? 2 * config.Eliminacoes : Math.Min(config.Eliminacoes, ativos - 1);
            int depois = ativos - eliminacoes + retornos;
            return new Etapa
            {
                Numero = numero, Tipo = tipo, Largada = largada,
                Vagas = repescagem ? retornos : depois, Eliminacoes = eliminacoes,
                Retornos = retornos, Ativos = depois, Fora = config.Participantes - depois
            };
        }

        private static (int minS, int maxS, int minR, int maxR) Faixa(int etapas)
        {
            if (etapas <= 5) return (0, 1, 0, 0);
            if (etapas <= 10) return (1, 1, 0, 1);
            if (etapas <= 20) return (1, 1, 1, 1);
            if (etapas <= 35) return (1, 2, 1, 1);
            if (etapas <= 50) return (2, 2, 1, 1);
            return (2, 3, 1, 2);
        }

        internal static Plano Gerar(Opcoes config, IEnumerable<Quadro> biblioteca)
        {
            Plano Falha(string motivo) => new Plano(config) { Erro = motivo };
            if (config.Participantes < 2 || config.Participantes > 100 ||
                config.Eliminacoes < 1 || config.Eliminacoes >= config.Participantes)
                return Falha("Use de 2 a 100 bolinhas. As eliminações devem ser positivas e menores que a largada.");

            Quadro[] quadros = biblioteca.OrderBy(q => q.Elemento, StringComparer.Ordinal)
                .ThenBy(q => q.Caminho, StringComparer.Ordinal).ToArray();
            if (!config.Simulacao && quadros.Any(q => q.Especial && string.IsNullOrWhiteSpace(q.Caminho)))
                return Falha("O catálogo executável contém um elemento de simulação sem cena.");
            if (!string.IsNullOrEmpty(config.Abertura))
            {
                Quadro inicio = quadros.FirstOrDefault(q => !q.Especial && q.Caminho == config.Abertura);
                if (inicio == null)
                    return Falha("O quadro de abertura saiu da biblioteca. Escolha outro ou volte a sortear a abertura.");
                if (!inicio.Aceita(config.Participantes))
                    return Falha($"A abertura {inicio.Nome} aceita de {inicio.Minimo} a {inicio.Maximo} bolinhas. " +
                        $"A largada tem {config.Participantes}.");
            }

            // Sorteio sem reposição entre pares permitidos pela tabela, antes de fixar o total.
            // Cada par é testado com a contagem integral. Um descarte é sempre informado.
            var faixa = Faixa(config.BaseClassic);
            var pares = new List<(int especiais, int repescagens)>();
            for (int s = config.Especiais ? faixa.minS : 0; s <= (config.Especiais ? faixa.maxS : 0); s++)
            for (int r = config.Repescagens ? faixa.minR : 0; r <= (config.Repescagens ? faixa.maxR : 0); r++)
                if (!config.Especiais || !config.Repescagens || s == r || s == r + 1)
                    pares.Add((s, r));

            var sorteio = new Random(config.Semente);
            Misturar(pares, sorteio);
            var motivos = new List<string>();
            foreach (var par in pares)
            {
                var busca = new Busca(config, quadros, par.especiais, par.repescagens, sorteio);
                if (busca.Tentar())
                {
                    Plano plano = busca.Plano;
                    if (motivos.Count > 0)
                        plano.Observacao = "Combinações descartadas antes de fechar o plano (especiais + repescagens) — " +
                            string.Join("\n", motivos);
                    return plano;
                }
                motivos.Add($"{par.especiais} + {par.repescagens} — {busca.Motivo}");
                if (busca.AtingiuLimite)
                    break; // Não trocar a contagem após uma busca inconclusiva.
            }
            return Falha("Não foi possível montar o plano (especiais + repescagens).\n" + string.Join("\n", motivos));
        }

        private static void Misturar<T>(IList<T> itens, Random sorteio)
        {
            for (int i = itens.Count - 1; i > 0; i--)
            {
                int j = sorteio.Next(i + 1);
                (itens[i], itens[j]) = (itens[j], itens[i]);
            }
        }

        private sealed class Busca
        {
            private const int Limite = 8192;
            private readonly Opcoes config;
            private readonly Quadro[] quadros;
            private readonly Random sorteio;
            private readonly int abertura;
            private readonly int elementosDisponiveis;
            private readonly List<int[]> candidatos = new List<int[]>();
            private readonly Dictionary<(Tipo, int, bool, bool), int[]> cache = new Dictionary<(Tipo, int, bool, bool), int[]>();
            private readonly int[] dono, visitado;
            private int tentativa, visita, maiorAvanco = -1;
            internal readonly Plano Plano;
            internal string Motivo { get; private set; }
            internal bool AtingiuLimite => tentativa > Limite;

            internal Busca(Opcoes config, Quadro[] quadros, int especiais, int repescagens, Random sorteio)
            {
                this.config = config;
                this.quadros = quadros;
                this.sorteio = sorteio;
                elementosDisponiveis = quadros.Count(q => q.Especial);
                Plano = new Plano(config) { Especiais = especiais, Repescagens = repescagens };
                abertura = string.IsNullOrEmpty(config.Abertura) ? -1 :
                    Array.FindIndex(quadros, q => !q.Especial && q.Caminho == config.Abertura);
                dono = Enumerable.Repeat(-1, quadros.Length).ToArray();
                visitado = new int[quadros.Length];
            }

            // A exceção do único elemento nunca libera a repetição de um quadro normal.
            private bool PodeRepetir(Tipo tipo) =>
                config.Repetir || (tipo == Tipo.SpecialStage && elementosDisponiveis == 1);

            internal bool Tentar()
            {
                int n = config.Participantes, k = config.Eliminacoes;
                if (Plano.Especiais > 0 && elementosDisponiveis == 0)
                    return Falhar("Faltam elementos disponíveis com cena exclusiva para Special Stage.");
                if (!PodeRepetir(Tipo.SpecialStage) && Plano.Especiais > elementosDisponiveis)
                    return Falhar($"São necessários {Plano.Especiais} elementos distintos. " +
                        $"Há {elementosDisponiveis} disponíveis e a repetição está desligada.");
                if (!config.Repetir)
                {
                    // Limite inferior antes de buscar posições. Cada Special substitui dois
                    // cortes normais e cada repescagem usa um quadro da biblioteca normal.
                    int retornosMinimos = 0;
                    for (int i = 0; i < Plano.Repescagens; i++)
                        retornosMinimos += Retornos(Math.Max(2, (n * Janela(i).min + 99) / 100));
                    int minimo = (n + retornosMinimos + k - 2) / k - 2 * Plano.Especiais + Plano.Repescagens;
                    int disponiveis = quadros.Count(q => !q.Especial &&
                        (!config.SoPacote || q.Pacote || q.Caminho == config.Abertura));
                    if (minimo > disponiveis)
                        return Falhar($"São necessários pelo menos {minimo} quadros normais distintos. " +
                            $"Há {disponiveis} com os filtros atuais e a repetição está desligada.");
                }
                if (!Agendar(n, 0, 0))
                    return false;

                // Com reuso, maximize as cenas diferentes antes de preencher as sobras.
                for (int i = 0; i < candidatos.Count; i++)
                    if (PodeRepetir(Plano.Etapas[i].Tipo))
                        Atribuir(i, ++visita);
                var escolha = Enumerable.Repeat(-1, candidatos.Count).ToArray();
                for (int q = 0; q < dono.Length; q++)
                    if (dono[q] >= 0)
                        escolha[dono[q]] = q;
                for (int i = 0; i < escolha.Length; i++)
                {
                    if (escolha[i] < 0)
                    {
                        if (!PodeRepetir(Plano.Etapas[i].Tipo))
                            return Falhar($"STAGE {i + 1} — não foi possível reservar um quadro sem repetição.");
                        int anterior = i == 0 ? -1 : escolha[i - 1];
                        int proximo = i + 1 == escolha.Length ? -1 : escolha[i + 1];
                        escolha[i] = candidatos[i].Where(q => q != anterior && q != proximo)
                            .DefaultIfEmpty(candidatos[i][0]).First();
                    }
                    Plano.Etapas[i].Quadro = quadros[escolha[i]];
                }
                return true;
            }

            private (int min, int max) Janela(int indice) =>
                Plano.Repescagens == 1 ? (40, 60) : indice == 0 ? (30, 40) : (60, 70);

            // A profundidade da busca é o número de eventos (no máximo cinco), não o de corridas.
            private bool Agendar(int ativos, int especiais, int repescagens)
            {
                if (especiais == Plano.Especiais && repescagens == Plano.Repescagens)
                {
                    while (ativos > 1)
                        if (!Adicionar(Tipo.Classic, ref ativos))
                            return false;
                    return true;
                }

                bool especial = especiais < Plano.Especiais &&
                    (repescagens == Plano.Repescagens || especiais == repescagens);
                int k = config.Eliminacoes, n = config.Participantes;
                var (min, max) = Janela(repescagens);
                int obrigatorias = abertura >= 0 && Plano.Etapas.Count == 0 ? 1 : 0;
                var intervalos = new List<int>();
                for (int i = obrigatorias; ativos - i * k >= 2; i++)
                {
                    int antes = ativos - i * k;
                    int fora = n - antes;
                    if (especial ? antes - 2 * k >= 2 :
                        fora >= 2 && 100 * fora >= min * n && 100 * fora <= max * n)
                        intervalos.Add(i);
                }
                if (intervalos.Count == 0)
                    return Falhar(especial
                        ? $"Special Stage exige pelo menos {2 * k + 2} ativos para eliminar {2 * k} e deixar dois." +
                          (obrigatorias > 0 ? " A abertura está fixa." : "")
                        : $"Second Chance {repescagens + 1} precisa de pelo menos 2 eliminados e de {min}–{max}% " +
                          $"dos {n} originais fora. Nenhum intervalo restante atende à janela.");

                if (especial)
                {
                    intervalos.RemoveAll(i => !quadros.Any(q => q.Especial && q.Aceita(ativos - i * k)));
                    if (intervalos.Count == 0)
                    {
                        string limites = string.Join(", ", quadros.Where(q => q.Especial)
                            .Select(q => $"{q.Elemento} ({q.Minimo}–{q.Maximo})"));
                        return Falhar($"Special Stage {especiais + 1} — nenhuma largada possível com " +
                            $"corte de {2 * k} e dois ou mais sobreviventes atende aos limites de {limites}.");
                    }
                }

                Misturar(intervalos, sorteio);
                int inicio = Plano.Etapas.Count;
                foreach (int intervalo in intervalos)
                {
                    if (++tentativa > Limite)
                    {
                        Motivo = $"Limite de {Limite} tentativas alcançado. Tente outra semente. Último impedimento — {Motivo}";
                        return false;
                    }
                    int restantes = ativos;
                    bool ok = true;
                    for (int i = 0; ok && i < intervalo; i++)
                        ok = Adicionar(Tipo.Classic, ref restantes);
                    if (ok && Adicionar(especial ? Tipo.SpecialStage : Tipo.SecondChance, ref restantes) &&
                        Agendar(restantes, especiais + (especial ? 1 : 0), repescagens + (especial ? 0 : 1)))
                        return true;
                    if (AtingiuLimite)
                        return false;

                    // As trocas entre as etapas anteriores continuam válidas na próxima distribuição.
                    for (int q = 0; q < dono.Length; q++)
                        if (dono[q] >= inicio)
                            dono[q] = -1;
                    candidatos.RemoveRange(inicio, candidatos.Count - inicio);
                    Plano.Etapas.RemoveRange(inicio, Plano.Etapas.Count - inicio);
                }
                return false;
            }

            private bool Adicionar(Tipo tipo, ref int ativos)
            {
                int i = Plano.Etapas.Count;
                Etapa etapa = Simular(config, i + 1, tipo, ativos);
                int[] opcoes = Candidatos(etapa);
                if (opcoes.Length == 0)
                    return Falhar($"STAGE {i + 1} · {etapa.NomeDoTipo} — faltou um " +
                        (tipo == Tipo.SpecialStage ? "elemento" : "quadro normal") +
                        $" compatível com {etapa.Largada} bolinhas. Verifique os limites, a categoria e os filtros.");
                candidatos.Add(opcoes);
                if (!PodeRepetir(tipo) && !Atribuir(i, ++visita))
                    return Falhar($"STAGE {i + 1} · {etapa.NomeDoTipo} — não há quadros distintos suficientes " +
                        $"para atender às largadas até aqui ({etapa.Largada} nesta etapa). Repetição desligada.");
                Plano.Etapas.Add(etapa);
                ativos = etapa.Ativos;
                return true;
            }

            private int[] Candidatos(Etapa etapa)
            {
                bool fixa = etapa.Numero == 1 && abertura >= 0;
                bool final = etapa.Tipo == Tipo.Classic && etapa.Vagas == 1;
                var chave = (etapa.Tipo, etapa.Largada, final, fixa);
                if (cache.TryGetValue(chave, out int[] lista))
                    return lista;

                if (fixa)
                    return cache[chave] = new[] { abertura };

                bool especial = etapa.Tipo == Tipo.SpecialStage;
                var opcoes = new List<int>();
                var finais = new List<int>();
                for (int i = 0; i < quadros.Length; i++)
                {
                    Quadro q = quadros[i];
                    if (q.Especial != especial || !q.Aceita(etapa.Largada))
                        continue;
                    if (!especial && ((config.SoPacote && !q.Pacote) || (!config.Repetir && i == abertura)))
                        continue;
                    if (q.Final)
                        finais.Add(i);
                    else
                        opcoes.Add(i);
                }
                if (final && finais.Count > 0)
                    opcoes = finais;
                Misturar(opcoes, sorteio);
                return cache[chave] = opcoes.ToArray();
            }

            // Caminho aumentante. Um quadro raro pode ser liberado realocando outras etapas.
            private bool Atribuir(int etapa, int marca)
            {
                foreach (int q in candidatos[etapa])
                    if (dono[q] < 0)
                    {
                        dono[q] = etapa;
                        return true;
                    }
                foreach (int q in candidatos[etapa])
                {
                    if (visitado[q] == marca)
                        continue;
                    visitado[q] = marca;
                    if (Atribuir(dono[q], marca))
                    {
                        dono[q] = etapa;
                        return true;
                    }
                }
                return false;
            }

            private bool Falhar(string motivo)
            {
                if (Plano.Etapas.Count >= maiorAvanco)
                {
                    maiorAvanco = Plano.Etapas.Count;
                    Motivo = motivo;
                }
                return false;
            }
        }
    }
}
