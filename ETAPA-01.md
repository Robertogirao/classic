# Zappy Marbles · Etapa 01

## Instalação e teste rápido

1. Faça uma cópia do projeto. A atualização substitui apenas `Assets/Pistas/Editor/JanelaTorneio.cs` e acrescenta três scripts de Editor com seus respectivos `.meta`.
2. Feche o Unity. Extraia **Classic-Atualizacao-Etapa-01.zip** na raiz que contém `Assets`, `Packages` e `ProjectSettings`. Mescle a pasta `Assets` e aceite a substituição do painel.
3. Abra o projeto no Unity 6000.4.11f1 e espere a compilação. Em **Torneio > Abrir painel**, localize **Planejador de eventos** acima dos botões de início.
4. Para reproduzir o exemplo do backup, use 50 bolinhas, 1 eliminação por rodada, abertura **0**, biblioteca inteira, repetição permitida e quadro especial manual vazio. Desmarque **Semente aleatória** e informe **75**.
5. Clique em **Gerar prévia** nas quatro combinações da tabela. O resultado abre em outra janela. Use **Copiar semente** ou **Copiar tabela** para comparar os planos. Após mudar a configuração, gere uma nova prévia.
6. Com qualquer opção de evento ligada, confira se os dois botões de início ficam desabilitados. Desligue ambas para voltar ao Classic. A prévia por si só nunca solicita Play ou gravação.

| Special Stages | Second Chance | Total de STAGES | Especiais | Repescagens |
|---|---|---:|---:|---:|
| OFF | OFF | 49 | 0 | 0 |
| ON | OFF | 47 | 2 | 0 |
| OFF | ON | 53 | 0 | 1 |
| ON | ON | 51 | 2 | 1 |

No exemplo ON/ON, a referência inicial de 49 etapas determina a frequência. A sequência gerada em C# inclui os seguintes destaques.

| STAGE | Tipo | Quadro ou elemento | Largada | Vagas | Novas eliminações | Retornos | Ativos depois | Fora depois |
|---:|---|---|---:|---:|---:|---:|---:|---:|
| 9 | Special Stage | EARTH · simulação | 42 | 40 | 2 | 0 | 40 | 10 |
| 25 | Second Chance | 18 Três Corredores | 25 | 3 | 0 | 3 | 28 | 22 |
| 32 | Special Stage | NATURE · simulação | 22 | 20 | 2 | 0 | 20 | 30 |
| 51 | Classic | 16 Rebatedores do Vale | 2 | 1 | 1 | 0 | 1 | 49 |

## O que a prévia considera

- **Classic** com ambas as opções OFF usa a função de sorteio original. O quadro manual de Água mantém o funcionamento anterior. Com eventos ON, esse campo fica reservado ao Classic e a prévia usa exclusivamente o catálogo de elementos para os especiais.
- **Semente** manual usa o valor do painel. Em modo aleatório, a prévia sorteia uma semente separada e oferece um botão para repeti-la. A semente automática da corrida permanece independente. A reprodução pressupõe os mesmos controles, cadastros, limites e abertura.
- **Frequência** usa uma única vez a tabela do documento mestre, sobre o total de etapas do Classic. As combinações inválidas para alternância são excluídas. Algumas faixas curtas permitem zero. Cada par é testado com seus totais integrais. A prévia identifica combinações inviáveis descartadas antes de fixar o plano.
- **Special Stage** elimina exatamente o dobro do corte normal e deixa pelo menos dois ativos. O catálogo opcional de FIRE, WATER, ICE, LIGHTNING, NATURE e EARTH é criado por **Assets > Create > Pistas > Catálogo de elementos (prévia)**. Sem catálogo, todos aparecem como simulação lógica. É possível informar uma cena exclusiva e limites por elemento. Cenas normais, duplicadas e de PNG são rejeitadas para essa finalidade. Nenhum elemento está habilitado para corrida.
- **Second Chance** conta como STAGE. Largam todos os atualmente eliminados, no mínimo dois. O cálculo compara quem está fora com o elenco inicial. As janelas inclusivas são 40–60% para uma repescagem ou 30–40% e 60–70% para duas. Retornam 10% da largada, arredondados para cima. As outras bolinhas continuam fora. A coluna de eliminações conta apenas novas saídas.
- **Distribuição** aleatória com alternância a partir de Special Stage se ambos estiverem presentes. Abertura fixa ocupa o STAGE 1. A última etapa é Classic com uma vaga. O acervo normal é compartilhado entre Classic e Second Chance, com os filtros de pacote, categoria, capacidade e repetição do torneio. A abertura fixa pode ser externa ao pacote, como no Classic original.
- **Incompatibilidades** levam a outras distribuições e realocação de quadros. Há um limite de 8.192 tentativas de posicionamento por combinação. Se a busca atingir o limite, o painel distingue isso de uma incompatibilidade comprovada. O operador mantém controle sobre a repetição. No catálogo lógico, o planejador também prioriza elementos distintos. Pesos e política definitiva dos elementos continuam em aberto.

