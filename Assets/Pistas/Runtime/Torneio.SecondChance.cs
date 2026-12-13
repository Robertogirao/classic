using System;
using System.Collections.Generic;
using System.Linq;

namespace PistasModulares
{
    public sealed partial class Torneio
    {
        // A mesma conferência é feita antes do Play e depois da leitura da sessão.
        // O plano contém somente números e cenas. As identidades dependem das chegadas reais.
        public static string ErroDoPlano(Quadro[] sequencia, int total, int corte)
        {
            if (sequencia == null || sequencia.Length == 0 || total < 2 || total > TesteDaPista.MaximoDeBolinhas ||
                corte < 1 || corte >= total)
                return "Confira o elenco, as eliminações e a sequência de quadros do torneio.";

            int chances = sequencia.Count(q => q != null && q.secondChance);
            if (chances > 2)
                return "O plano contém mais de duas repescagens.";
            int especiais = sequencia.Count(q => q != null && q.Especial);
            if (especiais > 3)
                return "O plano contém mais de três Special Stages.";
            bool alternar = especiais > 0 && chances > 0;
            bool proximoEspecial = true;

            int ativos = total, realizadas = 0;
            for (int i = 0; i < sequencia.Length; i++)
            {
                Quadro q = sequencia[i];
                if (q == null || q.numero != i + 1 || string.IsNullOrWhiteSpace(q.caminho) || ativos < 2)
                    return $"STAGE {i + 1} — quadro ausente ou sequência inválida.";

                if (alternar && (q.Especial || q.secondChance))
                {
                    if (q.Especial != proximoEspecial)
                        return $"STAGE {q.numero} — os eventos devem alternar começando pelo Special Stage.";
                    proximoEspecial = !proximoEspecial;
                }

                int largada = ativos;
                int vagas = Math.Max(1, ativos - corte);
                if (q.Especial)
                {
                    if (q.secondChance || q.agua.Ativo || i == sequencia.Length - 1 ||
                        !(q.elemento is "FIRE" or "WATER" or "ICE" or "LIGHTNING" or "NATURE" or "EARTH"))
                        return $"STAGE {q.numero} — Special Stage inválido. A final deve ser Classic.";
                    // A mesma cena não pode aparecer sob outro tipo, nem o mesmo elemento trocar de cena.
                    foreach (Quadro outro in sequencia)
                    {
                        if (outro == null)
                            continue;
                        bool mesmaCena = string.Equals(outro.caminho, q.caminho, StringComparison.OrdinalIgnoreCase);
                        bool mesmoElemento = outro.elemento == q.elemento;
                        if (mesmaCena != mesmoElemento)
                            return $"STAGE {q.numero} — o elemento deve ter uma única cena exclusiva.";
                    }
                    vagas = ativos - 2 * corte;
                    if (vagas < 2)
                        return $"STAGE {q.numero} — o corte de {2 * corte} exige pelo menos {2 * corte + 2} ativos.";
                    ativos = vagas;
                }
                else if (q.secondChance)
                {
                    largada = total - ativos;
                    int minimo = chances == 1 ? 40 : realizadas == 0 ? 30 : 60;
                    int maximo = chances == 1 ? 60 : realizadas == 0 ? 40 : 70;
                    if (largada < 2 || 100 * largada < total * minimo || 100 * largada > total * maximo ||
                        q.agua.Ativo || i == sequencia.Length - 1)
                        return $"STAGE {q.numero} — quadro ou janela de Second Chance inválidos.";
                    vagas = (largada + 9) / 10;
                    ativos += vagas;
                    realizadas++;
                }
                else
                    ativos = vagas;

                if (q.largada != largada || q.vagas != vagas || q.ativosApos != ativos)
                    return $"STAGE {q.numero} — as quantidades da sequência não conferem com as regras do torneio.";
            }
            return ativos == 1 ? null : "Falta uma final Classic com uma única vaga.";
        }

        // Uma chamada antiga de Iniciar pode fornecer só os quadros do Classic.
        // O Editor sempre fornece a sequência completa, já validada e numerada.
        private static Quadro[] CopiarSequencia(Quadro[] origem, int total, int corte)
        {
            bool classicAntigo = origem.All(q => q != null && !q.secondChance && !q.Especial && q.numero == 0 &&
                q.largada == 0 && q.vagas == 0 && q.ativosApos == 0);
            var copia = new Quadro[origem.Length];
            int ativos = total;
            for (int i = 0; i < origem.Length; i++)
            {
                Quadro q = copia[i] = origem[i]?.Copiar();
                if (!classicAntigo)
                    continue;
                q.numero = i + 1;
                q.largada = ativos;
                ativos = Math.Max(1, ativos - corte);
                q.vagas = q.ativosApos = ativos;
            }
            return copia;
        }

        private List<ParticipanteDoTorneio> PrepararLargada(System.Random sorteio)
        {
            // O ranking é a lista de quem está fora. Só a cópia para a corrida é embaralhada.
            var largada = quadro.secondChance ? ranking.Select(c => c.participante).ToList() : participantes;
            for (int j = largada.Count - 1; j > 0; j--)
            {
                int outro = sorteio.Next(j + 1);
                (largada[j], largada[outro]) = (largada[outro], largada[j]);
            }
            return largada;
        }

        private static bool ChegadasConferem(Quadro atual, List<ParticipanteDoTorneio> largada,
            List<ParticipanteDoTorneio> classificadas)
        {
            if (classificadas.Count != atual.vagas)
                return false;
            var disputaram = new HashSet<ParticipanteDoTorneio>(largada);
            // Remove exige a identidade original e rejeita a segunda ocorrência.
            return classificadas.All(disputaram.Remove);
        }

        private void Reintegrar(List<ParticipanteDoTorneio> retornos, int total)
        {
            var voltaram = new HashSet<ParticipanteDoTorneio>(retornos);
            ranking.RemoveAll(c => voltaram.Contains(c.participante));
            // A esteira armazena da pior colocação à melhor. A primeira vaga é da campeã.
            for (int i = 0; i < ranking.Count; i++)
                ranking[i].lugar = total - i;
            participantes.AddRange(retornos);
            entradasNaEsteira = 0;
#if UNITY_EDITOR
            string numeros = string.Join(", ", retornos.Select(p => $"#{p.Numero:00}"));
            UnityEngine.Debug.Log($"[Second Chance] STAGE {etapa} · Retornaram {numeros} · " +
                $"{participantes.Count} ativos · {ranking.Count} eliminados");
#endif
        }

        private bool ElencoConfere(int total, int ativos)
        {
            if (participantes.Count != ativos || participantes.Count + ranking.Count != total)
                return false;
            var vistos = new bool[total + 1];
            bool Registrar(ParticipanteDoTorneio p)
            {
                if (p == null || p.Numero < 1 || p.Numero > total || vistos[p.Numero])
                    return false;
                vistos[p.Numero] = true;
                return true;
            }

            foreach (ParticipanteDoTorneio p in participantes)
                if (!Registrar(p))
                    return false;
            for (int i = 0; i < ranking.Count; i++)
                if (ranking[i].lugar != total - i || !Registrar(ranking[i].participante))
                    return false;
            return true;
        }

        private void InformarDivergencia()
        {
            mostrarQuadro = false;
            abertura = false;
            mensagem = textosEmIngles
                ? $"STAGE {etapa} · Race results do not match the tournament plan."
                : $"ETAPA {etapa} · Os dados da corrida não conferem com o plano do torneio.";
            UnityEngine.Debug.LogError(mensagem);
        }
    }
}