## Verificação

O backup fornecido contém 77 cadastros normais vinculados a 76 cenas distintas. Dois registros apontam para a mesma cena. O filtro do pacote encontrou 15 cenas distintas. A leitura é dinâmica. O teste usou os metadados do backup, sem abrir as cenas.

Cada linha da matriz abaixo cobre as quatro combinações de controles, todos os elencos de 2 a 100 e todos os cortes de 1 até o total de bolinhas menos uma. A abertura fixa **0** foi mantida. No filtro do pacote ela ocupa uma vaga adicional fora das 15 cenas sorteáveis.

| Biblioteca e repetição | Casos | Planos válidos | Inviabilidades confirmadas |
|---|---:|---:|---:|
| Completa, com repetição | 19.800 | 19.800 | 0 |
| Completa, sem repetição | 19.800 | 19.709 | 91 |
| Pacote, sem repetição | 19.800 | 18.768 | 1.032 |
| **Total** | **59.400** | **58.277** | **1.123** |

Foram verificados os limites 5/6, 10/11, 20/21, 35/36 e 50/51, as extremidades das janelas, os seis elementos, as ordens de eventos, a conservação do total de bolinhas, as vagas, os retornos de 20, 30, 45 e 66 elegíveis, a numeração e a final. Também foram testados cenários com capacidade restrita, realocação de cena, ausência de final compatível, limitação da busca e abertura removida.

- 933 repetições de semente foram comparadas com a primeira geração.
- 15.020 verificações do Classic compararam a sequência ou o motivo de recusa com o método original.
- Em 250 sementes, 100 bolinhas e corte de 1, foram obtidas 250 distribuições diferentes com as duas opções ligadas. Apareceram apenas os pares de contagens 2+1, 2+2 e 3+2.
- Teste manual de falha sugerido com 100 bolinhas, corte de 1 e repetição desligada. O painel deve explicar a insuficiência de cenas. Para definir esse elenco, use um tema com capacidade para 100 ou remova a seleção de tema no painel de teste.

A compilação externa com Roslyn usou as bibliotecas do Unity 6000.4.11f1. O adaptador do Recorder foi representado por suas assinaturas, sem inicializar o pacote. Os testes da lógica foram executados em .NET com uma representação local da AssetDatabase alimentada pelos cadastros reais. Não foi possível abrir a interface no Unity, entrar em Play nem testar a gravação neste ambiente. A validação visual no Editor continua pendente.

## Arquivos e restauração

| Arquivo em `Assets/Pistas/Editor` | Finalidade |
|---|---|
| `JanelaTorneio.cs` | Integra os controles e separa a prévia dos dois caminhos de início. |
| `PlanejadorDeEventos.cs` | Simula as quantidades, distribui eventos e reserva os quadros compatíveis. |
| `CatalogoDeElementos.cs` | Define os seis cadastros independentes para simulação. |
| `JanelaPreviaDoTorneio.cs` | Exibe o resumo, a tabela e os comandos de cópia. |

Foi reservado um checkpoint dos 1.188 arquivos originais antes da edição. Para desfazer a atualização, restaure `JanelaTorneio.cs` do seu backup e remova os três novos scripts e seus respectivos arquivos `.meta`. Caso tenha criado um catálogo para testes, remova esse cadastro pelo Editor antes de retirar o script. O SHA-256 do painel original desta versão é `b7e6018773d702ead34ee02c206f1e4cd0091b92c5571d46a319c082b2d2b501`.

A entrega encerra a Etapa 01. A execução de eventos e as alterações em ranking, HUD, arte, física, câmera, áudio e gravação ficam fora desta atualização.
